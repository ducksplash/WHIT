using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.Experimental.Rendering;

[Serializable]
public class ColourPreserverMaskPass : CustomPass
{
    [SerializeField] private Shader maskShader;

    private Material maskMaterial;
    private RTHandle preserveMask;
    private float nextLogTime;
    private bool loggedFirstExecute;

    private static readonly int PreserveMaskID = Shader.PropertyToID("_PreserveMask");
    private static readonly int MaskZTestID = Shader.PropertyToID("_MaskZTest");

    public static RTHandle Mask { get; private set; }

    protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd)
    {
        if (maskShader == null)
            maskShader = Shader.Find("Hidden/ColourPreserver/Mask");

        if (maskShader == null)
        {
            Debug.LogError("ColourPreserver mask shader could not be found.");
            return;
        }

        maskMaterial = CoreUtils.CreateEngineMaterial(maskShader);

        preserveMask = RTHandles.Alloc(
            Vector2.one,
            colorFormat: GraphicsFormat.R8_UNorm,
            dimension: TextureXR.dimension,
            slices: TextureXR.slices,
            useDynamicScale: true,
            name: "Colour Preservation Mask"
        );

        Mask = preserveMask;

        Debug.Log("[ColourPreserver] Mask pass Setup complete.");
    }

    protected override void Execute(CustomPassContext ctx)
    {
        if (!loggedFirstExecute)
        {
            loggedFirstExecute = true;

            Debug.Log(
                "[ColourPreserver] Execute first call cam=" + ctx.hdCamera.camera.name +
                " type=" + ctx.hdCamera.camera.cameraType +
                " material=" + (maskMaterial != null) +
                " mask=" + (preserveMask != null) +
                " preservers=" + ColourPreserver.ActivePreservers.Count);
        }

        if (maskMaterial == null || preserveMask == null)
            return;

        Camera cam = ctx.hdCamera.camera;

        if (cam.cameraType == CameraType.Reflection || cam.cameraType == CameraType.Preview)
            return;

        bool log = false;
        bool ignoreDepth = false;
        int preserverCount = 0;

        foreach (ColourPreserver preserver in ColourPreserver.ActivePreservers)
        {
            if (preserver == null)
                continue;

            if (preserver.debugLogging)
                log = true;

            if (preserver.debugIgnoreDepth)
                ignoreDepth = true;
        }

        maskMaterial.SetFloat(MaskZTestID, ignoreDepth ? (float)CompareFunction.Always : (float)CompareFunction.LessEqual);

        CommandBuffer cmd = ctx.cmd;

        CoreUtils.SetRenderTarget(
            cmd,
            preserveMask,
            ctx.cameraDepthBuffer,
            ClearFlag.Color,
            Color.black
        );

        int rendererCount = 0;
        int drawCount = 0;

        foreach (ColourPreserver preserver in ColourPreserver.ActivePreservers)
        {
            if (preserver == null || !preserver.isActiveAndEnabled || !preserver.preserveColour)
                continue;

            preserverCount++;

            Renderer[] renderers = preserver.GetRenderers();

            foreach (Renderer renderer in renderers)
            {
                if (renderer == null || !renderer.enabled)
                    continue;

                rendererCount++;

                int submeshCount = renderer.sharedMaterials.Length;

                if (submeshCount == 0)
                    submeshCount = 1;

                for (int i = 0; i < submeshCount; i++)
                {
                    cmd.DrawRenderer(renderer, maskMaterial, i, 0);
                    drawCount++;
                }
            }
        }

        cmd.SetGlobalTexture(PreserveMaskID, preserveMask);

        if (log && Time.unscaledTime >= nextLogTime)
        {
            nextLogTime = Time.unscaledTime + 2f;

            Debug.Log(
                "[ColourPreserver] Execute cam=" + cam.name +
                " type=" + cam.cameraType +
                " preservers=" + preserverCount +
                " renderers=" + rendererCount +
                " draws=" + drawCount +
                " ignoreDepth=" + ignoreDepth);
        }
    }

    protected override void Cleanup()
    {
        if (Mask == preserveMask)
            Mask = null;

        CoreUtils.Destroy(maskMaterial);
        RTHandles.Release(preserveMask);

        maskMaterial = null;
        preserveMask = null;
    }
}