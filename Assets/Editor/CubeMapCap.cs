using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public class CubeMapCap : EditorWindow
{
    private static readonly int[] Sizes = { 256, 512, 1024, 2048 };
    private static readonly string[] SizeLabels = { "256", "512", "1024", "2048" };
    private const int WarmupRenders = 2;
    private const int WaitFrames = 4;
    private const float MaxValue = 65000f;

    [SerializeField] private Camera captureCamera;
    [SerializeField] private GameObject character;
    [SerializeField] private AnimationClip clip;
    [SerializeField] private float sampleTime;
    [SerializeField] private int sizeIndex = 2;
    [SerializeField] private bool usePose = true;

    private bool startedAnimationMode;
    private string pendingPath;
    private int framesLeft;

    [MenuItem("Tools/Interior/Capture Cubemap (Pose)")]
    private static void Open()
    {
        GetWindow<CubeMapCap>("Cubemap Capture");
    }

    private void OnDisable()
    {
        EditorApplication.update -= WaitAndCapture;
        StopPreview();
    }

    private void OnGUI()
    {
        if (Application.isPlaying)
        {
            EditorGUILayout.HelpBox("Exit play mode to use this window. It poses the character in edit mode.", MessageType.Info);
            return;
        }

        captureCamera = (Camera)EditorGUILayout.ObjectField("Capture Camera", captureCamera, typeof(Camera), true);
        usePose = EditorGUILayout.Toggle("Use Pose", usePose);

        EditorGUI.BeginDisabledGroup(!usePose);
        character = (GameObject)EditorGUILayout.ObjectField("Character", character, typeof(GameObject), true);
        clip = (AnimationClip)EditorGUILayout.ObjectField("Animation Clip", clip, typeof(AnimationClip), false);

        if (clip != null)
        {
            EditorGUI.BeginChangeCheck();
            sampleTime = EditorGUILayout.Slider("Time", sampleTime, 0f, clip.length);

            if (EditorGUI.EndChangeCheck())
            {
                ApplyPose();
            }
        }

        EditorGUI.EndDisabledGroup();

        sizeIndex = EditorGUILayout.Popup("Resolution", sizeIndex, SizeLabels);

        EditorGUILayout.Space(6f);

        EditorGUILayout.BeginHorizontal();

        EditorGUI.BeginDisabledGroup(!usePose);

        if (GUILayout.Button("Apply Pose", GUILayout.Height(24f)))
        {
            ApplyPose();
        }

        EditorGUI.EndDisabledGroup();

        if (GUILayout.Button("Stop Preview", GUILayout.Height(24f)))
        {
            StopPreview();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUI.BeginDisabledGroup(pendingPath != null);

        if (GUILayout.Button(pendingPath != null ? "Capturing..." : "Capture Cubemap", GUILayout.Height(30f)))
        {
            BeginCapture();
        }

        EditorGUI.EndDisabledGroup();
    }

    private void ApplyPose()
    {
        if (!usePose || character == null || clip == null)
        {
            return;
        }

        if (!AnimationMode.InAnimationMode())
        {
            AnimationMode.StartAnimationMode();
            startedAnimationMode = true;
        }

        AnimationMode.BeginSampling();
        AnimationMode.SampleAnimationClip(character, clip, sampleTime);
        AnimationMode.EndSampling();

        SceneView.RepaintAll();
    }

    private void StopPreview()
    {
        if (startedAnimationMode && AnimationMode.InAnimationMode())
        {
            AnimationMode.StopAnimationMode();
        }

        startedAnimationMode = false;
        SceneView.RepaintAll();
    }

    private void BeginCapture()
    {
        if (captureCamera == null)
        {
            EditorUtility.DisplayDialog("Capture Cubemap", "Assign a capture camera first.", "OK");
            return;
        }

        string path = EditorUtility.SaveFilePanelInProject("Save Cubemap", "RoomCubemap", "asset", "");

        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        pendingPath = path;
        framesLeft = WaitFrames;

        EditorApplication.update -= WaitAndCapture;
        EditorApplication.update += WaitAndCapture;
    }

    private void WaitAndCapture()
    {
        if (pendingPath == null)
        {
            EditorApplication.update -= WaitAndCapture;
            return;
        }

        ApplyPose();
        SceneView.RepaintAll();

        if (framesLeft > 0)
        {
            framesLeft--;
            return;
        }

        EditorApplication.update -= WaitAndCapture;

        string path = pendingPath;
        pendingPath = null;

        RenderAndSave(path);
        Repaint();
    }

    private void RenderAndSave(string path)
    {
        if (captureCamera == null)
        {
            Debug.LogWarning("[CubeMapCap] Capture camera was lost before rendering.");
            return;
        }

        int size = Sizes[Mathf.Clamp(sizeIndex, 0, Sizes.Length - 1)];

        RenderTexture target = new RenderTexture(size, size, 24, RenderTextureFormat.ARGBHalf);
        target.dimension = TextureDimension.Cube;
        target.Create();

        bool rendered = false;

        for (int i = 0; i < WarmupRenders; i++)
        {
            rendered = captureCamera.RenderToCubemap(target, 63);
        }

        Cubemap cubemap = new Cubemap(size, TextureFormat.RGBAHalf, false);
        RenderTexture flat = new RenderTexture(size, size, 0, RenderTextureFormat.ARGBHalf);
        flat.Create();

        Texture2D readback = new Texture2D(size, size, TextureFormat.RGBAHalf, false);
        RenderTexture previous = RenderTexture.active;

        string report = "";
        float total = 0f;
        long badPixels = 0;

        for (int face = 0; face < 6; face++)
        {
            Graphics.CopyTexture(target, face, 0, flat, 0, 0);
            RenderTexture.active = flat;
            readback.ReadPixels(new Rect(0, 0, size, size), 0, 0, false);

            Color[] pixels = readback.GetPixels();
            double sum = 0.0;

            for (int i = 0; i < pixels.Length; i++)
            {
                Color pixel = pixels[i];
                bool bad = false;

                if (!IsFinite(pixel.r) || !IsFinite(pixel.g) || !IsFinite(pixel.b))
                {
                    bad = true;
                    pixel = Color.black;
                }

                pixel.r = Mathf.Clamp(pixel.r, 0f, MaxValue);
                pixel.g = Mathf.Clamp(pixel.g, 0f, MaxValue);
                pixel.b = Mathf.Clamp(pixel.b, 0f, MaxValue);
                pixel.a = 1f;

                if (bad)
                {
                    badPixels++;
                }

                sum += (pixel.r + pixel.g + pixel.b) / 3f;
                pixels[i] = pixel;
            }

            float average = (float)(sum / pixels.Length);
            total += average;
            report += face + ":" + average.ToString("F3") + " ";

            cubemap.SetPixels(pixels, (CubemapFace)face);
        }

        RenderTexture.active = previous;
        cubemap.Apply(false, false);

        float overall = total / 6f;

        Cubemap existing = AssetDatabase.LoadAssetAtPath<Cubemap>(path);

        if (existing != null)
        {
            EditorUtility.CopySerialized(cubemap, existing);
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(cubemap);
        }
        else
        {
            AssetDatabase.CreateAsset(cubemap, path);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(path);

        Debug.Log(
            "[CubeMapCap] camera=" + captureCamera.name +
            " enabled=" + captureCamera.enabled +
            " active=" + captureCamera.gameObject.activeInHierarchy +
            " pos=" + captureCamera.transform.position +
            " clearFlags=" + captureCamera.clearFlags +
            " cullingMask=" + captureCamera.cullingMask +
            " targetTexture=" + (captureCamera.targetTexture != null ? captureCamera.targetTexture.name : "none") +
            " pose=" + (usePose && AnimationMode.InAnimationMode()) +
            " renderToCubemapReturned=" + rendered +
            " size=" + size +
            " | average per face: " + report +
            " | overall=" + overall.ToString("F4") +
            " | invalidPixelsRemoved=" + badPixels +
            " | saved=" + path);

        if (overall < 0.0001f)
        {
            Debug.LogWarning("[CubeMapCap] The render itself is black. RenderToCubemap is not producing an image from this camera, so the problem is in the capture, not in saving.");
        }
        else
        {
            Debug.Log("[CubeMapCap] The render has content and its pixel data was written to the asset.");
        }

        target.Release();
        flat.Release();
        DestroyImmediate(target);
        DestroyImmediate(flat);
        DestroyImmediate(readback);
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }
}