using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class NoraWardrobeUI : MonoBehaviour
{
    [Header("References")]
    public NorasWardrobe NorasWardrobe;

    [Header("Outfit List")]
    public ScrollRect OutfitScrollView;
    public Transform OutfitContent;
    public Button OutfitButtonPrefab;
    public TMP_Text SectionHeaderPrefab;
    public int OutfitColumns = 2;
    public Vector2 OutfitButtonSize = new Vector2(180, 45);
    public Vector2 OutfitButtonSpacing = new Vector2(5, 5);

    [Header("Search and Filter")]
    public TMP_InputField SearchInput;
    public TMP_Dropdown FilterDropdown;

    [Header("Stats")]
    public Button StatsFoldoutButton;
    public GameObject StatsPanel;
    public ScrollRect StatsScrollView;
    public TMP_Text StatsText;

    public InputActionReference WardrobeToggleAction;

    private bool uiEnabled;
    public CanvasGroup WardrobeCanvas;
    
    private enum OutfitFilter
    {
        All,
        BandA,
        BandB,
        BandC,
        BandD,
        BandE,
        BandF,
        BandG,
        BandH,
        Unbanded,
        TypeWork,
        TypeMain,
        TypePyjamas,
        TypeNightOut,
        TypeSpecial,
        TypeStoryline,
        TypeUndergarments,
        TypeDeleted
    }

    private OutfitFilter CurrentFilter = OutfitFilter.All;

    private static readonly OutfitType[] OutfitSectionOrder =
    {
        OutfitType.Storyline,
        OutfitType.Work,
        OutfitType.Main,
        OutfitType.Pyjamas,
        OutfitType.NightOut,
        OutfitType.Special,
        OutfitType.Undergarments,
        OutfitType.Deleted
    };

    private static readonly Color[] OutfitTypeColours =
    {
        new Color(0.3f, 0.5f, 0.7f),
        new Color(0f, 0.45f, 0.45f),
        new Color(0.15f, 0.45f, 0.15f),
        new Color(0.3f, 0.5f, 0.65f),
        new Color(0.65f, 0.35f, 0.45f),
        new Color(0.5f, 0.3f, 0.7f),
        new Color(0.6f, 0.15f, 0.15f),
        new Color(0.35f, 0.35f, 0.35f)
    };


    public void ToggleWardrobeUI(InputAction.CallbackContext callbackContext = new InputAction.CallbackContext())
    {
        if (uiEnabled)
        {
            SetWardrobeUIOff();
        }
        else
        {
            SetWardrobeUIOn();
        }
        
        
        
    }


    public void SetWardrobeUIOn()
    {
        uiEnabled = true;
        WardrobeCanvas.alpha = 1;
        WardrobeCanvas.blocksRaycasts = true;
        WardrobeCanvas.interactable = true;

        GameMaster.Instance.PLAYERBUSY = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void SetWardrobeUIOff(bool ignoreonpause = false)
    {
        if (ignoreonpause) return;
        uiEnabled = false;
        WardrobeCanvas.alpha = 0;
        WardrobeCanvas.blocksRaycasts = false;
        WardrobeCanvas.interactable = false;
        
        GameMaster.Instance.PLAYERBUSY = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (GameMaster.Instance.PauseManager.IsPaused)
        {
            GameMaster.Instance.PauseManager.UnpauseGame();
        }
    }

    private void Start()
    {
        SetWardrobeUIOff();

        EventManager.OnPaused += SetWardrobeUIOff;
    }


    private void OnEnable()
    {
        if (SearchInput != null)
            SearchInput.onValueChanged.AddListener(OnSearchChanged);

        if (FilterDropdown != null)
            FilterDropdown.onValueChanged.AddListener(OnFilterChanged);

        if (StatsFoldoutButton != null) StatsFoldoutButton.onClick.AddListener(ToggleStats);

        WardrobeToggleAction.action.performed += ToggleWardrobeUI;
        
        SetupFilterDropdown();
        RefreshUI();
    }

    private void OnDisable()
    {
        if (SearchInput != null) SearchInput.onValueChanged.RemoveListener(OnSearchChanged);

        if (FilterDropdown != null) FilterDropdown.onValueChanged.RemoveListener(OnFilterChanged);

        if (StatsFoldoutButton != null) StatsFoldoutButton.onClick.RemoveListener(ToggleStats);
    }

    private void SetupFilterDropdown()
    {
        if (FilterDropdown == null) { return; }

        List<string> options = new List<string>
        {
            "All",
            "Band A",
            "Band B",
            "Band C",
            "Band D",
            "Band E",
            "Band F",
            "Band G",
            "Band H",
            "Unbanded",
            "Work",
            "Main",
            "Pyjamas",
            "Night Out",
            "Special",
            "Storyline",
            "Undergarments",
            "Deleted"
        };

        FilterDropdown.ClearOptions();
        FilterDropdown.AddOptions(options);
        FilterDropdown.value = 0;
        FilterDropdown.RefreshShownValue();
    }

    private void OnSearchChanged(string value)
    {
        RefreshOutfitList();
    }

    private void OnFilterChanged(int value)
    {
        CurrentFilter = (OutfitFilter)value;
        RefreshOutfitList();
    }

    public void RefreshUI()
    {
        RefreshOutfitList();
        RefreshStats();
    }

    public void RefreshOutfitList()
    {
        if (NorasWardrobe == null || OutfitContent == null) { return; }

        ClearChildren(OutfitContent);

        List<Outfit> allOutfits = NorasWardrobe.Outfits
            .Where(o => o != null && o.thisOutfit != OutfitName.None)
            .ToList();

        string query = SearchInput != null
            ? SearchInput.text.Trim().ToLowerInvariant()
            : string.Empty;

        foreach (OutfitType type in OutfitSectionOrder)
        {
            List<Outfit> outfits = allOutfits
                .Where(o => o.outfitType == type)
                .Where(PassesFilter)
                .Where(o => MatchesSearch(o, query))
                .ToList();

            if (outfits.Count == 0) { continue; }

            CreateSection(type, outfits);
        }
    }

    private bool PassesFilter(Outfit outfit)
    {
        switch (CurrentFilter)
        {
            case OutfitFilter.BandA: return outfit.outfitBand == OutfitBand.A;
            case OutfitFilter.BandB: return outfit.outfitBand == OutfitBand.B;
            case OutfitFilter.BandC: return outfit.outfitBand == OutfitBand.C;
            case OutfitFilter.BandD: return outfit.outfitBand == OutfitBand.D;
            case OutfitFilter.BandE: return outfit.outfitBand == OutfitBand.E;
            case OutfitFilter.BandF: return outfit.outfitBand == OutfitBand.F;
            case OutfitFilter.BandG: return outfit.outfitBand == OutfitBand.G;
            case OutfitFilter.BandH: return outfit.outfitBand == OutfitBand.H;
            case OutfitFilter.Unbanded: return outfit.outfitBand == OutfitBand.Unbanded;
            case OutfitFilter.TypeWork: return outfit.outfitType == OutfitType.Work;
            case OutfitFilter.TypeMain: return outfit.outfitType == OutfitType.Main;
            case OutfitFilter.TypePyjamas: return outfit.outfitType == OutfitType.Pyjamas;
            case OutfitFilter.TypeNightOut: return outfit.outfitType == OutfitType.NightOut;
            case OutfitFilter.TypeSpecial: return outfit.outfitType == OutfitType.Special;
            case OutfitFilter.TypeStoryline: return outfit.outfitType == OutfitType.Storyline;
            case OutfitFilter.TypeUndergarments: return outfit.outfitType == OutfitType.Undergarments;
            case OutfitFilter.TypeDeleted: return outfit.outfitType == OutfitType.Deleted;
            default: return true;
        }
    }

    private bool MatchesSearch(Outfit outfit, string query)
    {
        if (string.IsNullOrEmpty(query)) { return true; }

        if (outfit.thisOutfit.ToString().ToLowerInvariant().Contains(query))
            return true;

        if (!string.IsNullOrEmpty(outfit.outfitTitle) &&
            outfit.outfitTitle.ToLowerInvariant().Contains(query))
            return true;

        if (int.TryParse(query, out int numericQuery) &&
            (int)outfit.thisOutfit == numericQuery)
            return true;

        if (query.StartsWith("band"))
        {
            string band = query.Substring(4).Trim();

            if (outfit.outfitBand.ToString().ToLowerInvariant() == band)
                return true;
        }

        return false;
    }

    private void CreateSection(OutfitType type, List<Outfit> outfits)
    {
        int typeIndex = Array.IndexOf(OutfitSectionOrder, type);

        TMP_Text header = Instantiate(SectionHeaderPrefab, OutfitContent);
        header.text = GetSectionLabel(type);
        header.color = OutfitTypeColours[typeIndex];

        GameObject gridObject = new GameObject(
            type + " Outfit Grid",
            typeof(RectTransform),
            typeof(GridLayoutGroup),
            typeof(ContentSizeFitter)
        );

        gridObject.transform.SetParent(OutfitContent, false);

        GridLayoutGroup grid = gridObject.GetComponent<GridLayoutGroup>();
        grid.cellSize = OutfitButtonSize;
        grid.spacing = OutfitButtonSpacing;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = Mathf.Max(1, OutfitColumns);
        grid.childAlignment = TextAnchor.MiddleCenter;

        ContentSizeFitter fitter = gridObject.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        foreach (Outfit outfit in outfits)
        {
            CreateOutfitButton(outfit, gridObject.transform);
        }
    }

    private string GetSectionLabel(OutfitType type)
    {
        switch (type)
        {
            case OutfitType.Storyline: return "Storyline Outfits";
            case OutfitType.Work: return "Work Outfits";
            case OutfitType.Main: return "Main Outfits";
            case OutfitType.Pyjamas: return "PJs";
            case OutfitType.NightOut: return "Night Out";
            case OutfitType.Special: return "Special Outfits";
            case OutfitType.Undergarments: return "Undergarments";
            case OutfitType.Deleted: return "Deleted Outfits";
            default: return type.ToString();
        }
    }

    private void CreateOutfitButton(Outfit outfit, Transform parent)
    {
        Button button = Instantiate(OutfitButtonPrefab, parent);

        TMP_Text label = button.GetComponentInChildren<TMP_Text>();

        if (label != null)
        {
            label.text = string.IsNullOrEmpty(outfit.outfitTitle)
                ? outfit.thisOutfit.ToString()
                : outfit.outfitTitle;
        }

        int typeIndex = Array.IndexOf(OutfitSectionOrder, outfit.outfitType);

        if (typeIndex >= 0 && typeIndex < OutfitTypeColours.Length)
        {
            Color outfitColour = OutfitTypeColours[typeIndex];

            Image buttonImage = button.GetComponent<Image>();

            if (buttonImage != null)
                buttonImage.color = outfitColour;
        }

        button.onClick.AddListener(() => SelectOutfit(outfit.thisOutfit));
    }

    private void SelectOutfit(OutfitName outfit)
    {
        if (NorasWardrobe == null) { return; }

        if (NorasWardrobe.PreviewEnabled)
        {
            NorasWardrobe.SetMainOutfitPreview(outfit);
        }
        else
        {
            NorasWardrobe.ToggleOutfit(outfit);
        }

        RefreshStats();
    }

    private void ToggleStats()
    {
        if (StatsPanel == null) { return; }

        StatsPanel.SetActive(!StatsPanel.activeSelf);
    }

    public void RefreshStats()
    {
        if (NorasWardrobe == null || StatsText == null) { return; }

        List<Outfit> outfits = NorasWardrobe.Outfits
            .Where(o => o != null && o.thisOutfit != OutfitName.None)
            .ToList();

        int total = outfits.Count;
        int deleted = outfits.Count(o => o.outfitType == OutfitType.Deleted);
        int spawnable = outfits.Count(o =>
            o.SpawnAs && o.outfitType != OutfitType.Deleted);

        System.Text.StringBuilder stats = new System.Text.StringBuilder();

        stats.AppendLine($"Number of outfits: {total}");
        stats.AppendLine();

        foreach (OutfitType type in Enum.GetValues(typeof(OutfitType)))
        {
            int count = outfits.Count(o => o.outfitType == type);
            int canSpawn = outfits.Count(o =>
                o.outfitType == type &&
                o.SpawnAs &&
                o.outfitType != OutfitType.Deleted);

            stats.AppendLine(
                $"{count} {type}, of which {canSpawn} are spawnable.");
        }

        stats.AppendLine();
        stats.AppendLine("Outfits by band:");

        foreach (OutfitBand band in Enum.GetValues(typeof(OutfitBand)))
        {
            int bandTotal = outfits.Count(o => o.outfitBand == band);
            int bandDeleted = outfits.Count(o =>
                o.outfitBand == band &&
                o.outfitType == OutfitType.Deleted);

            int bandSpawnable = outfits.Count(o =>
                o.outfitBand == band &&
                o.SpawnAs &&
                o.outfitType != OutfitType.Deleted);

            string warning = bandSpawnable == 0
                ? " - EMPTY, skipped when spawning"
                : string.Empty;

            stats.AppendLine(
                $"{bandTotal - bandDeleted} Outfits for Band {band} " +
                $"({bandTotal} - {bandDeleted} Deleted), " +
                $"{bandSpawnable} spawnable{warning}");
        }

        stats.AppendLine();
        stats.AppendLine($"{deleted} Deleted Outfits");
        stats.AppendLine($"{spawnable} Can be used when spawning Nora");
        stats.AppendLine();
        stats.AppendLine($"Total {total} Outfits");
        stats.AppendLine($"Current Outfit: {NorasWardrobe.currentOutfit}");

        stats.AppendLine();
        stats.AppendLine("ITEM USAGE");

        AppendUsageStats(stats, outfits);

        StatsText.text = stats.ToString() + "\n\n// end of stats";

        Canvas.ForceUpdateCanvases();

        StatsText.ForceMeshUpdate();

        float textHeight = StatsText.preferredHeight;

        RectTransform textRect = StatsText.rectTransform;
        textRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, textHeight);

        RectTransform contentRect = StatsScrollView.content;
        contentRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, textHeight);

        Canvas.ForceUpdateCanvases();

        StatsScrollView.verticalNormalizedPosition = 1f;
    }

    private void AppendUsageStats(System.Text.StringBuilder stats, List<Outfit> outfits)
    {
        AppendUsageCategory(stats, "Hair", outfits, o => o.Hair);
        AppendUsageCategory(stats, "Body", outfits, o => o.Body);
        AppendUsageCategory(stats, "Glasses", outfits, o => o.Glasses);
        AppendUsageCategory(stats, "Shoes", outfits, o => o.Shoes);
        AppendUsageCategory(stats, "Necklace", outfits, o => o.Necklace);
        AppendUsageCategory(stats, "Eyes", outfits, o => o.Eyes);
        AppendUsageCategory(stats, "Hat", outfits, o => o.Hat);
        AppendUsageCategory(stats, "Wings", outfits, o => o.Wings);
        AppendUsageCategory(stats, "Apron", outfits, o => o.Apron);
        AppendUsageCategory(stats, "Choker", outfits, o => o.Choker);
        AppendUsageCategory(stats, "Vice", outfits, o => o.Vice);
    }

    private void AppendUsageCategory<T>(
        System.Text.StringBuilder stats,
        string title,
        List<Outfit> outfits,
        Func<Outfit, T> selector) where T : struct
    {
        Dictionary<T, int> counts = outfits
            .GroupBy(selector)
            .ToDictionary(g => g.Key, g => g.Count());

        stats.AppendLine();
        stats.AppendLine(title);

        foreach (T value in Enum.GetValues(typeof(T)))
        {
            if (value.ToString() == "None") { continue; }

            counts.TryGetValue(value, out int count);

            stats.AppendLine(
                count == 0
                    ? $"  {value}: unused"
                    : $"  {value}: {count}");
        }
    }

    private static void ClearChildren(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
    }
}
