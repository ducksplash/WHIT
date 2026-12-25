using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[Serializable, VolumeComponentMenu("Post-processing/Custom/Colour Preservation")]
public sealed class ColourPreservationPostProcess : CustomPostProcessVolumeComponent, IPostProcessComponent
{
    const string kCompositeShaderName = "Hidden/ColourPreserver/Composite";
    const string kMaskShaderName = "Hidden/ColourPreserver/Mask";

    public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);
    public BoolParameter debugShowMask = new BoolParameter(false);

    Material m_Material;
    Material m_MaskMaterial;
    RTHandle m_Mask;
    float m_NextLogTime;
    readonly HashSet<string> m_LoggedCameras = new HashSet<string>();

    static readonly int s_UseDepthID = Shader.PropertyToID("_UseDepth");
    static readonly int s_PreserveMaskID = Shader.PropertyToID("_PreserveMask");
    static readonly int s_IntensityID = Shader.PropertyToID("_Intensity");
    static readonly int s_DebugMaskID = Shader.PropertyToID("_DebugMask");
    static readonly int s_MainTexID = Shader.PropertyToID("_MainTex");

    public bool IsActive() => m_Material != null && m_MaskMaterial != null && intensity.value > 0f;

    public override CustomPostProcessInjectionPoint injectionPoint =>
        CustomPostProcessInjectionPoint.AfterPostProcess;

    public override void Setup()
    {
        Shader compositeShader = Shader.Find(kCompositeShaderName);

        if (compositeShader != null) m_Material = new Material(compositeShader);

        Shader maskShader = Shader.Find(kMaskShaderName);

        if (maskShader != null) m_MaskMaterial = new Material(maskShader);


        m_Mask = RTHandles.Alloc(
            Vector2.one,
            colorFormat: GraphicsFormat.R8_UNorm,
            dimension: TextureXR.dimension,
            slices: TextureXR.slices,
            useDynamicScale: true,
            name: "Colour Preservation Mask"
        );
        
    }

    public override void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination)
    {
        if (m_Material == null || m_MaskMaterial == null || m_Mask == null)
            return;

        DrawMask(cmd, camera);

        m_Material.SetTexture(s_PreserveMaskID, m_Mask);
        m_Material.SetFloat(s_IntensityID, intensity.value);
        m_Material.SetFloat(s_DebugMaskID, debugShowMask.value ? 1f : 0f);
        m_Material.SetTexture(s_MainTexID, source.rt);

        HDUtils.DrawFullScreen(cmd, m_Material, destination);
    }

    void DrawMask(CommandBuffer cmd, HDCamera camera)
    {
        bool log = false;
        bool ignoreDepth = false;

        foreach (ColourPreserver preserver in ColourPreserver.ActivePreservers)
        {
            if (preserver == null)
                continue;

            if (preserver.debugLogging)
                log = true;

            if (preserver.debugIgnoreDepth)
                ignoreDepth = true;
        }

        ColourPreserverCameraOptions options;

        if (camera.camera.TryGetComponent(out options) && options.ignoreDepth)
            ignoreDepth = true;

        m_MaskMaterial.SetFloat(s_UseDepthID, ignoreDepth ? 0f : 1f);

        CoreUtils.SetRenderTarget(cmd, m_Mask, ClearFlag.Color, Color.black);

        int preserverCount = 0;
        int rendererCount = 0;
        int drawCount = 0;

        foreach (ColourPreserver preserver in ColourPreserver.ActivePreservers)
        {
            if (preserver == null || !preserver.isActiveAndEnabled || !preserver.preserveColour)
                continue;

            preserverCount++;

            Renderer[] renderers = preserver.GetRenderers();
            uint[] submeshMasks = preserver.GetSubmeshMasks();

            for (int r = 0; r < renderers.Length; r++)
            {
                Renderer renderer = renderers[r];

                if (renderer == null || !renderer.enabled)
                    continue;

                uint mask = submeshMasks[r];

                if (mask == 0)
                    continue;

                rendererCount++;

                for (int i = 0; mask != 0; i++, mask >>= 1)
                {
                    if ((mask & 1u) == 0)
                        continue;

                    cmd.DrawRenderer(renderer, m_MaskMaterial, i, 0);
                    drawCount++;
                }
            }
        }

        //bool firstForCamera = m_LoggedCameras.Add(camera.camera.name);

        // if (firstForCamera || (log && Time.unscaledTime >= m_NextLogTime))
        // {
        //     m_NextLogTime = Time.unscaledTime + 2f;
        //
        //     Debug.Log(
        //         "[ColourPreserver] DrawMask cam=" + camera.camera.name +
        //         " type=" + camera.camera.cameraType +
        //         " preservers=" + preserverCount +
        //         " renderers=" + rendererCount +
        //         " draws=" + drawCount +
        //         " useDepth=" + !ignoreDepth +
        //         " intensity=" + intensity.value +
        //         " size=" + camera.actualWidth + "x" + camera.actualHeight +
        //         " target=" + (camera.camera.targetTexture != null ? camera.camera.targetTexture.name : "none"));
        // }
    }

    public override void Cleanup()
    {
        CoreUtils.Destroy(m_Material);
        CoreUtils.Destroy(m_MaskMaterial);
        RTHandles.Release(m_Mask);

        m_Material = null;
        m_MaskMaterial = null;
        m_Mask = null;
    }
}