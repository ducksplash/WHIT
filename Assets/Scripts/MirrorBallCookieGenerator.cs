#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public static class MirrorBallCookieGenerator
{
    private const int Resolution = 512;
    private const int SpotCount = 800;

    private const float SpotSize = 0.020f;
    private const float EdgeSoftness = 0.35f;
    private const float BrightnessVariation = 0.3f;

    private const string AssetPath =
        "Assets/MirrorBallCookie.asset";

    [MenuItem("Tools/Mirror Ball/Generate Cookie")]
    private static void Generate()
    {
        Vector3[] directions = new Vector3[SpotCount];
        Vector3[] right = new Vector3[SpotCount];
        Vector3[] up = new Vector3[SpotCount];
        float[] sizes = new float[SpotCount];
        float[] brightness = new float[SpotCount];

        System.Random random = new System.Random(42);

        float goldenAngle = Mathf.PI * (3f - Mathf.Sqrt(5f));

        for (int i = 0; i < SpotCount; i++)
        {
            float y = 1f - 2f * (i + 0.5f) / SpotCount;
            float radius = Mathf.Sqrt(1f - y * y);
            float angle = i * goldenAngle;

            Vector3 direction = new Vector3(
                Mathf.Cos(angle) * radius,
                y,
                Mathf.Sin(angle) * radius
            );

            directions[i] = direction;

            Vector3 reference = Mathf.Abs(y) > 0.99f
                ? Vector3.forward
                : Vector3.up;

            right[i] = Vector3.Cross(reference, direction).normalized;
            up[i] = Vector3.Cross(direction, right[i]).normalized;

            sizes[i] = SpotSize *
                Mathf.Lerp(0.8f, 1.2f, (float)random.NextDouble());

            brightness[i] = 1f -
                (float)random.NextDouble() * BrightnessVariation;
        }

        Cubemap cube = new Cubemap(
            Resolution,
            TextureFormat.RGBA32,
            true
        );

        cube.name = "MirrorBallCookie";
        cube.filterMode = FilterMode.Trilinear;
        cube.wrapMode = TextureWrapMode.Clamp;
        cube.anisoLevel = 0;

        Color[] pixels = new Color[Resolution * Resolution];

        for (int face = 0; face < 6; face++)
        {
            CubemapFace cubeFace = (CubemapFace)face;

            for (int y = 0; y < Resolution; y++)
            {
                for (int x = 0; x < Resolution; x++)
                {
                    float u = 2f * (x + 0.5f) / Resolution - 1f;
                    float v = 2f * (y + 0.5f) / Resolution - 1f;

                    Vector3 ray = GetDirection(cubeFace, u, v);

                    int nearest = 0;
                    float bestDot = -1f;

                    for (int i = 0; i < SpotCount; i++)
                    {
                        float dot = Vector3.Dot(ray, directions[i]);

                        if (dot > bestDot)
                        {
                            bestDot = dot;
                            nearest = i;
                        }
                    }

                    float value = 0f;

                    if (bestDot > 0.99f)
                    {
                        float dx = Mathf.Abs(
                            Vector3.Dot(ray, right[nearest])
                        );

                        float dy = Mathf.Abs(
                            Vector3.Dot(ray, up[nearest])
                        );

                        float distance = Mathf.Max(dx, dy);
                        float size = sizes[nearest];

                        value = 1f - Mathf.SmoothStep(
                            0f,
                            1f,
                            Mathf.InverseLerp(
                                size * (1f - EdgeSoftness),
                                size,
                                distance
                            )
                        );

                        value *= brightness[nearest];
                    }

                    pixels[y * Resolution + x] =
                        new Color(value, value, value, value);
                }
            }

            cube.SetPixels(pixels, cubeFace);
        }

        cube.Apply(true, false);

        Cubemap existing =
            AssetDatabase.LoadAssetAtPath<Cubemap>(AssetPath);

        if (existing != null)
        {
            EditorUtility.CopySerialized(cube, existing);
            Object.DestroyImmediate(cube);
            EditorUtility.SetDirty(existing);
        }
        else
        {
            AssetDatabase.CreateAsset(cube, AssetPath);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeObject =
            AssetDatabase.LoadAssetAtPath<Cubemap>(AssetPath);

        Debug.Log("Mirror ball cookie generated: " + AssetPath);
    }

    private static Vector3 GetDirection(
        CubemapFace face,
        float u,
        float v)
    {
        Vector3 direction;

        switch (face)
        {
            case CubemapFace.PositiveX:
                direction = new Vector3(1f, -v, -u);
                break;

            case CubemapFace.NegativeX:
                direction = new Vector3(-1f, -v, u);
                break;

            case CubemapFace.PositiveY:
                direction = new Vector3(u, 1f, v);
                break;

            case CubemapFace.NegativeY:
                direction = new Vector3(u, -1f, -v);
                break;

            case CubemapFace.PositiveZ:
                direction = new Vector3(u, -v, 1f);
                break;

            default:
                direction = new Vector3(-u, -v, -1f);
                break;
        }

        return direction.normalized;
    }
}

#endif