using System;
using UnityEngine;
using Random = UnityEngine.Random;

#if UNITY_EDITOR
using UnityEditor;
#endif

public enum DanceFloorMode
{
    Static,
    Checker,
    CheckerRainbow,
    RowChase,
    RowChaseRainbow,
    ColumnSweep,
    ColumnSweepRainbow,
    Ripple,
    RippleRainbow,
    Rainbow,
    Pulse,
    PulseRainbow,
    Sparkle,
    SparkleRainbow,
    Blood,
    Asset
}

[ExecuteAlways]
[DisallowMultipleComponent]
public class DanceFloorController : MonoBehaviour
{
    public const int MaxDimension = 64;

    private const int DripHistory = 3;
    private const float DripSwellTime = 1.2f;
    private const float DripSkipChance = 0.15f;

    private static readonly Color BloodBackground = new Color(0.03f, 0f, 0f, 1f);
    private static readonly Color BloodDeep = new Color(0.45f, 0f, 0.02f, 1f);
    private static readonly Color BloodBright = new Color(1f, 0.08f, 0.06f, 1f);

    private static readonly int CellMapId = Shader.PropertyToID("_CellMap");
    private static readonly int GridSizeId = Shader.PropertyToID("_GridSize");
    private static readonly int BaseColorMapId = Shader.PropertyToID("_BaseColorMap");
    private static readonly int EmissiveColorMapId = Shader.PropertyToID("_EmissiveColorMap");

    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private int columns = 8;
    [SerializeField] private int rows = 4;
    [SerializeField] private DanceFloorMode mode = DanceFloorMode.Rainbow;
    [SerializeField] private DanceFloorPattern pattern;
    [SerializeField] private Color primaryColor = Color.magenta;
    [SerializeField] private Color secondaryColor = Color.cyan;
    [SerializeField] private float stepsPerSecond = 4f;
    [SerializeField] private float speed = 1f;
    [SerializeField] [Range(0f, 1f)] private float sparkleDensity = 0.3f;
    [SerializeField] private bool blendFrames = true;
    [SerializeField] private bool playOnStart = true;

    private Color[] cells = new Color[32];
    private Color[] pixels = new Color[32];
    private Texture2D cellTexture;
    private MaterialPropertyBlock block;
    private float playTime;
    private bool playing;
    private bool dirty = true;

#if UNITY_EDITOR
    private double lastEditorTime;
#endif

    public int Columns => columns;
    public int Rows => rows;
    public int CellCount => columns * rows;
    public bool IsPlaying => playing;
    public float PlayTime => playTime;
    public DanceFloorMode Mode => mode;
    public Renderer TargetRenderer => targetRenderer;

    private void Reset()
    {
        targetRenderer = GetComponent<Renderer>();
    }

    private void OnValidate()
    {
        columns = Mathf.Clamp(columns, 1, MaxDimension);
        rows = Mathf.Clamp(rows, 1, MaxDimension);
        stepsPerSecond = Mathf.Max(0.01f, stepsPerSecond);
    }

    private void OnEnable()
    {
        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<Renderer>();
        }

        Rebuild();

        if (mode != DanceFloorMode.Static)
        {
            Evaluate(playTime);
        }

#if UNITY_EDITOR
        lastEditorTime = EditorApplication.timeSinceStartup;
        EditorApplication.update -= EditorTick;
        EditorApplication.update += EditorTick;
#endif
    }

    private void OnDisable()
    {
#if UNITY_EDITOR
        EditorApplication.update -= EditorTick;
#endif

        if (targetRenderer != null)
        {
            targetRenderer.SetPropertyBlock(null);
        }

        DestroyTexture();
    }

    private void Start()
    {
        if (Application.isPlaying)
        {
            playing = playOnStart;
        }
    }

    private void Update()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        Tick(Time.deltaTime);
    }

#if UNITY_EDITOR
    private void EditorTick()
    {
        if (Application.isPlaying || this == null)
        {
            return;
        }

        double now = EditorApplication.timeSinceStartup;
        float delta = (float)(now - lastEditorTime);
        lastEditorTime = now;

        if (Tick(delta))
        {
            SceneView.RepaintAll();
            EditorApplication.QueuePlayerLoopUpdate();
        }
    }
#endif

    private bool Tick(float deltaTime)
    {
        if (cellTexture == null)
        {
            return false;
        }

        if (cellTexture.width != columns || cellTexture.height != rows)
        {
            Rebuild();
        }

        if (playing)
        {
            playTime += deltaTime * speed;

            if (mode != DanceFloorMode.Static)
            {
                Evaluate(playTime);
                dirty = true;
            }
        }

        if (dirty)
        {
            Upload();
            return true;
        }

        return false;
    }

    private void DestroyTexture()
    {
        if (cellTexture == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Destroy(cellTexture);
        }
        else
        {
            DestroyImmediate(cellTexture);
        }

        cellTexture = null;
    }

    public void Rebuild()
    {
        columns = Mathf.Clamp(columns, 1, MaxDimension);
        rows = Mathf.Clamp(rows, 1, MaxDimension);

        int count = columns * rows;

        if (cells == null || cells.Length != count)
        {
            cells = new Color[count];
        }

        if (pixels == null || pixels.Length != count)
        {
            pixels = new Color[count];
        }

        if (targetRenderer == null)
        {
            return;
        }

        DestroyTexture();

        cellTexture = new Texture2D(columns, rows, TextureFormat.RGBAHalf, false, true);
        cellTexture.filterMode = FilterMode.Point;
        cellTexture.wrapMode = TextureWrapMode.Clamp;
        cellTexture.hideFlags = HideFlags.HideAndDontSave;

        if (block == null)
        {
            block = new MaterialPropertyBlock();
        }

        targetRenderer.GetPropertyBlock(block);

        Material shared = targetRenderer.sharedMaterial;

        if (shared != null && shared.HasProperty(CellMapId))
        {
            block.SetTexture(CellMapId, cellTexture);
            block.SetVector(GridSizeId, new Vector4(columns, rows, 0f, 0f));
        }
        else if (shared != null && shared.HasProperty(BaseColorMapId))
        {
            block.SetTexture(BaseColorMapId, cellTexture);

            if (shared.HasProperty(EmissiveColorMapId))
            {
                block.SetTexture(EmissiveColorMapId, cellTexture);
            }
        }

        targetRenderer.SetPropertyBlock(block);
        dirty = true;
    }

    public void SetMode(DanceFloorMode newMode)
    {
        mode = newMode;
    }

    public void Play(DanceFloorMode newMode)
    {
        mode = newMode;
        playTime = 0f;
        playing = true;
    }

    public void PlayPattern(DanceFloorPattern newPattern)
    {
        pattern = newPattern;
        mode = DanceFloorMode.Asset;
        playTime = 0f;
        playing = true;
    }

    public void Stop()
    {
        playing = false;
    }

    public void Resume()
    {
        playing = true;
    }

    public void Restart()
    {
        playTime = 0f;
        playing = true;
    }

    public void SetCell(int index, Color color)
    {
        if (index < 0 || index >= cells.Length)
        {
            return;
        }

        cells[index] = color;
        dirty = true;
    }

    public void SetCell(int column, int row, Color color)
    {
        if (column < 0 || column >= columns || row < 0 || row >= rows)
        {
            return;
        }

        SetCell(row * columns + column, color);
    }

    public Color GetCell(int index)
    {
        return cells[Mathf.Clamp(index, 0, cells.Length - 1)];
    }

    public void Fill(Color color)
    {
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = color;
        }

        dirty = true;
    }

    public void Clear()
    {
        Fill(Color.black);
    }

    public void RandomizeCells()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = Color.HSVToRGB(Random.value, 1f, 1f);
        }

        dirty = true;
    }

    public void SetCells(Color[] source)
    {
        int count = Mathf.Min(source.Length, cells.Length);

        for (int i = 0; i < count; i++)
        {
            cells[i] = source[i];
        }

        dirty = true;
    }

    private void Upload()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            Color linear = cells[i].linear;
            linear.a = 1f;
            pixels[i] = linear;
        }

        cellTexture.SetPixels(pixels);
        cellTexture.Apply(false);
        dirty = false;
    }

    private void Evaluate(float time)
    {
        if (mode == DanceFloorMode.Asset)
        {
            EvaluateAsset(time);
            return;
        }

        int step = Mathf.FloorToInt(time * stepsPerSecond);

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                int index = y * columns + x;
                cells[index] = EvaluateCell(x, y, index, step, time);
            }
        }
    }

    private static bool IsRainbowVariant(DanceFloorMode value)
    {
        return value == DanceFloorMode.CheckerRainbow
            || value == DanceFloorMode.RowChaseRainbow
            || value == DanceFloorMode.ColumnSweepRainbow
            || value == DanceFloorMode.RippleRainbow
            || value == DanceFloorMode.PulseRainbow
            || value == DanceFloorMode.SparkleRainbow;
    }

    private Color LitColor(bool rainbow, float hueBase, float time)
    {
        if (!rainbow)
        {
            return primaryColor;
        }

        float hue = Mathf.Repeat(hueBase + time * stepsPerSecond * 0.05f, 1f);
        return Color.HSVToRGB(hue, 1f, 1f);
    }

    private Color EvaluateCell(int x, int y, int index, int step, float time)
    {
        bool rainbow = IsRainbowVariant(mode);
        float positionHue = (float)x / columns + (float)y * 0.05f;

        switch (mode)
        {
            case DanceFloorMode.Checker:
            case DanceFloorMode.CheckerRainbow:
                return (((x + y + step) & 1) == 0) ? LitColor(rainbow, positionHue, time) : secondaryColor;

            case DanceFloorMode.RowChase:
            case DanceFloorMode.RowChaseRainbow:
                return (y == Mod(step, rows)) ? LitColor(rainbow, positionHue, time) : secondaryColor;

            case DanceFloorMode.ColumnSweep:
            case DanceFloorMode.ColumnSweepRainbow:
                return (x == Mod(step, columns)) ? LitColor(rainbow, positionHue, time) : secondaryColor;

            case DanceFloorMode.Ripple:
            case DanceFloorMode.RippleRainbow:
            {
                float cx = (columns - 1) * 0.5f;
                float cy = (rows - 1) * 0.5f;
                float dx = x - cx;
                float dy = y - cy;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                float wave = 0.5f + 0.5f * Mathf.Sin(distance * 1.6f - time * stepsPerSecond * 0.5f * Mathf.PI * 2f * 0.25f);
                return Color.Lerp(secondaryColor, LitColor(rainbow, distance * 0.12f, time), wave);
            }

            case DanceFloorMode.Rainbow:
            {
                float hue = Mathf.Repeat(positionHue + time * stepsPerSecond * 0.05f, 1f);
                return Color.HSVToRGB(hue, 1f, 1f);
            }

            case DanceFloorMode.Pulse:
            case DanceFloorMode.PulseRainbow:
            {
                float wave = 0.5f + 0.5f * Mathf.Sin(time * stepsPerSecond * 0.5f * Mathf.PI * 2f * 0.25f);
                return Color.Lerp(secondaryColor, LitColor(rainbow, positionHue, time), wave);
            }

            case DanceFloorMode.Sparkle:
                return Hash(index, step) < sparkleDensity ? primaryColor : secondaryColor;

            case DanceFloorMode.SparkleRainbow:
            {
                if (Hash(index, step) >= sparkleDensity)
                {
                    return secondaryColor;
                }

                return Color.HSVToRGB(Hash(index, step + 7919), 1f, 1f);
            }

            case DanceFloorMode.Blood:
                return EvaluateBlood(x, y, time);

            default:
                return cells[index];
        }
    }

    private Color EvaluateBlood(int x, int y, float time)
    {
        float scaledTime = time * stepsPerSecond * 0.25f;
        float period = Mathf.Lerp(3f, 7f, Hash(x, 11));
        float shifted = scaledTime + Hash(x, 23) * period;
        int cycle = Mathf.FloorToInt(shifted / period);
        float cycleTime = shifted - cycle * period;

        float level = 0f;

        if (y == rows - 1)
        {
            level = Mathf.Max(level, 0.18f + 0.07f * Mathf.Sin(scaledTime * 1.3f + x));
        }

        if (y == 0)
        {
            level = Mathf.Max(level, 0.22f + 0.1f * Mathf.Sin(scaledTime * 0.7f + x * 0.9f));
        }

        for (int k = 0; k < DripHistory; k++)
        {
            level = Mathf.Max(level, DripLevel(x, y, cycle - k, cycleTime + k * period));
        }

        return BloodColor(level);
    }

    private float DripLevel(int x, int y, int cycle, float cycleTime)
    {
        if (Hash(x, cycle + 1000) < DripSkipChance)
        {
            return 0f;
        }

        float top = rows - 1;
        float gravity = Mathf.Lerp(5f, 9f, Hash(x, cycle + 2000));
        float level = 0f;

        if (y == rows - 1 && cycleTime < DripSwellTime)
        {
            level = Mathf.SmoothStep(0f, 1f, cycleTime / DripSwellTime) * 0.9f;
        }

        float fallTime = cycleTime - DripSwellTime;

        if (fallTime < 0f)
        {
            return level;
        }

        float headPosition = top - 0.5f * gravity * fallTime * fallTime;
        float passDistance = top - y;
        float passTime = Mathf.Sqrt(2f * passDistance / gravity);
        float age = fallTime - passTime;

        if (age >= 0f)
        {
            level = Mathf.Max(level, 0.55f * Mathf.Exp(-age * 0.9f));
        }

        if (headPosition > -0.5f)
        {
            level = Mathf.Max(level, Mathf.Clamp01(1f - Mathf.Abs(y - headPosition)));
        }

        if (y == 0)
        {
            float landTime = Mathf.Sqrt(2f * top / gravity);
            float splashAge = fallTime - landTime;

            if (splashAge >= 0f)
            {
                level = Mathf.Max(level, Mathf.Exp(-splashAge * 2.5f));
            }
        }

        return level;
    }

    private static Color BloodColor(float level)
    {
        level = Mathf.Clamp01(level);

        if (level < 0.5f)
        {
            return Color.Lerp(BloodBackground, BloodDeep, level * 2f);
        }

        return Color.Lerp(BloodDeep, BloodBright, (level - 0.5f) * 2f);
    }

    private void EvaluateAsset(float time)
    {
        if (pattern == null || pattern.frames == null || pattern.frames.Count == 0)
        {
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i] = Color.black;
            }

            return;
        }

        int count = pattern.frames.Count;
        float framePosition = time * pattern.framesPerSecond;
        int baseFrame = Mathf.FloorToInt(framePosition);
        int first;
        int second;

        if (pattern.loop)
        {
            first = Mod(baseFrame, count);
            second = (first + 1) % count;
        }
        else
        {
            first = Mathf.Min(baseFrame, count - 1);
            second = Mathf.Min(first + 1, count - 1);
        }

        float blend = blendFrames ? framePosition - baseFrame : 0f;

        if (!pattern.loop && baseFrame >= count - 1)
        {
            blend = 0f;
        }

        DanceFloorFrame frameA = pattern.frames[first];
        DanceFloorFrame frameB = pattern.frames[second];

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                Color a = SampleFrame(frameA, x, y);
                cells[y * columns + x] = blend > 0f ? Color.Lerp(a, SampleFrame(frameB, x, y), blend) : a;
            }
        }
    }

    private Color SampleFrame(DanceFloorFrame frame, int x, int y)
    {
        if (frame == null || frame.cells == null || x >= pattern.columns || y >= pattern.rows)
        {
            return Color.black;
        }

        int index = y * pattern.columns + x;

        if (index >= frame.cells.Length)
        {
            return Color.black;
        }

        return frame.cells[index];
    }

    private static int Mod(int value, int modulus)
    {
        int result = value % modulus;
        return result < 0 ? result + modulus : result;
    }

    private static float Hash(int a, int b)
    {
        unchecked
        {
            uint h = (uint)(a * 73856093) ^ (uint)(b * 19349663);
            h ^= h >> 13;
            h *= 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / (float)0x1000000;
        }
    }
}

#if UNITY_EDITOR

[CustomEditor(typeof(DanceFloorController))]
public class DanceFloorControllerEditor : Editor
{
    private const float MaxCellSize = 44f;
    private const float MinCellSize = 4f;
    private const float CellSpacing = 2f;
    private const int ModeButtonsPerRow = 3;

    private SerializedProperty primaryColorProperty;
    private SerializedProperty secondaryColorProperty;
    private SerializedProperty patternProperty;

    private void OnEnable()
    {
        primaryColorProperty = serializedObject.FindProperty("primaryColor");
        secondaryColorProperty = serializedObject.FindProperty("secondaryColor");
        patternProperty = serializedObject.FindProperty("pattern");
    }

    public override bool RequiresConstantRepaint()
    {
        DanceFloorController controller = target as DanceFloorController;
        return controller != null && controller.IsPlaying;
    }

    public override void OnInspectorGUI()
    {
        DanceFloorController controller = (DanceFloorController)target;

        int columnsBefore = controller.Columns;
        int rowsBefore = controller.Rows;
        Renderer rendererBefore = controller.TargetRenderer;

        DrawDefaultInspector();

        if (controller.Columns != columnsBefore || controller.Rows != rowsBefore || controller.TargetRenderer != rendererBefore)
        {
            controller.Rebuild();
        }

        serializedObject.Update();

        Color primary = primaryColorProperty.colorValue;
        Color secondary = secondaryColorProperty.colorValue;

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Test Controls", EditorStyles.boldLabel);

        string state = controller.IsPlaying ? "Playing" : "Stopped";
        EditorGUILayout.LabelField("State", state + "  |  Mode: " + controller.Mode + "  |  Time: " + controller.PlayTime.ToString("F2") + "s  |  Cells: " + controller.CellCount);

        DrawTransport(controller);

        EditorGUILayout.Space(4f);
        EditorGUILayout.LabelField("Patterns", EditorStyles.miniBoldLabel);
        DrawModeButtons(controller);

        EditorGUILayout.Space(4f);
        EditorGUILayout.LabelField("Canvas", EditorStyles.miniBoldLabel);
        DrawCanvasButtons(controller, primary, secondary);

        EditorGUILayout.Space(4f);
        EditorGUILayout.LabelField("Cells (left click: primary, right click: secondary)", EditorStyles.miniBoldLabel);
        DrawCellGrid(controller, primary, secondary);
    }

    private void DrawTransport(DanceFloorController controller)
    {
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button(controller.IsPlaying ? "Pause" : "Resume", GUILayout.Height(24f)))
        {
            if (controller.IsPlaying)
            {
                controller.Stop();
            }
            else
            {
                controller.Resume();
            }

            RepaintAll();
        }

        if (GUILayout.Button("Restart", GUILayout.Height(24f)))
        {
            controller.Restart();
            RepaintAll();
        }

        if (GUILayout.Button("Rebuild", GUILayout.Height(24f)))
        {
            controller.Rebuild();
            RepaintAll();
        }

        EditorGUILayout.EndHorizontal();
    }

    private void DrawModeButtons(DanceFloorController controller)
    {
        Array values = Enum.GetValues(typeof(DanceFloorMode));
        DanceFloorPattern pattern = patternProperty.objectReferenceValue as DanceFloorPattern;
        Color originalBackground = GUI.backgroundColor;

        for (int i = 0; i < values.Length; i++)
        {
            if (i % ModeButtonsPerRow == 0)
            {
                EditorGUILayout.BeginHorizontal();
            }

            DanceFloorMode buttonMode = (DanceFloorMode)values.GetValue(i);
            bool isCurrent = controller.Mode == buttonMode;
            bool needsPattern = buttonMode == DanceFloorMode.Asset && pattern == null;

            GUI.backgroundColor = isCurrent ? new Color(0.4f, 0.9f, 0.5f) : originalBackground;

            EditorGUI.BeginDisabledGroup(needsPattern);

            if (GUILayout.Button(ObjectNames.NicifyVariableName(buttonMode.ToString()), GUILayout.Height(24f)))
            {
                if (buttonMode == DanceFloorMode.Static)
                {
                    controller.SetMode(DanceFloorMode.Static);
                }
                else if (buttonMode == DanceFloorMode.Asset)
                {
                    controller.PlayPattern(pattern);
                }
                else
                {
                    controller.Play(buttonMode);
                }

                MarkDirty(controller);
                RepaintAll();
            }

            EditorGUI.EndDisabledGroup();

            if (i % ModeButtonsPerRow == ModeButtonsPerRow - 1 || i == values.Length - 1)
            {
                EditorGUILayout.EndHorizontal();
            }
        }

        GUI.backgroundColor = originalBackground;

        if (pattern == null)
        {
            EditorGUILayout.HelpBox("Assign a DanceFloorPattern asset to enable the Asset mode.", MessageType.Info);
        }
    }

    private void DrawCanvasButtons(DanceFloorController controller, Color primary, Color secondary)
    {
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Fill Primary", GUILayout.Height(22f)))
        {
            controller.SetMode(DanceFloorMode.Static);
            controller.Fill(primary);
            MarkDirty(controller);
            RepaintAll();
        }

        if (GUILayout.Button("Fill Secondary", GUILayout.Height(22f)))
        {
            controller.SetMode(DanceFloorMode.Static);
            controller.Fill(secondary);
            MarkDirty(controller);
            RepaintAll();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Random Colors", GUILayout.Height(22f)))
        {
            controller.SetMode(DanceFloorMode.Static);
            controller.RandomizeCells();
            MarkDirty(controller);
            RepaintAll();
        }

        if (GUILayout.Button("Clear", GUILayout.Height(22f)))
        {
            controller.SetMode(DanceFloorMode.Static);
            controller.Clear();
            MarkDirty(controller);
            RepaintAll();
        }

        EditorGUILayout.EndHorizontal();
    }

    private void DrawCellGrid(DanceFloorController controller, Color primary, Color secondary)
    {
        int columns = controller.Columns;
        int rows = controller.Rows;

        float available = EditorGUIUtility.currentViewWidth - 40f;
        float cellSize = Mathf.Min(MaxCellSize, (available - CellSpacing * (columns - 1)) / columns);
        cellSize = Mathf.Max(cellSize, MinCellSize);

        float width = cellSize * columns + CellSpacing * (columns - 1);
        float height = cellSize * rows + CellSpacing * (rows - 1);

        Rect area = GUILayoutUtility.GetRect(width, height, GUILayout.ExpandWidth(false));
        Event currentEvent = Event.current;

        for (int row = rows - 1; row >= 0; row--)
        {
            int visualRow = rows - 1 - row;

            for (int column = 0; column < columns; column++)
            {
                Rect rect = new Rect(
                    area.x + column * (cellSize + CellSpacing),
                    area.y + visualRow * (cellSize + CellSpacing),
                    cellSize,
                    cellSize);

                int index = row * columns + column;
                Color cellColor = controller.GetCell(index);
                cellColor.a = 1f;

                EditorGUI.DrawRect(new Rect(rect.x - 1f, rect.y - 1f, rect.width + 2f, rect.height + 2f), new Color(0.1f, 0.1f, 0.1f, 1f));
                EditorGUI.DrawRect(rect, cellColor);

                if (currentEvent.type == EventType.MouseDown && rect.Contains(currentEvent.mousePosition))
                {
                    if (currentEvent.button == 0 || currentEvent.button == 1)
                    {
                        controller.SetMode(DanceFloorMode.Static);
                        controller.SetCell(index, currentEvent.button == 0 ? primary : secondary);
                        MarkDirty(controller);
                        currentEvent.Use();
                        RepaintAll();
                    }
                }
            }
        }
    }

    private void MarkDirty(DanceFloorController controller)
    {
        if (!Application.isPlaying)
        {
            EditorUtility.SetDirty(controller);
        }
    }

    private void RepaintAll()
    {
        Repaint();
        SceneView.RepaintAll();
        EditorApplication.QueuePlayerLoopUpdate();
    }
}
#endif