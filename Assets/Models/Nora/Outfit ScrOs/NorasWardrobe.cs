using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = UnityEngine.Random;
#if UNITY_EDITOR
using UnityEditor;
#endif


public class NorasWardrobe : MonoBehaviour
{
    [Header("Settings")] 
    public bool DebugMode;

    public bool FilterUnbandedAndUnspawnFromPrevNext;
    public bool UnressedOnLoad;
    public bool PreviewEnabled;

    [Header("Current Outfit")]
    public OutfitName currentOutfit = OutfitName.Work;

    [Header("Preview Character Root")]
    public GameObject SkinnedMeshRendererParentOutfitsPreview;
    public GameObject SkinnedMeshRendererParentAccessoriesPreview;
    public GameObject SkinnedMeshRendererParentBodiesPreview;
    public GameObject SkinnedMeshRendererParentEyesPreview;

    [Header("Preview Body")]
    public SkinnedMeshRenderer BodyPreview;

    [Header("Preview Body Types")]
    public SkinnedMeshRenderer NormalBodyPreview;
    public SkinnedMeshRenderer SunBodyPreview;
    public SkinnedMeshRenderer PapilioBodyPreview;
    public SkinnedMeshRenderer CloudBodyPreview;
    public SkinnedMeshRenderer LightningBodyPreview;
    public SkinnedMeshRenderer IndianBodyPreview;
    public SkinnedMeshRenderer IndianHeelsBodyPreview;
    public SkinnedMeshRenderer AsianBodyPreview;
    public SkinnedMeshRenderer AsianHeelsBodyPreview;
    public SkinnedMeshRenderer HispanicBodyPreview;
    public SkinnedMeshRenderer HispanicHeelsBodyPreview;
    public SkinnedMeshRenderer BlackBodyPreview;
    public SkinnedMeshRenderer BlackHeelsBodyPreview;
    public SkinnedMeshRenderer PaleBodyPreview;
    public SkinnedMeshRenderer PaleHeelsBodyPreview;
    public SkinnedMeshRenderer PapilioBodyForHeelsBodyPreview;
    public SkinnedMeshRenderer DemonBodyBodyPreview;
    public SkinnedMeshRenderer DemonBodyForHeelsBodyPreview;
    public SkinnedMeshRenderer SerpientBodyBodyPreview;
    public SkinnedMeshRenderer SerpientBodyHeelsBodyPreview;
    public SkinnedMeshRenderer SilicantBodyBodyPreview;
    public SkinnedMeshRenderer SilicantBodyForHeelsBodyPreview;
    public SkinnedMeshRenderer BodPlaceholder8BodyPreview;
    public SkinnedMeshRenderer BodPlaceholder9BodyPreview;
    public SkinnedMeshRenderer PapilioBodyForHeels0BodyPreview;
    public SkinnedMeshRenderer BodyForHighHeelsBodyPreview;

    [Header("Preview Eyes")]
    public SkinnedMeshRenderer DefaultEyesPreview;
    public SkinnedMeshRenderer SunEyesPreview;
    public SkinnedMeshRenderer LightningEyesPreview;
    public SkinnedMeshRenderer ButterflyEyesPreview;
    public SkinnedMeshRenderer CloudEyesPreview;
    public SkinnedMeshRenderer InvisibleEyesPreview;
    public SkinnedMeshRenderer DemonEyesEyesPreview;
    public SkinnedMeshRenderer SerpientEyesEyesPreview;
    public SkinnedMeshRenderer SilicantEyesEyesPreview;
    public SkinnedMeshRenderer EyPlaceholder4EyesPreview;

    [Header("Preview Accessories")]
    public SkinnedMeshRenderer ButterflyWingsPreview;
    public SkinnedMeshRenderer AngelWingsPreview;
    public SkinnedMeshRenderer WingPlaceholder2Preview;
    public SkinnedMeshRenderer WingPlaceholder3Preview;
    public SkinnedMeshRenderer WingPlaceholder4Preview;
    public SkinnedMeshRenderer WingPlaceholder5Preview;
    public SkinnedMeshRenderer OverallPreview;
    public SkinnedMeshRenderer ApronPlaceholder1Preview;
    public SkinnedMeshRenderer ApronPlaceholder2Preview;
    public SkinnedMeshRenderer ApronPlaceholder3Preview;
    public SkinnedMeshRenderer ApronPlaceholder4Preview;
    public SkinnedMeshRenderer ApronPlaceholder5Preview;
    public SkinnedMeshRenderer HatPreview;
    public SkinnedMeshRenderer HatPlaceholder1Preview;
    public SkinnedMeshRenderer HatPlaceholder2Preview;
    public SkinnedMeshRenderer HatPlaceholder3Preview;
    public SkinnedMeshRenderer HatPlaceholder4Preview;
    public SkinnedMeshRenderer HatPlaceholder5Preview;
    public SkinnedMeshRenderer ChokerPreview;
    public SkinnedMeshRenderer WhiteLaceChokerPreview;
    public SkinnedMeshRenderer BlackLaceChokerPreview;
    public SkinnedMeshRenderer JezebelleChokerPreview;
    public SkinnedMeshRenderer ChokerPlaceholder4Preview;
    public SkinnedMeshRenderer ChokerPlaceholder5Preview;
    public SkinnedMeshRenderer CigarettePreview;
    public SkinnedMeshRenderer VicePlaceholder1Preview;
    public SkinnedMeshRenderer VicePlaceholder2Preview;
    public SkinnedMeshRenderer VicePlaceholder3Preview;
    public SkinnedMeshRenderer VicePlaceholder4Preview;
    public SkinnedMeshRenderer VicePlaceholder5Preview;

    [Header("Preview Shoes")]
    public SkinnedMeshRenderer WorkFlatsShoesPreview;
    public SkinnedMeshRenderer SilentShoesShoesPreview;
    public SkinnedMeshRenderer SandalsShoesPreview;
    public SkinnedMeshRenderer BootsShoesPreview;
    public SkinnedMeshRenderer WhiteFlatsShoesPreview;
    public SkinnedMeshRenderer ShittyTrainersShoesPreview;
    public SkinnedMeshRenderer FMBShoesPreview;
    public SkinnedMeshRenderer BlackBowFlatsShoesPreview;
    public SkinnedMeshRenderer WhiteBowFlatsShoesPreview;
    public SkinnedMeshRenderer BlackBootsShoesPreview;
    public SkinnedMeshRenderer BlackFMBShoesPreview;
    public SkinnedMeshRenderer PrimAndProperShoesPreview;
    public SkinnedMeshRenderer PinkBowFlatsShoesPreview;
    public SkinnedMeshRenderer WhiteFMBShoesPreview;
    public SkinnedMeshRenderer RedFMBShoesPreview;
    public SkinnedMeshRenderer HeelsShoesPreview;
    public SkinnedMeshRenderer StraplessHeelsBlackShoesPreview;
    public SkinnedMeshRenderer StraplessHeelsRedShoesPreview;
    public SkinnedMeshRenderer StraplessHeelsPinkShoesPreview;
    public SkinnedMeshRenderer StraplessHeelsSilverShoesPreview;
    public SkinnedMeshRenderer WhiteBalletShoesShoesPreview;

    [Header("Preview Hair")]
    public SkinnedMeshRenderer LongBrownHairPreview;
    public SkinnedMeshRenderer WorkHairPreview;
    public SkinnedMeshRenderer WorkHairTwoPreview;
    public SkinnedMeshRenderer CasualHairPreview;
    public SkinnedMeshRenderer PyjamaHairPreview;
    public SkinnedMeshRenderer DatingHairPreview;
    public SkinnedMeshRenderer PapilioHairPreview;
    public SkinnedMeshRenderer OutHairPreview;
    public SkinnedMeshRenderer HomelessHairPreview;
    public SkinnedMeshRenderer TwinTailsHairPreview;
    public SkinnedMeshRenderer UpHairPreview;
    public SkinnedMeshRenderer UpDoPreview;
    public SkinnedMeshRenderer SunHairPreview;
    public SkinnedMeshRenderer HeartHairPreview;
    public SkinnedMeshRenderer CloudHairPreview;
    public SkinnedMeshRenderer AngelHairPreview;
    public SkinnedMeshRenderer BlondeHairPreview;
    public SkinnedMeshRenderer GingerHairPreview;
    public SkinnedMeshRenderer GingerTwinTailsPreview;
    public SkinnedMeshRenderer BlondeTwinTailsPreview;
    public SkinnedMeshRenderer DagnyHairPreview;
    public SkinnedMeshRenderer AsymmetricalHairPreview;
    public SkinnedMeshRenderer ShortMessyHairPreview;
    public SkinnedMeshRenderer BitchyBobPreview;
    public SkinnedMeshRenderer LongPlaittedHairPreview;
    public SkinnedMeshRenderer SweetBobPreview;
    public SkinnedMeshRenderer DemonHairPreview;
    public SkinnedMeshRenderer SerpientHairPreview;
    public SkinnedMeshRenderer SilicantHairPreview;
    public SkinnedMeshRenderer HaPlaceholder7Preview;
    public SkinnedMeshRenderer HaPlaceholder8Preview;
    public SkinnedMeshRenderer HaPlaceholder9Preview;


    [Header("Preview Necklace")]
    public SkinnedMeshRenderer ButterflyNecklacePreview;
    public SkinnedMeshRenderer PearlsNecklacePreview;
    public SkinnedMeshRenderer CrossNecklacePreview;
    public SkinnedMeshRenderer HeartNecklacePreview;
    public SkinnedMeshRenderer AngelNecklacePreview;
    public SkinnedMeshRenderer CasualChokerNecklacePreview;
    public SkinnedMeshRenderer StarNecklacePreview;
    public SkinnedMeshRenderer AnkhNecklacePreview;
    public SkinnedMeshRenderer CelticKnotNecklacePreview;
    public SkinnedMeshRenderer CherriesNecklacePreview;
    public SkinnedMeshRenderer LoveNecklacePreview;
    
    [Header("Preview Glasses")]
    public SkinnedMeshRenderer ProfessionalGlassesPreview;
    public SkinnedMeshRenderer ProfessionalGlassesOnHeadPreview;
    public SkinnedMeshRenderer GlaPlaceholder2GlassesPreview;
    public SkinnedMeshRenderer GlaPlaceholder3GlassesPreview;
    public SkinnedMeshRenderer GlaPlaceholder4GlassesPreview;
    
    [Header("Character Root")]
    public GameObject SkinnedMeshRendererParentOutfits;
    public GameObject SkinnedMeshRendererParentAccessories;
    public GameObject SkinnedMeshRendererParentBodies;
    public GameObject SkinnedMeshRendererParentEyes;
    
    [Header("Body")]
    public SkinnedMeshRenderer Body;

    [Header("Body Types")]
    public SkinnedMeshRenderer NormalBody;
    public SkinnedMeshRenderer SunBody;
    public SkinnedMeshRenderer PapilioBody;
    public SkinnedMeshRenderer CloudBody;
    public SkinnedMeshRenderer LightningBody;
    public SkinnedMeshRenderer IndianBody;
    public SkinnedMeshRenderer IndianHeelsBody;
    public SkinnedMeshRenderer AsianBody;
    public SkinnedMeshRenderer AsianHeelsBody;
    public SkinnedMeshRenderer HispanicBody;
    public SkinnedMeshRenderer HispanicHeelsBody;
    public SkinnedMeshRenderer BlackBody;
    public SkinnedMeshRenderer BlackHeelsBody;
    public SkinnedMeshRenderer PaleBody;
    public SkinnedMeshRenderer PaleHeelsBody;
    public SkinnedMeshRenderer PapilioBodyForHeelsBody;
    public SkinnedMeshRenderer DemonBodyBody;
    public SkinnedMeshRenderer DemonBodyForHeelsBody;
    public SkinnedMeshRenderer SerpientBodyBody;
    public SkinnedMeshRenderer SerpientBodyHeelsBody;
    public SkinnedMeshRenderer SilicantBodyBody;
    public SkinnedMeshRenderer SilicantBodyForHeelsBody;
    public SkinnedMeshRenderer BodPlaceholder8Body;
    public SkinnedMeshRenderer BodPlaceholder9Body;
    public SkinnedMeshRenderer PapilioBodyForHeels0Body;
    public SkinnedMeshRenderer BodyForHighHeelsBody;

    [Header("Eyes")]
    public SkinnedMeshRenderer DefaultEyes;
    public SkinnedMeshRenderer SunEyes;
    public SkinnedMeshRenderer LightningEyes;
    public SkinnedMeshRenderer ButterflyEyes;
    public SkinnedMeshRenderer CloudEyes;
    public SkinnedMeshRenderer InvisibleEyes;
    public SkinnedMeshRenderer DemonEyesEyes;
    public SkinnedMeshRenderer SerpientEyesEyes;
    public SkinnedMeshRenderer SilicantEyesEyes;
    public SkinnedMeshRenderer EyPlaceholder4Eyes;

    [Header("Accessories")]
    public SkinnedMeshRenderer ButterflyWings;
    public SkinnedMeshRenderer AngelWings;
    public SkinnedMeshRenderer WingPlaceholder2;
    public SkinnedMeshRenderer WingPlaceholder3;
    public SkinnedMeshRenderer WingPlaceholder4;
    public SkinnedMeshRenderer WingPlaceholder5;
    public SkinnedMeshRenderer Overall;
    public SkinnedMeshRenderer ApronPlaceholder1;
    public SkinnedMeshRenderer ApronPlaceholder2;
    public SkinnedMeshRenderer ApronPlaceholder3;
    public SkinnedMeshRenderer ApronPlaceholder4;
    public SkinnedMeshRenderer ApronPlaceholder5;
    public SkinnedMeshRenderer Hat;
    public SkinnedMeshRenderer HatPlaceholder1;
    public SkinnedMeshRenderer HatPlaceholder2;
    public SkinnedMeshRenderer HatPlaceholder3;
    public SkinnedMeshRenderer HatPlaceholder4;
    public SkinnedMeshRenderer HatPlaceholder5;
    public SkinnedMeshRenderer Choker;
    public SkinnedMeshRenderer WhiteLaceChoker;
    public SkinnedMeshRenderer BlackLaceChoker;
    public SkinnedMeshRenderer JezebelleChoker;
    public SkinnedMeshRenderer ChokerPlaceholder4;
    public SkinnedMeshRenderer ChokerPlaceholder5;
    public SkinnedMeshRenderer Cigarette;
    public SkinnedMeshRenderer VicePlaceholder1;
    public SkinnedMeshRenderer VicePlaceholder2;
    public SkinnedMeshRenderer VicePlaceholder3;
    public SkinnedMeshRenderer VicePlaceholder4;
    public SkinnedMeshRenderer VicePlaceholder5;

    [Header("Shoes")]
    public SkinnedMeshRenderer WorkFlatsShoes;
    public SkinnedMeshRenderer SilentShoesShoes;
    public SkinnedMeshRenderer SandalsShoes;
    public SkinnedMeshRenderer BootsShoes;
    public SkinnedMeshRenderer WhiteFlatsShoes;
    public SkinnedMeshRenderer ShittyTrainersShoes;
    public SkinnedMeshRenderer FMBShoes;
    public SkinnedMeshRenderer BlackBowFlatsShoes;
    public SkinnedMeshRenderer WhiteBowFlatsShoes;
    public SkinnedMeshRenderer BlackBootsShoes;
    public SkinnedMeshRenderer BlackFMBShoes;
    public SkinnedMeshRenderer PrimAndProperShoes;
    public SkinnedMeshRenderer PinkBowFlatsShoes;
    public SkinnedMeshRenderer WhiteFMBShoes;
    public SkinnedMeshRenderer RedFMBShoes;
    public SkinnedMeshRenderer HeelsShoes;
    public SkinnedMeshRenderer StraplessHeelsBlackShoes;
    public SkinnedMeshRenderer StraplessHeelsRedShoes;
    public SkinnedMeshRenderer StraplessHeelsPinkShoes;
    public SkinnedMeshRenderer StraplessHeelsSilverShoes;
    public SkinnedMeshRenderer WhiteBalletShoesShoes;

    [Header("Hair")]
    public SkinnedMeshRenderer LongBrownHair;
    public SkinnedMeshRenderer WorkHair;
    public SkinnedMeshRenderer WorkHairTwo;
    public SkinnedMeshRenderer CasualHair;
    public SkinnedMeshRenderer PyjamaHair;
    public SkinnedMeshRenderer DatingHair;
    public SkinnedMeshRenderer PapilioHair;
    public SkinnedMeshRenderer OutHair;
    public SkinnedMeshRenderer HomelessHair;
    public SkinnedMeshRenderer TwinTailsHair;
    public SkinnedMeshRenderer UpHair;
    public SkinnedMeshRenderer UpDo;
    public SkinnedMeshRenderer SunHair;
    public SkinnedMeshRenderer HeartHair;
    public SkinnedMeshRenderer CloudHair;
    public SkinnedMeshRenderer AngelHair;
    public SkinnedMeshRenderer BlondeHair;
    public SkinnedMeshRenderer GingerHair;
    public SkinnedMeshRenderer GingerTwinTails;
    public SkinnedMeshRenderer BlondeTwinTails;
    public SkinnedMeshRenderer DagnyHair;
    public SkinnedMeshRenderer AsymmetricalHair;
    public SkinnedMeshRenderer ShortMessyHair;
    public SkinnedMeshRenderer BitchyBob;
    public SkinnedMeshRenderer LongPlaittedHair;
    public SkinnedMeshRenderer SweetBob;
    public SkinnedMeshRenderer DemonHair;
    public SkinnedMeshRenderer SerpientHair;
    public SkinnedMeshRenderer SilicantHair;
    public SkinnedMeshRenderer HaPlaceholder7;
    public SkinnedMeshRenderer HaPlaceholder8;
    public SkinnedMeshRenderer HaPlaceholder9;
    
    [Header("Necklace")]
    public SkinnedMeshRenderer ButterflyNecklace;
    public SkinnedMeshRenderer PearlsNecklace;
    public SkinnedMeshRenderer CrossNecklace;
    public SkinnedMeshRenderer HeartNecklace;
    public SkinnedMeshRenderer AngelNecklace;
    public SkinnedMeshRenderer CasualChokerNecklace;
    public SkinnedMeshRenderer StarNecklace;
    public SkinnedMeshRenderer AnkhNecklace;
    public SkinnedMeshRenderer CelticKnotNecklace;
    public SkinnedMeshRenderer CherriesNecklace;
    public SkinnedMeshRenderer LoveNecklace;
    
    [Header("Glasses")]
    public SkinnedMeshRenderer ProfessionalGlasses;
    public SkinnedMeshRenderer ProfessionalGlassesOnHead;
    public SkinnedMeshRenderer GlaPlaceholder2Glasses;
    public SkinnedMeshRenderer GlaPlaceholder3Glasses;
    public SkinnedMeshRenderer GlaPlaceholder4Glasses;
    
    [Header("Outfits")]
    public List<Outfit> Outfits = new List<Outfit>();

    [Header("Jigglers")]
    public GameObject JiggleLeftBoob;
    public GameObject JiggleRightBoob;
    public GameObject JiggleLeftButtcheek;
    public GameObject JiggleRightButtcheek;

    [Header("Input")]
    public InputActionReference nextOutfit;
    public InputActionReference previousOutfit;
    public InputActionReference holdToggleDebug;
    public InputActionReference holdToggleUndress;

    private const string StoredOutfitKey = "NorasOutfit";
    private const string BurnedOutfitsKey = "BurnedOutfits";

    private bool _hasStarted;
    private bool _burnedLoaded;

    private Dictionary<OutfitName, Outfit> _outfitLookup = new Dictionary<OutfitName, Outfit>();

    private static readonly OutfitBand[] AllBands = (OutfitBand[])Enum.GetValues(typeof(OutfitBand));

    private static readonly OutfitBand[] FinalBands =
    {
        OutfitBand.A,
        OutfitBand.B,
        OutfitBand.C,
        OutfitBand.D,
        OutfitBand.E,
        OutfitBand.F,
        OutfitBand.G,
        OutfitBand.H
    };

    private static readonly OutfitType[] InspectorSectionOrder =
    {
        OutfitType.Work,
        OutfitType.Undergarments,
        OutfitType.Pyjamas,
        OutfitType.Storyline,
        OutfitType.Special,
        OutfitType.NightOut,
        OutfitType.Main,
        OutfitType.Deleted
    };

    private List<OutfitName> _inspectorOrderedOutfits;

    public List<OutfitName> BurnedOutfits = new List<OutfitName>();


    private void Awake()
    {
        BuildOutfitLookup();
    }

    private void Start()
    {
        SetupAccessories();
        SetupHair();
        SetupShoes();
        SetupNecklaces();
        SetupGlasses();
        SetupBodies();
        SetupEyes();
        SetupAccessoriesPreview();
        SetupHairPreview();
        SetupShoesPreview();
        SetupNecklacesPreview();
        SetupGlassesPreview();
        SetupBodiesPreview();
        SetupEyesPreview();

        if (!UnressedOnLoad) 
        { SwitchToOutfit(OutfitName.Work); }
        else { DisableAllMainOutfits(); }

        _hasStarted = true;

        SetupInput();

        EnsureBurnedOutfitsLoaded();

    }


    private void EnsureBurnedOutfitsLoaded()
    {
        if (_burnedLoaded) { return; }
        if (!Application.isPlaying) { return; }
        if (StoredPrefs.Instance == null || !StoredPrefs.Instance.IsReady) { return; }

        BurnedOutfits = new List<OutfitName>(StoredPrefs.Instance.GetCollection<List<OutfitName>>(BurnedOutfitsKey));
        _burnedLoaded = true;
    }

    private bool IsBurnableOutfit(OutfitName outfit)
    {
        if (outfit == OutfitName.Angel) { return false; }

        Outfit data = GetOutfit(outfit);
        return data != null && IsBandedType(data.outfitType);
    }

    public bool IsOutfitBurned(OutfitName outfit)
    {
        EnsureBurnedOutfitsLoaded();
        return IsBurnableOutfit(outfit) && BurnedOutfits.Contains(outfit);
    }

    public bool IsOutfitRestorable(OutfitName outfit)
    {
        if (outfit == OutfitName.None) { return false; }

        Outfit data = GetOutfit(outfit);

        if (data == null) { return false; }
        if (data.outfitType == OutfitType.Deleted) { return false; }

        return !IsOutfitBurned(outfit);
    }

    public bool AreAllFinalBandsBurned()
    {
        int totalCount = 0;

        foreach (OutfitBand band in FinalBands)
        {
            totalCount += GetBandPool(band, false).Count;

            if (GetBandPool(band, true).Count > 0) { return false; }
        }

        return totalCount > 0;
    }
    
    public void BurnOutfit()
    {
        if (currentOutfit == OutfitName.None) { return; }

        if (!IsBurnableOutfit(currentOutfit)) { return; }

        EnsureBurnedOutfitsLoaded();

        if (!_burnedLoaded)
        {
            Debug.LogWarning($"NorasWardrobe: StoredPrefs is not ready, {currentOutfit} could not be burned.");
            return;
        }

        if (!BurnedOutfits.Contains(currentOutfit))
        {
            BurnedOutfits.Add(currentOutfit);

            StoredPrefs.Instance.SetCollection(BurnedOutfitsKey, BurnedOutfits, CollectionType.list);
            StoredPrefs.Instance.Save();
        }
    }
    
    

    private void OnValidate()
    {
        _outfitLookup = null;
        _inspectorOrderedOutfits = null;
    }

    private void SetupInput()
    {
        if (holdToggleDebug != null) { holdToggleDebug.action.performed += OnToggleDebug; }
        if (nextOutfit != null) { nextOutfit.action.performed += OnNextOutfit; }
        if (previousOutfit != null) { previousOutfit.action.performed += OnPreviousOutfit; }
        if (holdToggleUndress != null) { holdToggleUndress.action.performed += Undress; }
    }

    private void OnToggleDebug(InputAction.CallbackContext ctx) { ToggleDebug(); }
    private void OnNextOutfit(InputAction.CallbackContext ctx) { NextOutfit(); }
    private void OnPreviousOutfit(InputAction.CallbackContext ctx) { PreviousOutfit(); }

    private void OnDisable()
    {
        if (nextOutfit != null) { nextOutfit.action.performed -= OnNextOutfit; }
        if (previousOutfit != null) { previousOutfit.action.performed -= OnPreviousOutfit; }
        if (holdToggleDebug != null) { holdToggleDebug.action.performed -= OnToggleDebug; }
        if (holdToggleUndress != null) { holdToggleUndress.action.performed -= Undress; }
    }



    private void ToggleDebug()
    {
        DebugMode = !DebugMode;
    }


    private void PersistCurrentOutfit(OutfitName outfit)
    {
        if (!Application.isPlaying) { return; }

        if (!_hasStarted) { return; }

        if (outfit == OutfitName.None) { return; }

        if (StoredPrefs.Instance == null || !StoredPrefs.Instance.IsReady) { return; }

        if (StoredPrefs.Instance.GetInt(StoredOutfitKey, 0) == (int)outfit) { return; }

        StoredPrefs.Instance.SetInt(StoredOutfitKey, (int)outfit);
        StoredPrefs.Instance.Save();
    }
    
    
    private static bool IsBandedType(OutfitType type)
    {
        return type == OutfitType.Work || type == OutfitType.Main || type == OutfitType.NightOut || type == OutfitType.Special;
    }

    private bool IsOutfitSelectable(Outfit outfit)
    {
        return outfit != null && outfit.thisOutfit != OutfitName.None && IsOutfitSpawnable(outfit.thisOutfit);
    }

    private List<OutfitName> GetSelectableOutfits(Func<Outfit, bool> filter, bool excludeBurned)
    {
        EnsureBurnedOutfitsLoaded();

        if (Outfits == null) { return new List<OutfitName>(); }

        return Outfits
            .Where(o => IsOutfitSelectable(o) && filter(o) && (!excludeBurned || !BurnedOutfits.Contains(o.thisOutfit)))
            .Select(o => o.thisOutfit)
            .Distinct()
            .ToList();
    }

    private List<OutfitName> GetBandPool(OutfitBand band, bool excludeBurned)
    {
        return GetSelectableOutfits(o => IsBandedType(o.outfitType) && o.outfitBand == band, excludeBurned);
    }

    private void StoreOutfit(OutfitName outfit)
    {
        if (!Application.isPlaying) { return; }
        if (StoredPrefs.Instance == null || !StoredPrefs.Instance.IsReady) { return; }
        if (StoredPrefs.Instance.GetInt(StoredOutfitKey, 0) == (int)outfit) { return; }

        StoredPrefs.Instance.SetInt(StoredOutfitKey, (int)outfit);
        StoredPrefs.Instance.Save();
    }

    private void ApplySelectedOutfit(OutfitName selected)
    {
        ToggleOutfit(selected, true);
        StoreOutfit(selected);
    }

    public bool IsPyjamaTime()
    {
        if (GameMaster.Instance == null) { return false; }
        if (GameMaster.Instance.THISLEVEL != GAMELEVEL.NorasFlat) { return false; }

        DateTime now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, GameMaster.Instance.GameTimeZone);

        int hour = now.Hour;

        if (GameMaster.Instance.nightTimeStartsAt < GameMaster.Instance.nightTimeEndsAt)
        {
            return hour >= GameMaster.Instance.nightTimeStartsAt && hour < GameMaster.Instance.nightTimeEndsAt;
        }

        return hour >= GameMaster.Instance.nightTimeStartsAt || hour < GameMaster.Instance.nightTimeEndsAt;
    }

    public bool TryApplyPyjamas()
    {
        if (AreAllFinalBandsBurned()) { return false; }

        if (!IsPyjamaTime()) { return false; }

        List<OutfitName> pool = GetSelectableOutfits(o => o.outfitType == OutfitType.Pyjamas, false);

        if (pool.Count == 0) { return false; }

        if (pool.Count > 1) { pool.Remove(currentOutfit); }

        ToggleOutfit(pool[Random.Range(0, pool.Count)], true);

        return true;
    }

    public void SelectAndApplyFirstOutfit()
    {
        ApplySelectedOutfit(OutfitName.Work);
    }

    public void SelectAndApplyOutfitForDeaths(int deaths)
    {
        if (AreAllFinalBandsBurned())
        {
            if (currentOutfit != OutfitName.Angel)
            {
                ApplySelectedOutfit(OutfitName.Angel);
            }

            return;
        }

        if (TryApplyPyjamas()) { return; }

        foreach (OutfitBand band in AllBands)
        {
            List<OutfitName> pool = GetBandPool(band, true);

            if (pool.Count > 0)
            {
                ApplySelectedOutfit(pool[Random.Range(0, pool.Count)]);
                return;
            }
        }

        List<OutfitName> anyPool = GetSelectableOutfits(o => IsBandedType(o.outfitType), false);

        if (anyPool.Count == 0)
        {
            Debug.LogWarning("NorasWardrobe: No spawnable outfits exist.");
            return;
        }

        if (anyPool.Count > 1) { anyPool.Remove(currentOutfit); }

        ApplySelectedOutfit(anyPool[Random.Range(0, anyPool.Count)]);
    }
    
    
    private void ClearOutfitMeshes()
    {
        if (SkinnedMeshRendererParentOutfits == null) { return; }
        for (int i = SkinnedMeshRendererParentOutfits.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = SkinnedMeshRendererParentOutfits.transform.GetChild(i);
#if UNITY_EDITOR
            DestroyImmediate(child.gameObject);
#else
            Destroy(child.gameObject);
#endif
        }
    }

    private void ClearOutfitMeshesPreview()
    {
        if (SkinnedMeshRendererParentOutfitsPreview == null) { return; }
        for (int i = SkinnedMeshRendererParentOutfitsPreview.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = SkinnedMeshRendererParentOutfitsPreview.transform.GetChild(i);
#if UNITY_EDITOR
            DestroyImmediate(child.gameObject);
#else
            Destroy(child.gameObject);
#endif
        }
    }

    private void SetupGlasses()
    {
        Transform rootBone = Body != null ? Body.rootBone : null;
        Transform[] bones = Body != null ? Body.bones : null;

        SkinnedMeshRenderer[] allGlasses =
        {
            ProfessionalGlasses, ProfessionalGlassesOnHead, GlaPlaceholder2Glasses, GlaPlaceholder3Glasses, GlaPlaceholder4Glasses
        };

        foreach (var smr in allGlasses)
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
            smr.enabled = false;
        }
    }

    private void SetupGlassesPreview()
    {
        Transform rootBone = BodyPreview != null ? BodyPreview.rootBone : null;
        Transform[] bones = BodyPreview != null ? BodyPreview.bones : null;

        SkinnedMeshRenderer[] allGlassesPreview =
        {
            ProfessionalGlassesPreview, ProfessionalGlassesOnHeadPreview, GlaPlaceholder2GlassesPreview, GlaPlaceholder3GlassesPreview, GlaPlaceholder4GlassesPreview
        };

        foreach (var smr in allGlassesPreview)
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
            smr.enabled = false;
        }
    }
    
    
    private void SetupAccessories()
    {
        if (SkinnedMeshRendererParentAccessories == null) { return; }
        Transform rootBone = Body != null ? Body.rootBone : null;
        Transform[] bones = Body != null ? Body.bones : null;
        foreach (var smr in SkinnedMeshRendererParentAccessories.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
        }
    }

    private void SetupAccessoriesPreview()
    {
        if (SkinnedMeshRendererParentAccessoriesPreview == null) { return; }
        Transform rootBone = BodyPreview != null ? BodyPreview.rootBone : null;
        Transform[] bones = BodyPreview != null ? BodyPreview.bones : null;
        foreach (var smr in SkinnedMeshRendererParentAccessoriesPreview.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
        }
    }

    private void SetupBodies()
    {
        if (SkinnedMeshRendererParentBodies == null) { return; }
        Transform rootBone = Body != null ? Body.rootBone : null;
        Transform[] bones = Body != null ? Body.bones : null;
        foreach (var smr in SkinnedMeshRendererParentBodies.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
            EnsureUniqueBodyMaterials(smr);
        }
        SetBody(NoraBodies.Normal);
    }

    private void SetupBodiesPreview()
    {
        if (SkinnedMeshRendererParentBodiesPreview == null) { return; }
        Transform rootBone = BodyPreview != null ? BodyPreview.rootBone : null;
        Transform[] bones = BodyPreview != null ? BodyPreview.bones : null;
        foreach (var smr in SkinnedMeshRendererParentBodiesPreview.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
        }
        SetBodyPreview(NoraBodies.Normal);
    }

    private void SetupEyes()
    {
        if (SkinnedMeshRendererParentEyes == null) { return; }
        Transform rootBone = Body != null ? Body.rootBone : null;
        Transform[] bones = Body != null ? Body.bones : null;
        foreach (var smr in SkinnedMeshRendererParentEyes.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
        }
        SetEyes(Eyes.Default);
    }

    private void SetupEyesPreview()
    {
        if (SkinnedMeshRendererParentEyesPreview == null) { return; }
        Transform rootBone = BodyPreview != null ? BodyPreview.rootBone : null;
        Transform[] bones = BodyPreview != null ? BodyPreview.bones : null;
        foreach (var smr in SkinnedMeshRendererParentEyesPreview.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
        }
        SetEyesPreview(Eyes.Default);
    }

    private void SetupHair()
    {
        Transform rootBone = Body != null ? Body.rootBone : null;
        Transform[] bones = Body != null ? Body.bones : null;

        SkinnedMeshRenderer[] allHair =
        {
            LongBrownHair, WorkHair, WorkHairTwo, CasualHair,
            PyjamaHair, DatingHair, PapilioHair, OutHair, UpHair, HomelessHair, TwinTailsHair, UpDo,
            SunHair, HeartHair, CloudHair, AngelHair, BlondeHair,
            GingerHair, GingerTwinTails, BlondeTwinTails, DagnyHair, AsymmetricalHair,
            BitchyBob, LongPlaittedHair, SweetBob, DemonHair, SerpientHair,
            SilicantHair, HaPlaceholder7, HaPlaceholder8, HaPlaceholder9, ShortMessyHair
        };

        foreach (var smr in allHair)
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
            smr.enabled = false;
        }
    }

    private void SetupHairPreview()
    {
        Transform rootBone = BodyPreview != null ? BodyPreview.rootBone : null;
        Transform[] bones = BodyPreview != null ? BodyPreview.bones : null;

        SkinnedMeshRenderer[] allHairPreview =
        {
            LongBrownHairPreview, WorkHairPreview, WorkHairTwoPreview, CasualHairPreview,
            PyjamaHairPreview, DatingHairPreview, PapilioHairPreview, OutHairPreview,
            UpHairPreview, HomelessHairPreview, TwinTailsHairPreview, UpDoPreview,
            SunHairPreview, HeartHairPreview, CloudHairPreview, AngelHairPreview, BlondeHairPreview,
            GingerHairPreview, GingerTwinTailsPreview, BlondeTwinTailsPreview, DagnyHairPreview, AsymmetricalHairPreview,
            BitchyBobPreview, LongPlaittedHairPreview, SweetBobPreview, DemonHairPreview, SerpientHairPreview,
            SilicantHairPreview, HaPlaceholder7Preview, HaPlaceholder8Preview, HaPlaceholder9Preview, ShortMessyHairPreview
        };

        foreach (var smr in allHairPreview)
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
            smr.enabled = false;
        }
    }
    private void SetupShoes()
    {
        Transform rootBone = Body != null ? Body.rootBone : null;
        Transform[] bones = Body != null ? Body.bones : null;

        SkinnedMeshRenderer[] allShoes =
        {
            WorkFlatsShoes, SilentShoesShoes, SandalsShoes, BootsShoes, WhiteFlatsShoes,
            ShittyTrainersShoes, FMBShoes, BlackBowFlatsShoes, WhiteBowFlatsShoes,
            BlackBootsShoes, BlackFMBShoes, PrimAndProperShoes, PinkBowFlatsShoes,
            WhiteFMBShoes, RedFMBShoes, HeelsShoes,
            StraplessHeelsBlackShoes, StraplessHeelsRedShoes, StraplessHeelsPinkShoes, StraplessHeelsSilverShoes, WhiteBalletShoesShoes
        };

        foreach (var smr in allShoes)
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
            smr.enabled = false;
        }
    }

    private void SetupShoesPreview()
    {
        Transform rootBone = BodyPreview != null ? BodyPreview.rootBone : null;
        Transform[] bones = BodyPreview != null ? BodyPreview.bones : null;

        SkinnedMeshRenderer[] allShoesPreview =
        {
            WorkFlatsShoesPreview, SilentShoesShoesPreview, SandalsShoesPreview, BootsShoesPreview, WhiteFlatsShoesPreview,
            ShittyTrainersShoesPreview, FMBShoesPreview, BlackBowFlatsShoesPreview, WhiteBowFlatsShoesPreview,
            BlackBootsShoesPreview, BlackFMBShoesPreview, PrimAndProperShoesPreview, PinkBowFlatsShoesPreview,
            WhiteFMBShoesPreview, RedFMBShoesPreview, HeelsShoesPreview,
            StraplessHeelsBlackShoesPreview, StraplessHeelsRedShoesPreview, StraplessHeelsPinkShoesPreview, StraplessHeelsSilverShoesPreview, WhiteBalletShoesShoesPreview
        };

        foreach (var smr in allShoesPreview)
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
            smr.enabled = false;
        }
    }

    private void SetupNecklaces()
    {
        Transform rootBone = Body != null ? Body.rootBone : null;
        Transform[] bones = Body != null ? Body.bones : null;

        SkinnedMeshRenderer[] allNecklaces =
        {
            ButterflyNecklace, PearlsNecklace, CrossNecklace,
            HeartNecklace, AngelNecklace, CasualChokerNecklace, StarNecklace,
            AnkhNecklace, CelticKnotNecklace, CherriesNecklace, LoveNecklace
        };

        foreach (var smr in allNecklaces)
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
            smr.enabled = false;
        }
    }

    private void SetupNecklacesPreview()
    {
        Transform rootBone = BodyPreview != null ? BodyPreview.rootBone : null;
        Transform[] bones = BodyPreview != null ? BodyPreview.bones : null;

        SkinnedMeshRenderer[] allNecklacesPreview =
        {
            ButterflyNecklacePreview, PearlsNecklacePreview, CrossNecklacePreview,
            HeartNecklacePreview, AngelNecklacePreview, CasualChokerNecklacePreview, StarNecklacePreview,
            AnkhNecklacePreview, CelticKnotNecklacePreview, CherriesNecklacePreview, LoveNecklacePreview
        };

        foreach (var smr in allNecklacesPreview)
        {
            if (smr == null) { continue; }
            if (rootBone != null) { smr.rootBone = rootBone; }
            if (bones != null) { smr.bones = bones; }
            smr.updateWhenOffscreen = true;
            smr.enabled = false;
        }
    }
    
    private void HideAllGlasses()
    {
        if (ProfessionalGlasses != null) { ProfessionalGlasses.enabled = false; }
        if (ProfessionalGlassesOnHead != null) { ProfessionalGlassesOnHead.enabled = false; }
        if (GlaPlaceholder2Glasses != null) { GlaPlaceholder2Glasses.enabled = false; }
        if (GlaPlaceholder3Glasses != null) { GlaPlaceholder3Glasses.enabled = false; }
        if (GlaPlaceholder4Glasses != null) { GlaPlaceholder4Glasses.enabled = false; }
    }

    private void HideAllGlassesPreview()
    {
        if (ProfessionalGlassesPreview != null) { ProfessionalGlassesPreview.enabled = false; }
        if (ProfessionalGlassesOnHeadPreview != null) { ProfessionalGlassesOnHeadPreview.enabled = false; }
        if (GlaPlaceholder2GlassesPreview != null) { GlaPlaceholder2GlassesPreview.enabled = false; }
        if (GlaPlaceholder3GlassesPreview != null) { GlaPlaceholder3GlassesPreview.enabled = false; }
        if (GlaPlaceholder4GlassesPreview != null) { GlaPlaceholder4GlassesPreview.enabled = false; }
    }
    
    private void HideAllHair()
    {
        if (LongBrownHair != null) { LongBrownHair.enabled = false; }
        if (WorkHair != null) { WorkHair.enabled = false; }
        if (WorkHairTwo != null) { WorkHairTwo.enabled = false; }
        if (CasualHair != null) { CasualHair.enabled = false; }
        if (PyjamaHair != null) { PyjamaHair.enabled = false; }
        if (DatingHair != null) { DatingHair.enabled = false; }
        if (PapilioHair != null) { PapilioHair.enabled = false; }
        if (OutHair != null) { OutHair.enabled = false; }
        if (HomelessHair != null) { HomelessHair.enabled = false; }
        if (TwinTailsHair != null) { TwinTailsHair.enabled = false; }
        if (UpHair != null) { UpHair.enabled = false; }
        if (UpDo != null) { UpDo.enabled = false; }
        if (SunHair != null) { SunHair.enabled = false; }
        if (HeartHair != null) { HeartHair.enabled = false; }
        if (CloudHair != null) { CloudHair.enabled = false; }
        if (AngelHair != null) { AngelHair.enabled = false; }
        if (BlondeHair != null) { BlondeHair.enabled = false; }
        if (GingerHair != null) { GingerHair.enabled = false; }
        if (GingerTwinTails != null) { GingerTwinTails.enabled = false; }
        if (BlondeTwinTails != null) { BlondeTwinTails.enabled = false; }
        if (DagnyHair != null) { DagnyHair.enabled = false; }
        if (AsymmetricalHair != null) { AsymmetricalHair.enabled = false; }
        if (BitchyBob != null) { BitchyBob.enabled = false; }
        if (LongPlaittedHair != null) { LongPlaittedHair.enabled = false; }
        if (SweetBob != null) { SweetBob.enabled = false; }
        if (DemonHair != null) { DemonHair.enabled = false; }
        if (SerpientHair != null) { SerpientHair.enabled = false; }
        if (SilicantHair != null) { SilicantHair.enabled = false; }
        if (HaPlaceholder7 != null) { HaPlaceholder7.enabled = false; }
        if (HaPlaceholder8 != null) { HaPlaceholder8.enabled = false; }
        if (HaPlaceholder9 != null) { HaPlaceholder9.enabled = false; }
        if (ShortMessyHair != null) { ShortMessyHair.enabled = false; }
    }

    private void HideAllHairPreview()
    {
        if (LongBrownHairPreview != null) { LongBrownHairPreview.enabled = false; }
        if (WorkHairPreview != null) { WorkHairPreview.enabled = false; }
        if (WorkHairTwoPreview != null) { WorkHairTwoPreview.enabled = false; }
        if (CasualHairPreview != null) { CasualHairPreview.enabled = false; }
        if (PyjamaHairPreview != null) { PyjamaHairPreview.enabled = false; }
        if (DatingHairPreview != null) { DatingHairPreview.enabled = false; }
        if (PapilioHairPreview != null) { PapilioHairPreview.enabled = false; }
        if (OutHairPreview != null) { OutHairPreview.enabled = false; }
        if (HomelessHairPreview != null) { HomelessHairPreview.enabled = false; }
        if (TwinTailsHairPreview != null) { TwinTailsHairPreview.enabled = false; }
        if (UpHairPreview != null) { UpHairPreview.enabled = false; }
        if (UpDoPreview != null) { UpDoPreview.enabled = false; }
        if (SunHairPreview != null) { SunHairPreview.enabled = false; }
        if (HeartHairPreview != null) { HeartHairPreview.enabled = false; }
        if (CloudHairPreview != null) { CloudHairPreview.enabled = false; }
        if (AngelHairPreview != null) { AngelHairPreview.enabled = false; }
        if (BlondeHairPreview != null) { BlondeHairPreview.enabled = false; }
        if (GingerHairPreview != null) { GingerHairPreview.enabled = false; }
        if (GingerTwinTailsPreview != null) { GingerTwinTailsPreview.enabled = false; }
        if (BlondeTwinTailsPreview != null) { BlondeTwinTailsPreview.enabled = false; }
        if (DagnyHairPreview != null) { DagnyHairPreview.enabled = false; }
        if (AsymmetricalHairPreview != null) { AsymmetricalHairPreview.enabled = false; }
        if (BitchyBobPreview != null) { BitchyBobPreview.enabled = false; }
        if (LongPlaittedHairPreview != null) { LongPlaittedHairPreview.enabled = false; }
        if (SweetBobPreview != null) { SweetBobPreview.enabled = false; }
        if (DemonHairPreview != null) { DemonHairPreview.enabled = false; }
        if (SerpientHairPreview != null) { SerpientHairPreview.enabled = false; }
        if (SilicantHairPreview != null) { SilicantHairPreview.enabled = false; }
        if (HaPlaceholder7Preview != null) { HaPlaceholder7Preview.enabled = false; }
        if (HaPlaceholder8Preview != null) { HaPlaceholder8Preview.enabled = false; }
        if (HaPlaceholder9Preview != null) { HaPlaceholder9Preview.enabled = false; }
        if (ShortMessyHairPreview != null) { ShortMessyHairPreview.enabled = false; }
    }

    private void HideAllShoes()
    {
        if (WorkFlatsShoes != null) { WorkFlatsShoes.enabled = false; }

        if (SilentShoesShoes != null) { SilentShoesShoes.enabled = false; }

        if (SandalsShoes != null) { SandalsShoes.enabled = false; }

        if (BootsShoes != null) { BootsShoes.enabled = false; }

        if (WhiteFlatsShoes != null) { WhiteFlatsShoes.enabled = false; }

        if (ShittyTrainersShoes != null) { ShittyTrainersShoes.enabled = false; }

        if (FMBShoes != null) { FMBShoes.enabled = false; }

        if (BlackBowFlatsShoes != null) { BlackBowFlatsShoes.enabled = false; }

        if (WhiteBowFlatsShoes != null) { WhiteBowFlatsShoes.enabled = false; }

        if (BlackBootsShoes != null) { BlackBootsShoes.enabled = false; }

        if (BlackFMBShoes != null) { BlackFMBShoes.enabled = false; }

        if (PrimAndProperShoes != null) { PrimAndProperShoes.enabled = false; }

        if (PinkBowFlatsShoes != null) { PinkBowFlatsShoes.enabled = false; }

        if (WhiteFMBShoes != null) { WhiteFMBShoes.enabled = false; }

        if (RedFMBShoes != null) { RedFMBShoes.enabled = false; }

        if (HeelsShoes != null) { HeelsShoes.enabled = false; }

        if (StraplessHeelsBlackShoes != null) { StraplessHeelsBlackShoes.enabled = false; }

        if (StraplessHeelsRedShoes != null) { StraplessHeelsRedShoes.enabled = false; }

        if (StraplessHeelsPinkShoes != null) { StraplessHeelsPinkShoes.enabled = false; }

        if (StraplessHeelsSilverShoes != null) { StraplessHeelsSilverShoes.enabled = false; }

        if (WhiteBalletShoesShoes != null) { WhiteBalletShoesShoes.enabled = false; }
    }

    private void HideAllShoesPreview()
    {
        if (WorkFlatsShoesPreview != null) { WorkFlatsShoesPreview.enabled = false; }

        if (SilentShoesShoesPreview != null) { SilentShoesShoesPreview.enabled = false; }

        if (SandalsShoesPreview != null) { SandalsShoesPreview.enabled = false; }

        if (BootsShoesPreview != null) { BootsShoesPreview.enabled = false; }

        if (WhiteFlatsShoesPreview != null) { WhiteFlatsShoesPreview.enabled = false; }

        if (ShittyTrainersShoesPreview != null) { ShittyTrainersShoesPreview.enabled = false; }

        if (FMBShoesPreview != null) { FMBShoesPreview.enabled = false; }

        if (BlackBowFlatsShoesPreview != null) { BlackBowFlatsShoesPreview.enabled = false; }

        if (WhiteBowFlatsShoesPreview != null) { WhiteBowFlatsShoesPreview.enabled = false; }

        if (BlackBootsShoesPreview != null) { BlackBootsShoesPreview.enabled = false; }

        if (BlackFMBShoesPreview != null) { BlackFMBShoesPreview.enabled = false; }

        if (PrimAndProperShoesPreview != null) { PrimAndProperShoesPreview.enabled = false; }

        if (PinkBowFlatsShoesPreview != null) { PinkBowFlatsShoesPreview.enabled = false; }

        if (WhiteFMBShoesPreview != null) { WhiteFMBShoesPreview.enabled = false; }

        if (RedFMBShoesPreview != null) { RedFMBShoesPreview.enabled = false; }

        if (HeelsShoesPreview != null) { HeelsShoesPreview.enabled = false; }

        if (StraplessHeelsBlackShoesPreview != null) { StraplessHeelsBlackShoesPreview.enabled = false; }

        if (StraplessHeelsRedShoesPreview != null) { StraplessHeelsRedShoesPreview.enabled = false; }

        if (StraplessHeelsPinkShoesPreview != null) { StraplessHeelsPinkShoesPreview.enabled = false; }

        if (StraplessHeelsSilverShoesPreview != null) { StraplessHeelsSilverShoesPreview.enabled = false; }

        if (WhiteBalletShoesShoesPreview != null) { WhiteBalletShoesShoesPreview.enabled = false; }
    }
    
    private void HideAllNecklaces()
    {
        if (ButterflyNecklace != null) { ButterflyNecklace.enabled = false; }
        if (PearlsNecklace != null) { PearlsNecklace.enabled = false; }
        if (CrossNecklace != null) { CrossNecklace.enabled = false; }
        if (HeartNecklace != null) { HeartNecklace.enabled = false; }
        if (AngelNecklace != null) { AngelNecklace.enabled = false; }
        if (CasualChokerNecklace != null) { CasualChokerNecklace.enabled = false; }
        if (StarNecklace != null) { StarNecklace.enabled = false; }
        if (AnkhNecklace != null) { AnkhNecklace.enabled = false; }
        if (CelticKnotNecklace != null) { CelticKnotNecklace.enabled = false; }
        if (CherriesNecklace != null) { CherriesNecklace.enabled = false; }
        if (LoveNecklace != null) { LoveNecklace.enabled = false; }
    }

    private void HideAllNecklacesPreview()
    {
        if (ButterflyNecklacePreview != null) { ButterflyNecklacePreview.enabled = false; }
        if (PearlsNecklacePreview != null) { PearlsNecklacePreview.enabled = false; }
        if (CrossNecklacePreview != null) { CrossNecklacePreview.enabled = false; }
        if (HeartNecklacePreview != null) { HeartNecklacePreview.enabled = false; }
        if (AngelNecklacePreview != null) { AngelNecklacePreview.enabled = false; }
        if (CasualChokerNecklacePreview != null) { CasualChokerNecklacePreview.enabled = false; }
        if (StarNecklacePreview != null) { StarNecklacePreview.enabled = false; }
        if (AnkhNecklacePreview != null) { AnkhNecklacePreview.enabled = false; }
        if (CelticKnotNecklacePreview != null) { CelticKnotNecklacePreview.enabled = false; }
        if (CherriesNecklacePreview != null) { CherriesNecklacePreview.enabled = false; }
        if (LoveNecklacePreview != null) { LoveNecklacePreview.enabled = false; }
    }

    private void HideAllBodies()
    {
        if (NormalBody != null) { NormalBody.enabled = false; }
        if (SunBody != null) { SunBody.enabled = false; }
        if (PapilioBody != null) { PapilioBody.enabled = false; }
        if (CloudBody != null) { CloudBody.enabled = false; }
        if (LightningBody != null) { LightningBody.enabled = false; }
        if (IndianBody != null) { IndianBody.enabled = false; }
        if (IndianHeelsBody != null) { IndianHeelsBody.enabled = false; }
        if (AsianBody != null) { AsianBody.enabled = false; }
        if (AsianHeelsBody != null) { AsianHeelsBody.enabled = false; }
        if (HispanicBody != null) { HispanicBody.enabled = false; }
        if (HispanicHeelsBody != null) { HispanicHeelsBody.enabled = false; }
        if (BlackBody != null) { BlackBody.enabled = false; }
        if (BlackHeelsBody != null) { BlackHeelsBody.enabled = false; }
        if (PaleBody != null) { PaleBody.enabled = false; }
        if (PaleHeelsBody != null) { PaleHeelsBody.enabled = false; }
        if (PapilioBodyForHeelsBody != null) { PapilioBodyForHeelsBody.enabled = false; }
        if (DemonBodyBody != null) { DemonBodyBody.enabled = false; }
        if (DemonBodyForHeelsBody != null) { DemonBodyForHeelsBody.enabled = false; }
        if (SerpientBodyBody != null) { SerpientBodyBody.enabled = false; }
        if (SerpientBodyHeelsBody != null) { SerpientBodyHeelsBody.enabled = false; }
        if (SilicantBodyBody != null) { SilicantBodyBody.enabled = false; }
        if (SilicantBodyForHeelsBody != null) { SilicantBodyForHeelsBody.enabled = false; }
        if (BodPlaceholder8Body != null) { BodPlaceholder8Body.enabled = false; }
        if (BodPlaceholder9Body != null) { BodPlaceholder9Body.enabled = false; }
        if (PapilioBodyForHeels0Body != null) { PapilioBodyForHeels0Body.enabled = false; }
        if (BodyForHighHeelsBody != null) { BodyForHighHeelsBody.enabled = false; }
    }

    private void HideAllBodiesPreview()
    {
        if (NormalBodyPreview != null) { NormalBodyPreview.enabled = false; }
        if (SunBodyPreview != null) { SunBodyPreview.enabled = false; }
        if (PapilioBodyPreview != null) { PapilioBodyPreview.enabled = false; }
        if (CloudBodyPreview != null) { CloudBodyPreview.enabled = false; }
        if (LightningBodyPreview != null) { LightningBodyPreview.enabled = false; }
        if (IndianBodyPreview != null) { IndianBodyPreview.enabled = false; }
        if (IndianHeelsBodyPreview != null) { IndianHeelsBodyPreview.enabled = false; }
        if (AsianBodyPreview != null) { AsianBodyPreview.enabled = false; }
        if (AsianHeelsBodyPreview != null) { AsianHeelsBodyPreview.enabled = false; }
        if (HispanicBodyPreview != null) { HispanicBodyPreview.enabled = false; }
        if (HispanicHeelsBodyPreview != null) { HispanicHeelsBodyPreview.enabled = false; }
        if (BlackBodyPreview != null) { BlackBodyPreview.enabled = false; }
        if (BlackHeelsBodyPreview != null) { BlackHeelsBodyPreview.enabled = false; }
        if (PaleBodyPreview != null) { PaleBodyPreview.enabled = false; }
        if (PaleHeelsBodyPreview != null) { PaleHeelsBodyPreview.enabled = false; }
        if (PapilioBodyForHeelsBodyPreview != null) { PapilioBodyForHeelsBodyPreview.enabled = false; }
        if (DemonBodyBodyPreview != null) { DemonBodyBodyPreview.enabled = false; }
        if (DemonBodyForHeelsBodyPreview != null) { DemonBodyForHeelsBodyPreview.enabled = false; }
        if (SerpientBodyBodyPreview != null) { SerpientBodyBodyPreview.enabled = false; }
        if (SerpientBodyHeelsBodyPreview != null) { SerpientBodyHeelsBodyPreview.enabled = false; }
        if (SilicantBodyBodyPreview != null) { SilicantBodyBodyPreview.enabled = false; }
        if (SilicantBodyForHeelsBodyPreview != null) { SilicantBodyForHeelsBodyPreview.enabled = false; }
        if (BodPlaceholder8BodyPreview != null) { BodPlaceholder8BodyPreview.enabled = false; }
        if (BodPlaceholder9BodyPreview != null) { BodPlaceholder9BodyPreview.enabled = false; }
        if (PapilioBodyForHeels0BodyPreview != null) { PapilioBodyForHeels0BodyPreview.enabled = false; }
        if (BodyForHighHeelsBodyPreview != null) { BodyForHighHeelsBodyPreview.enabled = false; }
    }

    private void HideAllEyes()
    {
        if (DefaultEyes != null) { DefaultEyes.enabled = false; }
        if (SunEyes != null) { SunEyes.enabled = false; }
        if (LightningEyes != null) { LightningEyes.enabled = false; }
        if (ButterflyEyes != null) { ButterflyEyes.enabled = false; }
        if (CloudEyes != null) { CloudEyes.enabled = false; }
        if (InvisibleEyes != null) { InvisibleEyes.enabled = false; }
        if (DemonEyesEyes != null) { DemonEyesEyes.enabled = false; }
        if (SerpientEyesEyes != null) { SerpientEyesEyes.enabled = false; }
        if (SilicantEyesEyes != null) { SilicantEyesEyes.enabled = false; }
        if (EyPlaceholder4Eyes != null) { EyPlaceholder4Eyes.enabled = false; }
    }

    private void HideAllEyesPreview()
    {
        if (DefaultEyesPreview != null) { DefaultEyesPreview.enabled = false; }
        if (SunEyesPreview != null) { SunEyesPreview.enabled = false; }
        if (LightningEyesPreview != null) { LightningEyesPreview.enabled = false; }
        if (ButterflyEyesPreview != null) { ButterflyEyesPreview.enabled = false; }
        if (CloudEyesPreview != null) { CloudEyesPreview.enabled = false; }
        if (InvisibleEyesPreview != null) { InvisibleEyesPreview.enabled = false; }
        if (DemonEyesEyesPreview != null) { DemonEyesEyesPreview.enabled = false; }
        if (SerpientEyesEyesPreview != null) { SerpientEyesEyesPreview.enabled = false; }
        if (SilicantEyesEyesPreview != null) { SilicantEyesEyesPreview.enabled = false; }
        if (EyPlaceholder4EyesPreview != null) { EyPlaceholder4EyesPreview.enabled = false; }
    }

    public void SetHair(HairName hair)
    {
        HideAllHair();
        switch (hair)
        {
            case HairName.LongBrownHair: if (LongBrownHair != null) { LongBrownHair.enabled = true; } break;
            case HairName.WorkHair: if (WorkHair != null) { WorkHair.enabled = true; } break;
            case HairName.WorkHairTwo: if (WorkHairTwo != null) { WorkHairTwo.enabled = true; } break;
            case HairName.CasualHair: if (CasualHair != null) { CasualHair.enabled = true; } break;
            case HairName.PyjamaHair: if (PyjamaHair != null) { PyjamaHair.enabled = true; } break;
            case HairName.DatingHair: if (DatingHair != null) { DatingHair.enabled = true; } break;
            case HairName.PapilioHair: if (PapilioHair != null) { PapilioHair.enabled = true; } break;
            case HairName.OutHair: if (OutHair != null) { OutHair.enabled = true; } break;
            case HairName.HomelessHair: if (HomelessHair != null) { HomelessHair.enabled = true; } break;
            case HairName.TwinTailsHair: if (TwinTailsHair != null) { TwinTailsHair.enabled = true; } break;
            case HairName.UpHair: if (UpHair != null) { UpHair.enabled = true; } break;
            case HairName.UpDo: if (UpDo != null) { UpDo.enabled = true; } break;
            case HairName.SunHair: if (SunHair != null) { SunHair.enabled = true; } break;
            case HairName.HeartHair: if (HeartHair != null) { HeartHair.enabled = true; } break;
            case HairName.CloudHair: if (CloudHair != null) { CloudHair.enabled = true; } break;
            case HairName.AngelHair: if (AngelHair != null) { AngelHair.enabled = true; } break;
            case HairName.BlondeHair: if (BlondeHair != null) { BlondeHair.enabled = true; } break;
            case HairName.GingerHair: if (GingerHair != null) { GingerHair.enabled = true; } break;
            case HairName.GingerTwinTails: if (GingerTwinTails != null) { GingerTwinTails.enabled = true; } break;
            case HairName.BlondeTwinTails: if (BlondeTwinTails != null) { BlondeTwinTails.enabled = true; } break;
            case HairName.DagnyHair: if (DagnyHair != null) { DagnyHair.enabled = true; } break;
            case HairName.AsymmetricalHair: if (AsymmetricalHair != null) { AsymmetricalHair.enabled = true; } break;
            case HairName.BitchyBob: if (BitchyBob != null) { BitchyBob.enabled = true; } break;
            case HairName.LongPlaittedHair: if (LongPlaittedHair != null) { LongPlaittedHair.enabled = true; } break;
            case HairName.SweetBob: if (SweetBob != null) { SweetBob.enabled = true; } break;
            case HairName.DemonHair: if (DemonHair != null) { DemonHair.enabled = true; } break;
            case HairName.SerpientHair: if (SerpientHair != null) { SerpientHair.enabled = true; } break;
            case HairName.SilicantHair: if (SilicantHair != null) { SilicantHair.enabled = true; } break;
            case HairName.HaPlaceholder7: if (HaPlaceholder7 != null) { HaPlaceholder7.enabled = true; } break;
            case HairName.HaPlaceholder8: if (HaPlaceholder8 != null) { HaPlaceholder8.enabled = true; } break;
            case HairName.HaPlaceholder9: if (HaPlaceholder9 != null) { HaPlaceholder9.enabled = true; } break;
            case HairName.ShortMessyHair: if (ShortMessyHair != null) { ShortMessyHair.enabled = true; } break;
        }
    }

    public void SetHairPreview(HairName hair)
    {
        HideAllHairPreview();
        switch (hair)
        {
            case HairName.LongBrownHair: if (LongBrownHairPreview != null) { LongBrownHairPreview.enabled = true; } break;
            case HairName.WorkHair: if (WorkHairPreview != null) { WorkHairPreview.enabled = true; } break;
            case HairName.WorkHairTwo: if (WorkHairTwoPreview != null) { WorkHairTwoPreview.enabled = true; } break;
            case HairName.CasualHair: if (CasualHairPreview != null) { CasualHairPreview.enabled = true; } break;
            case HairName.PyjamaHair: if (PyjamaHairPreview != null) { PyjamaHairPreview.enabled = true; } break;
            case HairName.DatingHair: if (DatingHairPreview != null) { DatingHairPreview.enabled = true; } break;
            case HairName.PapilioHair: if (PapilioHairPreview != null) { PapilioHairPreview.enabled = true; } break;
            case HairName.OutHair: if (OutHairPreview != null) { OutHairPreview.enabled = true; } break;
            case HairName.HomelessHair: if (HomelessHairPreview != null) { HomelessHairPreview.enabled = true; } break;
            case HairName.TwinTailsHair: if (TwinTailsHairPreview != null) { TwinTailsHairPreview.enabled = true; } break;
            case HairName.UpHair: if (UpHairPreview != null) { UpHairPreview.enabled = true; } break;
            case HairName.UpDo: if (UpDoPreview != null) { UpDoPreview.enabled = true; } break;
            case HairName.SunHair: if (SunHairPreview != null) { SunHairPreview.enabled = true; } break;
            case HairName.HeartHair: if (HeartHairPreview != null) { HeartHairPreview.enabled = true; } break;
            case HairName.CloudHair: if (CloudHairPreview != null) { CloudHairPreview.enabled = true; } break;
            case HairName.AngelHair: if (AngelHairPreview != null) { AngelHairPreview.enabled = true; } break;
            case HairName.BlondeHair: if (BlondeHairPreview != null) { BlondeHairPreview.enabled = true; } break;
            case HairName.GingerHair: if (GingerHairPreview != null) { GingerHairPreview.enabled = true; } break;
            case HairName.GingerTwinTails: if (GingerTwinTailsPreview != null) { GingerTwinTailsPreview.enabled = true; } break;
            case HairName.BlondeTwinTails: if (BlondeTwinTailsPreview != null) { BlondeTwinTailsPreview.enabled = true; } break;
            case HairName.DagnyHair: if (DagnyHairPreview != null) { DagnyHairPreview.enabled = true; } break;
            case HairName.AsymmetricalHair: if (AsymmetricalHairPreview != null) { AsymmetricalHairPreview.enabled = true; } break;
            case HairName.BitchyBob: if (BitchyBobPreview != null) { BitchyBobPreview.enabled = true; } break;
            case HairName.LongPlaittedHair: if (LongPlaittedHairPreview != null) { LongPlaittedHairPreview.enabled = true; } break;
            case HairName.SweetBob: if (SweetBobPreview != null) { SweetBobPreview.enabled = true; } break;
            case HairName.DemonHair: if (DemonHairPreview != null) { DemonHairPreview.enabled = true; } break;
            case HairName.SerpientHair: if (SerpientHairPreview != null) { SerpientHairPreview.enabled = true; } break;
            case HairName.SilicantHair: if (SilicantHairPreview != null) { SilicantHairPreview.enabled = true; } break;
            case HairName.HaPlaceholder7: if (HaPlaceholder7Preview != null) { HaPlaceholder7Preview.enabled = true; } break;
            case HairName.HaPlaceholder8: if (HaPlaceholder8Preview != null) { HaPlaceholder8Preview.enabled = true; } break;
            case HairName.HaPlaceholder9: if (HaPlaceholder9Preview != null) { HaPlaceholder9Preview.enabled = true; } break;
            case HairName.ShortMessyHair: if (ShortMessyHairPreview != null) { ShortMessyHairPreview.enabled = true; } break;
        }
    }

    public void SetShoes(ShoesName shoes)
    {
        HideAllShoes();
        
        switch (shoes)
        {
            case ShoesName.WorkFlats:
                if (WorkFlatsShoes != null) { WorkFlatsShoes.enabled = true; }

                break;
            case ShoesName.SilentShoes:
                if (SilentShoesShoes != null) { SilentShoesShoes.enabled = true; }

                break;
            case ShoesName.Sandals:
                if (SandalsShoes != null) { SandalsShoes.enabled = true; }

                break;
            case ShoesName.Boots:
                if (BootsShoes != null) { BootsShoes.enabled = true; }

                break;
            case ShoesName.WhiteFlats:
                if (WhiteFlatsShoes != null) { WhiteFlatsShoes.enabled = true; }

                break;
            case ShoesName.ShittyTrainers:
                if (ShittyTrainersShoes != null) { ShittyTrainersShoes.enabled = true; }

                break;
            case ShoesName.FMB:
                if (FMBShoes != null) { FMBShoes.enabled = true; }

                break;
            case ShoesName.BlackBowFlats:
                if (BlackBowFlatsShoes != null) { BlackBowFlatsShoes.enabled = true; }

                break;
            case ShoesName.WhiteBowFlats:
                if (WhiteBowFlatsShoes != null) { WhiteBowFlatsShoes.enabled = true; }

                break;
            case ShoesName.BlackBoots:
                if (BlackBootsShoes != null) { BlackBootsShoes.enabled = true; }

                break;
            case ShoesName.BlackFMB:
                if (BlackFMBShoes != null) { BlackFMBShoes.enabled = true; }

                break;
            case ShoesName.PrimAndProper:
                if (PrimAndProperShoes != null) { PrimAndProperShoes.enabled = true; }

                break;
            case ShoesName.PinkBowFlats:
                if (PinkBowFlatsShoes != null) { PinkBowFlatsShoes.enabled = true; }

                break;
            case ShoesName.WhiteFMB:
                if (WhiteFMBShoes != null) { WhiteFMBShoes.enabled = true; }

                break;
            case ShoesName.RedFMB:
                if (RedFMBShoes != null) { RedFMBShoes.enabled = true; }

                break;
            case ShoesName.Heels:
                if (HeelsShoes != null) { HeelsShoes.enabled = true; }

                break;
            case ShoesName.StraplessHeelsBlack:
                if (StraplessHeelsBlackShoes != null) { StraplessHeelsBlackShoes.enabled = true; }

                break;
            case ShoesName.StraplessHeelsRed:
                if (StraplessHeelsRedShoes != null) { StraplessHeelsRedShoes.enabled = true; }

                break;
            case ShoesName.StraplessHeelsPink:
                if (StraplessHeelsPinkShoes != null) { StraplessHeelsPinkShoes.enabled = true; }

                break;
            case ShoesName.StraplessHeelsSilver:
                if (StraplessHeelsSilverShoes != null) { StraplessHeelsSilverShoes.enabled = true; }

                break;
            case ShoesName.WhiteBalletShoes:
                if (WhiteBalletShoesShoes != null) { WhiteBalletShoesShoes.enabled = true; }

                break;
            case ShoesName.None:

                break;
        }
    }

    public void SetShoesPreview(ShoesName shoes)
    {
        HideAllShoesPreview();
        switch (shoes)
        {
            case ShoesName.WorkFlats: if (WorkFlatsShoesPreview != null) { WorkFlatsShoesPreview.enabled = true; }

            break; case ShoesName.SilentShoes: if (SilentShoesShoesPreview != null) { SilentShoesShoesPreview.enabled = true; }

            break; case ShoesName.Sandals: if (SandalsShoesPreview != null) { SandalsShoesPreview.enabled = true; }

            break; case ShoesName.Boots: if (BootsShoesPreview != null) { BootsShoesPreview.enabled = true; }

            break; case ShoesName.WhiteFlats: if (WhiteFlatsShoesPreview != null) { WhiteFlatsShoesPreview.enabled = true; }

            break; case ShoesName.ShittyTrainers: if (ShittyTrainersShoesPreview != null) { ShittyTrainersShoesPreview.enabled = true; }

            break; case ShoesName.FMB: if (FMBShoesPreview != null) { FMBShoesPreview.enabled = true; }

            break; case ShoesName.BlackBowFlats: if (BlackBowFlatsShoesPreview != null) { BlackBowFlatsShoesPreview.enabled = true; }

            break; case ShoesName.WhiteBowFlats: if (WhiteBowFlatsShoesPreview != null) { WhiteBowFlatsShoesPreview.enabled = true; }

            break; case ShoesName.BlackBoots: if (BlackBootsShoesPreview != null) { BlackBootsShoesPreview.enabled = true; }

            break; case ShoesName.BlackFMB: if (BlackFMBShoesPreview != null) { BlackFMBShoesPreview.enabled = true; }

            break; case ShoesName.PrimAndProper: if (PrimAndProperShoesPreview != null) { PrimAndProperShoesPreview.enabled = true; }

            break; case ShoesName.PinkBowFlats: if (PinkBowFlatsShoesPreview != null) { PinkBowFlatsShoesPreview.enabled = true; }

            break; case ShoesName.WhiteFMB: if (WhiteFMBShoesPreview != null) { WhiteFMBShoesPreview.enabled = true; }

            break; case ShoesName.RedFMB: if (RedFMBShoesPreview != null) { RedFMBShoesPreview.enabled = true; }

            break; case ShoesName.Heels: if (HeelsShoesPreview != null) { HeelsShoesPreview.enabled = true; }

            break; case ShoesName.StraplessHeelsBlack: if (StraplessHeelsBlackShoesPreview != null) { StraplessHeelsBlackShoesPreview.enabled = true; }

            break; case ShoesName.StraplessHeelsRed: if (StraplessHeelsRedShoesPreview != null) { StraplessHeelsRedShoesPreview.enabled = true; }

            break; case ShoesName.StraplessHeelsPink: if (StraplessHeelsPinkShoesPreview != null) { StraplessHeelsPinkShoesPreview.enabled = true; }

            break; case ShoesName.StraplessHeelsSilver: if (StraplessHeelsSilverShoesPreview != null) { StraplessHeelsSilverShoesPreview.enabled = true; }

            break; case ShoesName.WhiteBalletShoes: if (WhiteBalletShoesShoesPreview != null) { WhiteBalletShoesShoesPreview.enabled = true; }

            break;
        }
    }
    
    public void SetNecklace(NecklaceName necklace)
    {
        HideAllNecklaces();
        switch (necklace)
        {
            case NecklaceName.Butterfly: if (ButterflyNecklace != null) { ButterflyNecklace.enabled = true; } break;
            case NecklaceName.Pearls: if (PearlsNecklace != null) { PearlsNecklace.enabled = true; } break;
            case NecklaceName.Cross: if (CrossNecklace != null) { CrossNecklace.enabled = true; } break;
            case NecklaceName.Heart: if (HeartNecklace != null) { HeartNecklace.enabled = true; } break;
            case NecklaceName.AngelNecklace: if (AngelNecklace != null) { AngelNecklace.enabled = true; } break;
            case NecklaceName.CasualChoker: if (CasualChokerNecklace != null) { CasualChokerNecklace.enabled = true; } break;
            case NecklaceName.Star: if (StarNecklace != null) { StarNecklace.enabled = true; } break;
            case NecklaceName.Ankh: if (AnkhNecklace != null) { AnkhNecklace.enabled = true; } break;
            case NecklaceName.CelticKnot: if (CelticKnotNecklace != null) { CelticKnotNecklace.enabled = true; } break;
            case NecklaceName.Cherries: if (CherriesNecklace != null) { CherriesNecklace.enabled = true; } break;
            case NecklaceName.Love: if (LoveNecklace != null) { LoveNecklace.enabled = true; } break;
            case NecklaceName.None: break;
        }
    }
    
    public void SetNecklacePreview(NecklaceName necklace)
    {
        HideAllNecklacesPreview();
        switch (necklace)
        {
            case NecklaceName.Butterfly: if (ButterflyNecklacePreview != null) { ButterflyNecklacePreview.enabled = true; } break;
            case NecklaceName.Pearls: if (PearlsNecklacePreview != null) { PearlsNecklacePreview.enabled = true; } break;
            case NecklaceName.Cross: if (CrossNecklacePreview != null) { CrossNecklacePreview.enabled = true; } break;
            case NecklaceName.Heart: if (HeartNecklacePreview != null) { HeartNecklacePreview.enabled = true; } break;
            case NecklaceName.AngelNecklace: if (AngelNecklacePreview != null) { AngelNecklacePreview.enabled = true; } break;
            case NecklaceName.CasualChoker: if (CasualChokerNecklacePreview != null) { CasualChokerNecklacePreview.enabled = true; } break;
            case NecklaceName.Star: if (StarNecklacePreview != null) { StarNecklacePreview.enabled = true; } break;
            case NecklaceName.Ankh: if (AnkhNecklacePreview != null) { AnkhNecklacePreview.enabled = true; } break;
            case NecklaceName.CelticKnot: if (CelticKnotNecklacePreview != null) { CelticKnotNecklacePreview.enabled = true; } break;
            case NecklaceName.Cherries: if (CherriesNecklacePreview != null) { CherriesNecklacePreview.enabled = true; } break;
            case NecklaceName.Love: if (LoveNecklacePreview != null) { LoveNecklacePreview.enabled = true; } break;
            case NecklaceName.None: break;
        }
    }
    
    public void SetGlasses(GlassesName glasses)
    {
        HideAllGlasses();
        switch (glasses)
        {
            case GlassesName.Professional: if (ProfessionalGlasses != null) { ProfessionalGlasses.enabled = true; } break;
            case GlassesName.ProfessionalGlassesOnHead: if (ProfessionalGlassesOnHead != null) { ProfessionalGlassesOnHead.enabled = true; } break;
            case GlassesName.GlaPlaceholder2: if (GlaPlaceholder2Glasses != null) { GlaPlaceholder2Glasses.enabled = true; } break;
            case GlassesName.GlaPlaceholder3: if (GlaPlaceholder3Glasses != null) { GlaPlaceholder3Glasses.enabled = true; } break;
            case GlassesName.GlaPlaceholder4: if (GlaPlaceholder4Glasses != null) { GlaPlaceholder4Glasses.enabled = true; } break;
            case GlassesName.None: break;
        }
    }

    public void SetGlassesPreview(GlassesName glasses)
    {
        HideAllGlassesPreview();
        switch (glasses)
        {
            case GlassesName.Professional: if (ProfessionalGlassesPreview != null) { ProfessionalGlassesPreview.enabled = true; } break;
            case GlassesName.ProfessionalGlassesOnHead: if (ProfessionalGlassesOnHeadPreview != null) { ProfessionalGlassesOnHeadPreview.enabled = true; } break;
            case GlassesName.GlaPlaceholder2: if (GlaPlaceholder2GlassesPreview != null) { GlaPlaceholder2GlassesPreview.enabled = true; } break;
            case GlassesName.GlaPlaceholder3: if (GlaPlaceholder3GlassesPreview != null) { GlaPlaceholder3GlassesPreview.enabled = true; } break;
            case GlassesName.GlaPlaceholder4: if (GlaPlaceholder4GlassesPreview != null) { GlaPlaceholder4GlassesPreview.enabled = true; } break;
            case GlassesName.None: break;
        }
    }

    public void SetBody(NoraBodies body)
    {
        HideAllBodies();
        switch (body)
        {
            case NoraBodies.Normal: if (NormalBody != null) { NormalBody.enabled = true; } break;
            case NoraBodies.Sun: if (SunBody != null) { SunBody.enabled = true; } break;
            case NoraBodies.Papilio: if (PapilioBody != null) { PapilioBody.enabled = true; } break;
            case NoraBodies.Cloud: if (CloudBody != null) { CloudBody.enabled = true; } break;
            case NoraBodies.Lightning: if (LightningBody != null) { LightningBody.enabled = true; } break;
            case NoraBodies.Indian: if (IndianBody != null) { IndianBody.enabled = true; } break;
            case NoraBodies.IndianHeels: if (IndianHeelsBody != null) { IndianHeelsBody.enabled = true; } break;
            case NoraBodies.Asian: if (AsianBody != null) { AsianBody.enabled = true; } break;
            case NoraBodies.AsianHeels: if (AsianHeelsBody != null) { AsianHeelsBody.enabled = true; } break;
            case NoraBodies.Hispanic: if (HispanicBody != null) { HispanicBody.enabled = true; } break;
            case NoraBodies.HispanicHeels: if (HispanicHeelsBody != null) { HispanicHeelsBody.enabled = true; } break;
            case NoraBodies.Black: if (BlackBody != null) { BlackBody.enabled = true; } break;
            case NoraBodies.BlackHeels: if (BlackHeelsBody != null) { BlackHeelsBody.enabled = true; } break;
            case NoraBodies.Pale: if (PaleBody != null) { PaleBody.enabled = true; } break;
            case NoraBodies.PaleHeels: if (PaleHeelsBody != null) { PaleHeelsBody.enabled = true; } break;
            case NoraBodies.PapilioBodyForHeels: if (PapilioBodyForHeelsBody != null) { PapilioBodyForHeelsBody.enabled = true; } break;
            case NoraBodies.DemonBody: if (DemonBodyBody != null) { DemonBodyBody.enabled = true; } break;
            case NoraBodies.DemonBodyForHeels: if (DemonBodyForHeelsBody != null) { DemonBodyForHeelsBody.enabled = true; } break;
            case NoraBodies.SerpientBody: if (SerpientBodyBody != null) { SerpientBodyBody.enabled = true; } break;
            case NoraBodies.SerpientBodyHeels: if (SerpientBodyHeelsBody != null) { SerpientBodyHeelsBody.enabled = true; } break;
            case NoraBodies.SilicantBody: if (SilicantBodyBody != null) { SilicantBodyBody.enabled = true; } break;
            case NoraBodies.SilicantBodyForHeels: if (SilicantBodyForHeelsBody != null) { SilicantBodyForHeelsBody.enabled = true; } break;
            case NoraBodies.BodPlaceholder8: if (BodPlaceholder8Body != null) { BodPlaceholder8Body.enabled = true; } break;
            case NoraBodies.BodPlaceholder9: if (BodPlaceholder9Body != null) { BodPlaceholder9Body.enabled = true; } break;
            case NoraBodies.PapilioBodyForHeels0: if (PapilioBodyForHeels0Body != null) { PapilioBodyForHeels0Body.enabled = true; } break;
            case NoraBodies.BodyForHighHeels: if (BodyForHighHeelsBody != null) { BodyForHighHeelsBody.enabled = true; } break;
            default: if (NormalBody != null) { NormalBody.enabled = true; } break;
        }
    }

    public void SetBodyPreview(NoraBodies body)
    {
        HideAllBodiesPreview();
        switch (body)
        {
            case NoraBodies.Normal: if (NormalBodyPreview != null) { NormalBodyPreview.enabled = true; } break;
            case NoraBodies.Sun: if (SunBodyPreview != null) { SunBodyPreview.enabled = true; } break;
            case NoraBodies.Papilio: if (PapilioBodyPreview != null) { PapilioBodyPreview.enabled = true; } break;
            case NoraBodies.Cloud: if (CloudBodyPreview != null) { CloudBodyPreview.enabled = true; } break;
            case NoraBodies.Lightning: if (LightningBodyPreview != null) { LightningBodyPreview.enabled = true; } break;
            case NoraBodies.Indian: if (IndianBodyPreview != null) { IndianBodyPreview.enabled = true; } break;
            case NoraBodies.IndianHeels: if (IndianHeelsBodyPreview != null) { IndianHeelsBodyPreview.enabled = true; } break;
            case NoraBodies.Asian: if (AsianBodyPreview != null) { AsianBodyPreview.enabled = true; } break;
            case NoraBodies.AsianHeels: if (AsianHeelsBodyPreview != null) { AsianHeelsBodyPreview.enabled = true; } break;
            case NoraBodies.Hispanic: if (HispanicBodyPreview != null) { HispanicBodyPreview.enabled = true; } break;
            case NoraBodies.HispanicHeels: if (HispanicHeelsBodyPreview != null) { HispanicHeelsBodyPreview.enabled = true; } break;
            case NoraBodies.Black: if (BlackBodyPreview != null) { BlackBodyPreview.enabled = true; } break;
            case NoraBodies.BlackHeels: if (BlackHeelsBodyPreview != null) { BlackHeelsBodyPreview.enabled = true; } break;
            case NoraBodies.Pale: if (PaleBodyPreview != null) { PaleBodyPreview.enabled = true; } break;
            case NoraBodies.PaleHeels: if (PaleHeelsBodyPreview != null) { PaleHeelsBodyPreview.enabled = true; } break;
            case NoraBodies.PapilioBodyForHeels: if (PapilioBodyForHeelsBodyPreview != null) { PapilioBodyForHeelsBodyPreview.enabled = true; } break;
            case NoraBodies.DemonBody: if (DemonBodyBodyPreview != null) { DemonBodyBodyPreview.enabled = true; } break;
            case NoraBodies.DemonBodyForHeels: if (DemonBodyForHeelsBodyPreview != null) { DemonBodyForHeelsBodyPreview.enabled = true; } break;
            case NoraBodies.SerpientBody: if (SerpientBodyBodyPreview != null) { SerpientBodyBodyPreview.enabled = true; } break;
            case NoraBodies.SerpientBodyHeels: if (SerpientBodyHeelsBodyPreview != null) { SerpientBodyHeelsBodyPreview.enabled = true; } break;
            case NoraBodies.SilicantBody: if (SilicantBodyBodyPreview != null) { SilicantBodyBodyPreview.enabled = true; } break;
            case NoraBodies.SilicantBodyForHeels: if (SilicantBodyForHeelsBodyPreview != null) { SilicantBodyForHeelsBodyPreview.enabled = true; } break;
            case NoraBodies.BodPlaceholder8: if (BodPlaceholder8BodyPreview != null) { BodPlaceholder8BodyPreview.enabled = true; } break;
            case NoraBodies.BodPlaceholder9: if (BodPlaceholder9BodyPreview != null) { BodPlaceholder9BodyPreview.enabled = true; } break;
            case NoraBodies.PapilioBodyForHeels0: if (PapilioBodyForHeels0BodyPreview != null) { PapilioBodyForHeels0BodyPreview.enabled = true; } break;
            case NoraBodies.BodyForHighHeels: if (BodyForHighHeelsBodyPreview != null) { BodyForHighHeelsBodyPreview.enabled = true; } break;
            default: if (NormalBodyPreview != null) { NormalBodyPreview.enabled = true; } break;
        }
    }

    public void SetEyes(Eyes eyes)
    {
        HideAllEyes();
        switch (eyes)
        {
            case Eyes.Default: if (DefaultEyes != null) { DefaultEyes.enabled = true; } break;
            case Eyes.Sun: if (SunEyes != null) { SunEyes.enabled = true; } break;
            case Eyes.Lightning: if (LightningEyes != null) { LightningEyes.enabled = true; } break;
            case Eyes.Papilio: if (ButterflyEyes != null) { ButterflyEyes.enabled = true; } break;
            case Eyes.Cloud: if (CloudEyes != null) { CloudEyes.enabled = true; } break;
            case Eyes.Invisible: if (InvisibleEyes != null) { InvisibleEyes.enabled = true; } break;
            case Eyes.DemonEyes: if (DemonEyesEyes != null) { DemonEyesEyes.enabled = true; } break;
            case Eyes.SerpientEyes: if (SerpientEyesEyes != null) { SerpientEyesEyes.enabled = true; } break;
            case Eyes.SilicantEyes: if (SilicantEyesEyes != null) { SilicantEyesEyes.enabled = true; } break;
            case Eyes.EyPlaceholder4: if (EyPlaceholder4Eyes != null) { EyPlaceholder4Eyes.enabled = true; } break;
            default: if (DefaultEyes != null) { DefaultEyes.enabled = true; } break;
        }
    }

    public void SetEyesPreview(Eyes eyes)
    {
        HideAllEyesPreview();
        switch (eyes)
        {
            case Eyes.Default: if (DefaultEyesPreview != null) { DefaultEyesPreview.enabled = true; } break;
            case Eyes.Sun: if (SunEyesPreview != null) { SunEyesPreview.enabled = true; } break;
            case Eyes.Lightning: if (LightningEyesPreview != null) { LightningEyesPreview.enabled = true; } break;
            case Eyes.Papilio: if (ButterflyEyesPreview != null) { ButterflyEyesPreview.enabled = true; } break;
            case Eyes.Cloud: if (CloudEyesPreview != null) { CloudEyesPreview.enabled = true; } break;
            case Eyes.Invisible: if (InvisibleEyesPreview != null) { InvisibleEyesPreview.enabled = true; } break;
            case Eyes.DemonEyes: if (DemonEyesEyesPreview != null) { DemonEyesEyesPreview.enabled = true; } break;
            case Eyes.SerpientEyes: if (SerpientEyesEyesPreview != null) { SerpientEyesEyesPreview.enabled = true; } break;
            case Eyes.SilicantEyes: if (SilicantEyesEyesPreview != null) { SilicantEyesEyesPreview.enabled = true; } break;
            case Eyes.EyPlaceholder4: if (EyPlaceholder4EyesPreview != null) { EyPlaceholder4EyesPreview.enabled = true; } break;
            default: if (DefaultEyesPreview != null) { DefaultEyesPreview.enabled = true; } break;
        }
    }

    private void HideAllWings()
    {
        if (ButterflyWings != null) { ButterflyWings.enabled = false; }
        if (AngelWings != null) { AngelWings.enabled = false; }
        if (WingPlaceholder2 != null) { WingPlaceholder2.enabled = false; }
        if (WingPlaceholder3 != null) { WingPlaceholder3.enabled = false; }
        if (WingPlaceholder4 != null) { WingPlaceholder4.enabled = false; }
        if (WingPlaceholder5 != null) { WingPlaceholder5.enabled = false; }
    }

    private void HideAllWingsPreview()
    {
        if (ButterflyWingsPreview != null) { ButterflyWingsPreview.enabled = false; }
        if (AngelWingsPreview != null) { AngelWingsPreview.enabled = false; }
        if (WingPlaceholder2Preview != null) { WingPlaceholder2Preview.enabled = false; }
        if (WingPlaceholder3Preview != null) { WingPlaceholder3Preview.enabled = false; }
        if (WingPlaceholder4Preview != null) { WingPlaceholder4Preview.enabled = false; }
        if (WingPlaceholder5Preview != null) { WingPlaceholder5Preview.enabled = false; }
    }

    public void SetWings(WingsName wings)
    {
        HideAllWings();
        switch (wings)
        {
            case WingsName.Papilio: if (ButterflyWings != null) { ButterflyWings.enabled = true; } break;
            case WingsName.AngelWings: if (AngelWings != null) { AngelWings.enabled = true; } break;
            case WingsName.WingPlaceholder2: if (WingPlaceholder2 != null) { WingPlaceholder2.enabled = true; } break;
            case WingsName.WingPlaceholder3: if (WingPlaceholder3 != null) { WingPlaceholder3.enabled = true; } break;
            case WingsName.WingPlaceholder4: if (WingPlaceholder4 != null) { WingPlaceholder4.enabled = true; } break;
            case WingsName.WingPlaceholder5: if (WingPlaceholder5 != null) { WingPlaceholder5.enabled = true; } break;
            case WingsName.None: break;
        }
    }

    public void SetWingsPreview(WingsName wings)
    {
        HideAllWingsPreview();
        switch (wings)
        {
            case WingsName.Papilio: if (ButterflyWingsPreview != null) { ButterflyWingsPreview.enabled = true; } break;
            case WingsName.AngelWings: if (AngelWingsPreview != null) { AngelWingsPreview.enabled = true; } break;
            case WingsName.WingPlaceholder2: if (WingPlaceholder2Preview != null) { WingPlaceholder2Preview.enabled = true; } break;
            case WingsName.WingPlaceholder3: if (WingPlaceholder3Preview != null) { WingPlaceholder3Preview.enabled = true; } break;
            case WingsName.WingPlaceholder4: if (WingPlaceholder4Preview != null) { WingPlaceholder4Preview.enabled = true; } break;
            case WingsName.WingPlaceholder5: if (WingPlaceholder5Preview != null) { WingPlaceholder5Preview.enabled = true; } break;
            case WingsName.None: break;
        }
    }

    private void HideAllApron()
    {
        if (Overall != null) { Overall.enabled = false; }
        if (ApronPlaceholder1 != null) { ApronPlaceholder1.enabled = false; }
        if (ApronPlaceholder2 != null) { ApronPlaceholder2.enabled = false; }
        if (ApronPlaceholder3 != null) { ApronPlaceholder3.enabled = false; }
        if (ApronPlaceholder4 != null) { ApronPlaceholder4.enabled = false; }
        if (ApronPlaceholder5 != null) { ApronPlaceholder5.enabled = false; }
    }

    private void HideAllApronPreview()
    {
        if (OverallPreview != null) { OverallPreview.enabled = false; }
        if (ApronPlaceholder1Preview != null) { ApronPlaceholder1Preview.enabled = false; }
        if (ApronPlaceholder2Preview != null) { ApronPlaceholder2Preview.enabled = false; }
        if (ApronPlaceholder3Preview != null) { ApronPlaceholder3Preview.enabled = false; }
        if (ApronPlaceholder4Preview != null) { ApronPlaceholder4Preview.enabled = false; }
        if (ApronPlaceholder5Preview != null) { ApronPlaceholder5Preview.enabled = false; }
    }

    public void SetApron(ApronName apron)
    {
        HideAllApron();
        switch (apron)
        {
            case ApronName.Apron: if (Overall != null) { Overall.enabled = true; } break;
            case ApronName.ApronPlaceholder1: if (ApronPlaceholder1 != null) { ApronPlaceholder1.enabled = true; } break;
            case ApronName.ApronPlaceholder2: if (ApronPlaceholder2 != null) { ApronPlaceholder2.enabled = true; } break;
            case ApronName.ApronPlaceholder3: if (ApronPlaceholder3 != null) { ApronPlaceholder3.enabled = true; } break;
            case ApronName.ApronPlaceholder4: if (ApronPlaceholder4 != null) { ApronPlaceholder4.enabled = true; } break;
            case ApronName.ApronPlaceholder5: if (ApronPlaceholder5 != null) { ApronPlaceholder5.enabled = true; } break;
            case ApronName.None: break;
        }
    }

    public void SetApronPreview(ApronName apron)
    {
        HideAllApronPreview();
        switch (apron)
        {
            case ApronName.Apron: if (OverallPreview != null) { OverallPreview.enabled = true; } break;
            case ApronName.ApronPlaceholder1: if (ApronPlaceholder1Preview != null) { ApronPlaceholder1Preview.enabled = true; } break;
            case ApronName.ApronPlaceholder2: if (ApronPlaceholder2Preview != null) { ApronPlaceholder2Preview.enabled = true; } break;
            case ApronName.ApronPlaceholder3: if (ApronPlaceholder3Preview != null) { ApronPlaceholder3Preview.enabled = true; } break;
            case ApronName.ApronPlaceholder4: if (ApronPlaceholder4Preview != null) { ApronPlaceholder4Preview.enabled = true; } break;
            case ApronName.ApronPlaceholder5: if (ApronPlaceholder5Preview != null) { ApronPlaceholder5Preview.enabled = true; } break;
            case ApronName.None: break;
        }
    }

    private void HideAllHat()
    {
        if (Hat != null) { Hat.enabled = false; }
        if (HatPlaceholder1 != null) { HatPlaceholder1.enabled = false; }
        if (HatPlaceholder2 != null) { HatPlaceholder2.enabled = false; }
        if (HatPlaceholder3 != null) { HatPlaceholder3.enabled = false; }
        if (HatPlaceholder4 != null) { HatPlaceholder4.enabled = false; }
        if (HatPlaceholder5 != null) { HatPlaceholder5.enabled = false; }
    }

    private void HideAllHatPreview()
    {
        if (HatPreview != null) { HatPreview.enabled = false; }
        if (HatPlaceholder1Preview != null) { HatPlaceholder1Preview.enabled = false; }
        if (HatPlaceholder2Preview != null) { HatPlaceholder2Preview.enabled = false; }
        if (HatPlaceholder3Preview != null) { HatPlaceholder3Preview.enabled = false; }
        if (HatPlaceholder4Preview != null) { HatPlaceholder4Preview.enabled = false; }
        if (HatPlaceholder5Preview != null) { HatPlaceholder5Preview.enabled = false; }
    }

    public void SetHat(HatName hat)
    {
        HideAllHat();
        switch (hat)
        {
            case HatName.Hat: if (Hat != null) { Hat.enabled = true; } break;
            case HatName.HatPlaceholder1: if (HatPlaceholder1 != null) { HatPlaceholder1.enabled = true; } break;
            case HatName.HatPlaceholder2: if (HatPlaceholder2 != null) { HatPlaceholder2.enabled = true; } break;
            case HatName.HatPlaceholder3: if (HatPlaceholder3 != null) { HatPlaceholder3.enabled = true; } break;
            case HatName.HatPlaceholder4: if (HatPlaceholder4 != null) { HatPlaceholder4.enabled = true; } break;
            case HatName.HatPlaceholder5: if (HatPlaceholder5 != null) { HatPlaceholder5.enabled = true; } break;
            case HatName.None: break;
        }
    }

    public void SetHatPreview(HatName hat)
    {
        HideAllHatPreview();
        switch (hat)
        {
            case HatName.Hat: if (HatPreview != null) { HatPreview.enabled = true; } break;
            case HatName.HatPlaceholder1: if (HatPlaceholder1Preview != null) { HatPlaceholder1Preview.enabled = true; } break;
            case HatName.HatPlaceholder2: if (HatPlaceholder2Preview != null) { HatPlaceholder2Preview.enabled = true; } break;
            case HatName.HatPlaceholder3: if (HatPlaceholder3Preview != null) { HatPlaceholder3Preview.enabled = true; } break;
            case HatName.HatPlaceholder4: if (HatPlaceholder4Preview != null) { HatPlaceholder4Preview.enabled = true; } break;
            case HatName.HatPlaceholder5: if (HatPlaceholder5Preview != null) { HatPlaceholder5Preview.enabled = true; } break;
            case HatName.None: break;
        }
    }

    private void HideAllChoker()
    {
        if (Choker != null) { Choker.enabled = false; }
        if (WhiteLaceChoker != null) { WhiteLaceChoker.enabled = false; }
        if (BlackLaceChoker != null) { BlackLaceChoker.enabled = false; }
        if (JezebelleChoker != null) { JezebelleChoker.enabled = false; }
        if (ChokerPlaceholder4 != null) { ChokerPlaceholder4.enabled = false; }
        if (ChokerPlaceholder5 != null) { ChokerPlaceholder5.enabled = false; }
    }

    private void HideAllChokerPreview()
    {
        if (ChokerPreview != null) { ChokerPreview.enabled = false; }
        if (WhiteLaceChokerPreview != null) { WhiteLaceChokerPreview.enabled = false; }
        if (BlackLaceChokerPreview != null) { BlackLaceChokerPreview.enabled = false; }
        if (JezebelleChokerPreview != null) { JezebelleChokerPreview.enabled = false; }
        if (ChokerPlaceholder4Preview != null) { ChokerPlaceholder4Preview.enabled = false; }
        if (ChokerPlaceholder5Preview != null) { ChokerPlaceholder5Preview.enabled = false; }
    }

    public void SetChoker(ChokerAccessoryName choker)
    {
        HideAllChoker();
        switch (choker)
        {
            case ChokerAccessoryName.Choker: if (Choker != null) { Choker.enabled = true; } break;
            case ChokerAccessoryName.WhiteLaceChoker: if (WhiteLaceChoker != null) { WhiteLaceChoker.enabled = true; } break;
            case ChokerAccessoryName.BlackLaceChoker: if (BlackLaceChoker != null) { BlackLaceChoker.enabled = true; } break;
            case ChokerAccessoryName.JezebelleChoker: if (JezebelleChoker != null) { JezebelleChoker.enabled = true; } break;
            case ChokerAccessoryName.ChokerPlaceholder4: if (ChokerPlaceholder4 != null) { ChokerPlaceholder4.enabled = true; } break;
            case ChokerAccessoryName.ChokerPlaceholder5: if (ChokerPlaceholder5 != null) { ChokerPlaceholder5.enabled = true; } break;
            case ChokerAccessoryName.None: break;
        }
    }

    public void SetChokerPreview(ChokerAccessoryName choker)
    {
        HideAllChokerPreview();
        switch (choker)
        {
            case ChokerAccessoryName.Choker: if (ChokerPreview != null) { ChokerPreview.enabled = true; } break;
            case ChokerAccessoryName.WhiteLaceChoker: if (WhiteLaceChokerPreview != null) { WhiteLaceChokerPreview.enabled = true; } break;
            case ChokerAccessoryName.BlackLaceChoker: if (BlackLaceChokerPreview != null) { BlackLaceChokerPreview.enabled = true; } break;
            case ChokerAccessoryName.JezebelleChoker: if (JezebelleChokerPreview != null) { JezebelleChokerPreview.enabled = true; } break;
            case ChokerAccessoryName.ChokerPlaceholder4: if (ChokerPlaceholder4Preview != null) { ChokerPlaceholder4Preview.enabled = true; } break;
            case ChokerAccessoryName.ChokerPlaceholder5: if (ChokerPlaceholder5Preview != null) { ChokerPlaceholder5Preview.enabled = true; } break;
            case ChokerAccessoryName.None: break;
        }
    }

    private void HideAllVice()
    {
        if (Cigarette != null) { Cigarette.enabled = false; }
        if (VicePlaceholder1 != null) { VicePlaceholder1.enabled = false; }
        if (VicePlaceholder2 != null) { VicePlaceholder2.enabled = false; }
        if (VicePlaceholder3 != null) { VicePlaceholder3.enabled = false; }
        if (VicePlaceholder4 != null) { VicePlaceholder4.enabled = false; }
        if (VicePlaceholder5 != null) { VicePlaceholder5.enabled = false; }
    }

    private void HideAllVicePreview()
    {
        if (CigarettePreview != null) { CigarettePreview.enabled = false; }
        if (VicePlaceholder1Preview != null) { VicePlaceholder1Preview.enabled = false; }
        if (VicePlaceholder2Preview != null) { VicePlaceholder2Preview.enabled = false; }
        if (VicePlaceholder3Preview != null) { VicePlaceholder3Preview.enabled = false; }
        if (VicePlaceholder4Preview != null) { VicePlaceholder4Preview.enabled = false; }
        if (VicePlaceholder5Preview != null) { VicePlaceholder5Preview.enabled = false; }
    }

    public void SetVice(ViceName vice)
    {
        HideAllVice();
        switch (vice)
        {
            case ViceName.Cigarette: if (Cigarette != null) { Cigarette.enabled = true; } break;
            case ViceName.VicePlaceholder1: if (VicePlaceholder1 != null) { VicePlaceholder1.enabled = true; } break;
            case ViceName.VicePlaceholder2: if (VicePlaceholder2 != null) { VicePlaceholder2.enabled = true; } break;
            case ViceName.VicePlaceholder3: if (VicePlaceholder3 != null) { VicePlaceholder3.enabled = true; } break;
            case ViceName.VicePlaceholder4: if (VicePlaceholder4 != null) { VicePlaceholder4.enabled = true; } break;
            case ViceName.VicePlaceholder5: if (VicePlaceholder5 != null) { VicePlaceholder5.enabled = true; } break;
            case ViceName.None: break;
        }
    }

    public void SetVicePreview(ViceName vice)
    {
        HideAllVicePreview();
        switch (vice)
        {
            case ViceName.Cigarette: if (CigarettePreview != null) { CigarettePreview.enabled = true; } break;
            case ViceName.VicePlaceholder1: if (VicePlaceholder1Preview != null) { VicePlaceholder1Preview.enabled = true; } break;
            case ViceName.VicePlaceholder2: if (VicePlaceholder2Preview != null) { VicePlaceholder2Preview.enabled = true; } break;
            case ViceName.VicePlaceholder3: if (VicePlaceholder3Preview != null) { VicePlaceholder3Preview.enabled = true; } break;
            case ViceName.VicePlaceholder4: if (VicePlaceholder4Preview != null) { VicePlaceholder4Preview.enabled = true; } break;
            case ViceName.VicePlaceholder5: if (VicePlaceholder5Preview != null) { VicePlaceholder5Preview.enabled = true; } break;
            case ViceName.None: break;
        }
    }
    
    private HairName GetHairForOutfit(OutfitName outfit)
    {
        return GetOutfit(outfit)?.Hair ?? HairName.LongBrownHair;
    }

    private ShoesName GetShoesForOutfit(OutfitName outfit)
    {
        return GetOutfit(outfit)?.Shoes ?? ShoesName.WorkFlats;
    }
    
    private NecklaceName GetNecklaceForOutfit(OutfitName outfit)
    {
        return GetOutfit(outfit)?.Necklace ?? NecklaceName.None;
    }
    
    private GlassesName GetGlassesForOutfit(OutfitName outfit)
    {
        return GetOutfit(outfit)?.Glasses ?? GlassesName.None;
    }

    private NoraBodies GetBodyForOutfit(OutfitName outfit)
    {
        return GetOutfit(outfit)?.Body ?? NoraBodies.Normal;
    }

    private Eyes GetEyesForOutfit(OutfitName outfit)
    {
        return GetOutfit(outfit)?.Eyes ?? Eyes.Default;
    }

    private WingsName GetWingsForOutfit(OutfitName outfit)
    {
        return GetOutfit(outfit)?.Wings ?? WingsName.None;
    }

    private ApronName GetApronForOutfit(OutfitName outfit)
    {
        return GetOutfit(outfit)?.Apron ?? ApronName.None;
    }

    private HatName GetHatForOutfit(OutfitName outfit)
    {
        return GetOutfit(outfit)?.Hat ?? HatName.None;
    }

    private ChokerAccessoryName GetChokerForOutfit(OutfitName outfit)
    {
        return GetOutfit(outfit)?.Choker ?? ChokerAccessoryName.None;
    }

    private ViceName GetViceForOutfit(OutfitName outfit)
    {
        return GetOutfit(outfit)?.Vice ?? ViceName.None;
    }
    
    private Outfit GetOutfit(OutfitName outfit)
    {
        if (_outfitLookup == null) { BuildOutfitLookup(); }
        return _outfitLookup != null && _outfitLookup.TryGetValue(outfit, out Outfit data) ? data : null;
    }

    private void BuildOutfitLookup()
    {
        _outfitLookup = new Dictionary<OutfitName, Outfit>();
        if (Outfits == null) { return; }
        foreach (var outfit in Outfits)
        {
            if (outfit == null) { continue; }
            _outfitLookup[outfit.thisOutfit] = outfit;
        }
    }

    private List<OutfitName> GetInspectorOrderedOutfits()
    {
        if (_inspectorOrderedOutfits != null) { return _inspectorOrderedOutfits; }

        _inspectorOrderedOutfits = new List<OutfitName>();
        if (Outfits == null) { return _inspectorOrderedOutfits; }

        foreach (OutfitBand band in AllBands)
        {
            foreach (var type in InspectorSectionOrder)
            {
                foreach (var outfit in Outfits)
                {
                    if (outfit == null || outfit.thisOutfit == OutfitName.None) 
                    { continue; }


                    if (FilterUnbandedAndUnspawnFromPrevNext)
                    {

                        if (outfit.outfitBand == OutfitBand.Unbanded)
                        {
                            continue;
                        }

                        if (outfit.outfitType == OutfitType.Deleted)
                        {
                            continue;
                        }
                    }

                    if (outfit.outfitBand != band) { continue; }
                    if (outfit.outfitType != type) { continue; }
                    _inspectorOrderedOutfits.Add(outfit.thisOutfit);
                }
            }
        }

        return _inspectorOrderedOutfits;
    }

    private void InstantiatePrefabs(List<GameObject> prefabs)
    {
        if (prefabs == null || SkinnedMeshRendererParentOutfits == null) { return; }
        if (Body == null) { Debug.LogError("Body SkinnedMeshRenderer is not assigned on NorasWardrobe!"); return; }
        Transform rootBone = Body.rootBone;
        Transform[] bones = Body.bones;
        foreach (var prefab in prefabs)
        {
            if (prefab == null) { continue; }
            GameObject instance = Instantiate(prefab, SkinnedMeshRendererParentOutfits.transform);
            foreach (var smr in instance.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (smr == null) { continue; }
                smr.rootBone = rootBone;
                smr.bones = bones;
                smr.updateWhenOffscreen = true;
                smr.enabled = true;
            }
        }
    }

    private void InstantiatePrefabsPreview(List<GameObject> prefabs)
    {
        if (prefabs == null || SkinnedMeshRendererParentOutfitsPreview == null) { return; }
        if (BodyPreview == null) { Debug.LogError("BodyPreview SkinnedMeshRenderer is not assigned on NorasWardrobe!"); return; }
        Transform rootBone = BodyPreview.rootBone;
        Transform[] bones = BodyPreview.bones;
        foreach (var prefab in prefabs)
        {
            if (prefab == null) { continue; }
            GameObject instance = Instantiate(prefab, SkinnedMeshRendererParentOutfitsPreview.transform);
            foreach (var smr in instance.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (smr == null) { continue; }
                smr.rootBone = rootBone;
                smr.bones = bones;
                smr.updateWhenOffscreen = true;
                smr.enabled = true;
            }
        }
    }

    public bool IsOutfitSpawnable(OutfitName outfit)
    {
        var data = GetOutfit(outfit);
        if (data == null) { return true; }
        if (data.outfitType == OutfitType.Deleted) { return false; }
        return data.SpawnAs;
    }

    public void NextOutfit()
    {
        List<OutfitName> order = new List<OutfitName>(GetInspectorOrderedOutfits());
        order.Remove(OutfitName.Work);
        if (order.Count == 0) { return; }

        int index = order.IndexOf(currentOutfit);

        if (index < 0)
        {
            SwitchToOutfit(order[0]);
            return;
        }

        if (index == order.Count - 1)
        {
            SwitchToOutfit(OutfitName.Work);
            return;
        }

        SwitchToOutfit(order[index + 1]);
    }

    public void PreviousOutfit()
    {
        List<OutfitName> order = new List<OutfitName>(GetInspectorOrderedOutfits());
        order.Remove(OutfitName.Work);
        if (order.Count == 0) { return; }

        int index = order.IndexOf(currentOutfit);

        if (index < 0)
        {
            SwitchToOutfit(order[order.Count - 1]);
            return;
        }

        if (index == 0)
        {
            SwitchToOutfit(OutfitName.Work);
            return;
        }

        SwitchToOutfit(order[index - 1]);
    }

#if UNITY_EDITOR
    public void StepOutfitFiltered(int direction, Func<Outfit, bool> filter)
    {
        List<OutfitName> order = new List<OutfitName>(GetInspectorOrderedOutfits());
        order.Remove(OutfitName.Work);
        if (order.Count == 0) { return; }

        int index = order.IndexOf(currentOutfit);
        bool startedInList = index >= 0;
        if (!startedInList) { index = direction > 0 ? -1 : order.Count; }

        for (int i = 0; i <= order.Count; i++)
        {
            index += direction;

            if (index >= order.Count || index < 0)
            {
                if (startedInList)
                {
                    SwitchToOutfit(OutfitName.Work);
                    return;
                }

                index = direction > 0 ? 0 : order.Count - 1;
            }

            Outfit candidate = GetOutfit(order[index]);
            if (filter == null || (candidate != null && filter(candidate)))
            {
                SwitchToOutfit(order[index]);
                return;
            }
        }

        Debug.LogWarning("NorasWardrobe: No outfits match the current filter.");
    }
#endif

    private void SwitchToOutfit(OutfitName outfit)
    {
        if (outfit == OutfitName.None) { DisableAllMainOutfits(); return; }
        ToggleOutfit(outfit, true);
    }

    public void ToggleOutfit(OutfitName outfit, bool? forceOn = null)
    {
        var data = GetOutfit(outfit);
        JiggleToggle(data != null && data.Jiggle);
        ToggleMainOutfit(outfit, forceOn);
    }

    public void ToggleUndergarments(bool? forceOn = null) { ToggleOutfit(OutfitName.Undergarments, forceOn); }

    private void JiggleToggle(bool isJiggly = false)
    {
        if (JiggleLeftBoob != null) { JiggleLeftBoob.SetActive(isJiggly); }
        if (JiggleRightBoob != null) { JiggleRightBoob.SetActive(isJiggly); }
        if (JiggleLeftButtcheek != null) { JiggleLeftButtcheek.SetActive(isJiggly); }
        if (JiggleRightButtcheek != null) { JiggleRightButtcheek.SetActive(isJiggly); }
    }

    private void ToggleMainOutfit(OutfitName outfit, bool? forceOn = null)
    {
        if (forceOn.HasValue)
        {
            if (forceOn.Value) { SetMainOutfit(outfit); }
            else { DisableAllMainOutfits(); }
        }
        else
        {
            if (currentOutfit == outfit) { DisableAllMainOutfits(); }
            else { SetMainOutfit(outfit); }
        }
    }

    public void SetMainOutfit(OutfitName outfit)
    {
        ClearOutfitMeshes();
        currentOutfit = outfit;

        var data = GetOutfit(outfit);
        if (data != null) { InstantiatePrefabs(data.OutfitPrefabs); }

        SetHair(GetHairForOutfit(outfit));
        SetShoes(GetShoesForOutfit(outfit));
        SetNecklace(GetNecklaceForOutfit(outfit));
        SetGlasses(GetGlassesForOutfit(outfit));
        SetBody(GetBodyForOutfit(outfit));
        SetEyes(GetEyesForOutfit(outfit));
        SetWings(GetWingsForOutfit(outfit));
        SetApron(GetApronForOutfit(outfit));
        SetHat(GetHatForOutfit(outfit));
        SetChoker(GetChokerForOutfit(outfit));
        SetVice(GetViceForOutfit(outfit));
        ApplyBodyColors(outfit);

        if (data.outfitType != OutfitType.Pyjamas)
        {
            PersistCurrentOutfit(outfit);
        }

        string OutfitDebugText =
            "Title: " + data.outfitTitle +
            "\n<size=11> </size>\nOID: " + (int)data.thisOutfit + "\nEnum: " + data.thisOutfit + 
            "\n<size=11> </size>\nType: " + data.outfitType +
            "\n<size=11> </size>\nCluster Band: " + data.outfitBand +
            "\n<size=11> </size>\nSpawnable: " + (data.SpawnAs ? "<b>True</b>" : "False") +
            "\n<size=11> </size>\nDeleted: " + (data.outfitType == OutfitType.Deleted ? "<b>True</b>" : "False") +
            "\n<size=11> </size>\nBurned: " + (IsOutfitBurned(outfit) ? "<b>True</b>" : "False") +
            "\n<size=11> </size>\nHair: " + data.Hair +
            "\n<size=11> </size>\nShoes: " + data.Shoes +
            "\n<size=11> </size>\nNecklace: " + data.Necklace +
            "\n<size=11> </size>\nGlasses: " + data.Glasses +
            "\n<size=11> </size>\nBody: " + data.Body +
            "\n<size=11> </size>\nDescription: " + data.OutfitDescription +
            "\n<size=11> </size>\nAbout: " + data.OutfitNoraAbout;

        EventManager.OutfitWasChanged(OutfitDebugText, data.outfitType == OutfitType.Deleted);
        
    }
    
    public void SetMainOutfitPreview(OutfitName outfit)
    {
        ClearOutfitMeshesPreview();

        var data = GetOutfit(outfit);
        if (data != null) { InstantiatePrefabsPreview(data.OutfitPrefabs); }

        SetHairPreview(GetHairForOutfit(outfit));
        SetShoesPreview(GetShoesForOutfit(outfit));
        SetNecklacePreview(GetNecklaceForOutfit(outfit));
        SetGlassesPreview(GetGlassesForOutfit(outfit));
        SetBodyPreview(GetBodyForOutfit(outfit));
        SetEyesPreview(GetEyesForOutfit(outfit));
        SetWingsPreview(GetWingsForOutfit(outfit));
        SetApronPreview(GetApronForOutfit(outfit));
        SetHatPreview(GetHatForOutfit(outfit));
        SetChokerPreview(GetChokerForOutfit(outfit));
        SetVicePreview(GetViceForOutfit(outfit));
        ApplyBodyColorsPreview(outfit);
    }

    public void ApplyPreviewOutfit(OutfitName outfit)
    {
        ToggleOutfit(outfit);
        ClearPreview();
    }

    public void CancelPreviewOutfit()
    {
        ClearPreview();
    }

    public void ClearPreview()
    {
    }

    public void DisableAllMainOutfits()
    {
        ClearOutfitMeshes();
        currentOutfit = OutfitName.None;
        SetHair(HairName.LongBrownHair);
        HideAllShoes();
        HideAllNecklaces();
        HideAllGlasses();
        SetBody(NoraBodies.Normal);
        SetEyes(Eyes.Default);
        SetWings(WingsName.None);
        SetApron(ApronName.None);
        SetHat(HatName.None);
        SetChoker(ChokerAccessoryName.None);
        SetVice(ViceName.None);
    }

    public void UndressAsIs()
    {
        HideAllWings();
        HideAllApron();
        HideAllHat();
        HideAllChoker();
        HideAllVice();
        ClearOutfitMeshes();
        currentOutfit = OutfitName.None;
    }

    private OutfitName PickRandom(OutfitName[] pool, bool requireSpawnable = true)
    {
        OutfitName[] eligible = pool
            .Where(o =>
            {
                Outfit data = GetOutfit(o);

                if (data == null || data.outfitType == OutfitType.Deleted)
                    return false;

                return (!requireSpawnable || data.SpawnAs) && o != currentOutfit;
            })
            .ToArray();

        if (eligible.Length == 0)
        {
            eligible = pool
                .Where(o =>
                {
                    Outfit data = GetOutfit(o);

                    if (data == null || data.outfitType == OutfitType.Deleted)
                        return false;

                    return !requireSpawnable || data.SpawnAs;
                })
                .ToArray();
        }

        if (eligible.Length == 0)
            return currentOutfit;

        return eligible[Random.Range(0, eligible.Length)];
    }

    private OutfitName[] GetOutfitsOfType(OutfitType type)
    {
        if (Outfits == null) { return new OutfitName[0]; }
        return Outfits
            .Where(o => o != null && o.outfitType == type && o.thisOutfit != OutfitName.None)
            .Select(o => o.thisOutfit)
            .ToArray();
    }

    public void SetRandomOutfitOfType(OutfitType type)
    {
        OutfitName[] pool;

        switch (type)
        {
            case OutfitType.Work:
                pool = GetOutfitsOfType(OutfitType.Work);
                break;
            case OutfitType.Main:
                pool = GetOutfitsOfType(OutfitType.Main);
                break;
            case OutfitType.Pyjamas:
                pool = GetOutfitsOfType(OutfitType.Pyjamas);
                break;
            case OutfitType.NightOut:
                pool = GetOutfitsOfType(OutfitType.NightOut);
                break;
            case OutfitType.Special:
                pool = GetOutfitsOfType(OutfitType.Special);
                break;
            case OutfitType.Storyline:
                pool = GetOutfitsOfType(OutfitType.Storyline);
                break;
            case OutfitType.Undergarments:
                pool = GetOutfitsOfType(OutfitType.Undergarments);
                break;
            default:
                Debug.LogWarning($"NorasWardrobe: No outfit pool defined for type {type}");
                return;
        }

        if (pool.Length == 0)
        {
            Debug.LogWarning($"NorasWardrobe: No outfits found for type {type}");
            return;
        }

        bool requireSpawnable =
            type != OutfitType.Storyline &&
            type != OutfitType.Pyjamas &&
            type != OutfitType.Undergarments;

        SwitchToOutfit(PickRandom(pool, requireSpawnable));
    }
    public void SetRandomOutfitOfBand(OutfitBand band)
    {
        List<OutfitName> pool = GetBandPool(band, false);

        if (pool.Count == 0)
        {
            Debug.LogWarning($"NorasWardrobe: No spawnable outfits found in Band {band}");
            return;
        }

        SwitchToOutfit(PickRandom(pool.ToArray()));
    }

    public void SetRandomDeletedOutfit()
    {
        OutfitName[] pool = Outfits
            .Where(o => o != null &&
                        o.thisOutfit != OutfitName.None &&
                        (o.outfitType == OutfitType.Deleted))
            .Select(o => o.thisOutfit)
            .Distinct()
            .ToArray();

        if (pool.Length == 0)
        {
            Debug.LogWarning("NorasWardrobe: No deleted or marked-for-deletion outfits found.");
            return;
        }

        OutfitName[] eligible = pool.Where(o => o != currentOutfit).ToArray();

        if (eligible.Length == 0)
            eligible = pool;

        SwitchToOutfit(eligible[Random.Range(0, eligible.Length)]);
    }

    public void SetRandomOutfitOfTypeAndBand(OutfitType type, OutfitBand outfitBand = OutfitBand.A)
    {
        OutfitName[] pool;

        switch (type)
        {
            case OutfitType.Work:
                pool = GetOutfitsOfType(OutfitType.Work);
                break;
            case OutfitType.Main:
                pool = GetOutfitsOfType(OutfitType.Main);
                break;
            case OutfitType.Pyjamas:
                pool = GetOutfitsOfType(OutfitType.Pyjamas);
                break;
            case OutfitType.NightOut:
                pool = GetOutfitsOfType(OutfitType.NightOut);
                break;
            case OutfitType.Special:
                pool = GetOutfitsOfType(OutfitType.Special);
                break;
            case OutfitType.Storyline:
                pool = GetOutfitsOfType(OutfitType.Storyline);
                break;
            case OutfitType.Undergarments:
                pool = GetOutfitsOfType(OutfitType.Undergarments);
                break;
            default:
                Debug.LogWarning($"NorasWardrobe: No outfit pool defined for type {type}");
                return;
        }

        if (pool.Length == 0)
        {
            Debug.LogWarning($"NorasWardrobe: No outfits found for type {type}");
            return;
        }

        SwitchToOutfit(PickRandom(pool));
    }

    private SkinnedMeshRenderer GetBodyRenderer(NoraBodies body)
    {
        switch (body)
        {
            case NoraBodies.Normal: return NormalBody;
            case NoraBodies.Sun: return SunBody;
            case NoraBodies.Papilio: return PapilioBody;
            case NoraBodies.Cloud: return CloudBody;
            case NoraBodies.Lightning: return LightningBody;
            case NoraBodies.Indian: return IndianBody;
            case NoraBodies.IndianHeels: return IndianHeelsBody;
            case NoraBodies.Asian: return AsianBody;
            case NoraBodies.AsianHeels: return AsianHeelsBody;
            case NoraBodies.Hispanic: return HispanicBody;
            case NoraBodies.HispanicHeels: return HispanicHeelsBody;
            case NoraBodies.Black: return BlackBody;
            case NoraBodies.BlackHeels: return BlackHeelsBody;
            case NoraBodies.Pale: return PaleBody;
            case NoraBodies.PaleHeels: return PaleHeelsBody;
            case NoraBodies.PapilioBodyForHeels: return PapilioBodyForHeelsBody;
            case NoraBodies.DemonBody: return DemonBodyBody;
            case NoraBodies.DemonBodyForHeels: return DemonBodyForHeelsBody;
            case NoraBodies.SerpientBody: return SerpientBodyBody;
            case NoraBodies.SerpientBodyHeels: return SerpientBodyHeelsBody;
            case NoraBodies.SilicantBody: return SilicantBodyBody;
            case NoraBodies.SilicantBodyForHeels: return SilicantBodyForHeelsBody;
            case NoraBodies.BodPlaceholder8: return BodPlaceholder8Body;
            case NoraBodies.BodPlaceholder9: return BodPlaceholder9Body;
            case NoraBodies.PapilioBodyForHeels0: return PapilioBodyForHeels0Body;
            case NoraBodies.BodyForHighHeels: return BodyForHighHeelsBody;
            default: return NormalBody;
        }
    }

    private SkinnedMeshRenderer GetBodyRendererPreview(NoraBodies body)
    {
        switch (body)
        {
            case NoraBodies.Normal: return NormalBodyPreview;
            case NoraBodies.Sun: return SunBodyPreview;
            case NoraBodies.Papilio: return PapilioBodyPreview;
            case NoraBodies.Cloud: return CloudBodyPreview;
            case NoraBodies.Lightning: return LightningBodyPreview;
            case NoraBodies.Indian: return IndianBodyPreview;
            case NoraBodies.IndianHeels: return IndianHeelsBodyPreview;
            case NoraBodies.Asian: return AsianBodyPreview;
            case NoraBodies.AsianHeels: return AsianHeelsBodyPreview;
            case NoraBodies.Hispanic: return HispanicBodyPreview;
            case NoraBodies.HispanicHeels: return HispanicHeelsBodyPreview;
            case NoraBodies.Black: return BlackBodyPreview;
            case NoraBodies.BlackHeels: return BlackHeelsBodyPreview;
            case NoraBodies.Pale: return PaleBodyPreview;
            case NoraBodies.PaleHeels: return PaleHeelsBodyPreview;
            case NoraBodies.PapilioBodyForHeels: return PapilioBodyForHeelsBodyPreview;
            case NoraBodies.DemonBody: return DemonBodyBodyPreview;
            case NoraBodies.DemonBodyForHeels: return DemonBodyForHeelsBodyPreview;
            case NoraBodies.SerpientBody: return SerpientBodyBodyPreview;
            case NoraBodies.SerpientBodyHeels: return SerpientBodyHeelsBodyPreview;
            case NoraBodies.SilicantBody: return SilicantBodyBodyPreview;
            case NoraBodies.SilicantBodyForHeels: return SilicantBodyForHeelsBodyPreview;
            case NoraBodies.BodPlaceholder8: return BodPlaceholder8BodyPreview;
            case NoraBodies.BodPlaceholder9: return BodPlaceholder9BodyPreview;
            case NoraBodies.PapilioBodyForHeels0: return PapilioBodyForHeels0BodyPreview;
            case NoraBodies.BodyForHighHeels: return BodyForHighHeelsBodyPreview;
            default: return NormalBodyPreview;
        }
    }

    private void ApplyBodyColors(OutfitName outfit)
    {
        SkinnedMeshRenderer target = GetBodyRenderer(GetBodyForOutfit(outfit));
        if (target == null) { target = Body; }
        if (target == null) { return; }

        Color lipColor = GetLipColorForOutfit(outfit);
        Color nailColor = GetNailColorForOutfit(outfit);
        Material[] materials = Application.isPlaying ? target.materials : target.sharedMaterials;
        for (int i = 0; i < materials.Length; i++)
        {
            if (materials[i] == null)
            {
                continue;
            }
            string matName = materials[i].name.ToLower();
            if (matName.Contains("lips"))
            {
                materials[i].color = lipColor;
            }
            else if (matName.Contains("fingernail") || matName.Contains("nail"))
            {
                materials[i].color = nailColor;
            }
        }
        if (Application.isPlaying) { target.materials = materials; }
    }
    
    
    private void ApplyBodyColorsPreview(OutfitName outfit)
    {
        SkinnedMeshRenderer target = GetBodyRendererPreview(GetBodyForOutfit(outfit));
        if (target == null) { target = BodyPreview; }
        if (target == null) { return; }

        Color lipColor = GetLipColorForOutfit(outfit);
        Color nailColor = GetNailColorForOutfit(outfit);
        Material[] materials = Application.isPlaying ? target.materials : target.sharedMaterials;
        for (int i = 0; i < materials.Length; i++)
        {
            if (materials[i] == null) { continue; }
            string matName = materials[i].name.ToLower();
            if (matName.Contains("lips")) { materials[i].color = lipColor; }
            else if (matName.Contains("fingernail") || matName.Contains("nail")) { materials[i].color = nailColor; }
        }
        if (Application.isPlaying) { target.materials = materials; }
    }
    
    
    private Color GetLipColorForOutfit(OutfitName outfit)
    {
        var data = GetOutfit(outfit);
        return data != null ? data.lipsColor : Color.white;
    }

    private Color GetNailColorForOutfit(OutfitName outfit)
    {
        var data = GetOutfit(outfit);
        return data != null ? data.nailsColor : Color.white;
    }

    public void Undress(InputAction.CallbackContext callbackContext = new InputAction.CallbackContext())
    {
        UndressAsIs();
    }
    
    
    private void EnsureUniqueBodyMaterials(SkinnedMeshRenderer smr)
    {
        if (smr == null) { return; }
        Material[] mats = smr.sharedMaterials;
        for (int i = 0; i < mats.Length; i++)
        {
            if (mats[i] != null) { mats[i] = new Material(mats[i]); }
        }
        smr.sharedMaterials = mats;
    }

}

#if UNITY_EDITOR
[CustomEditor(typeof(NorasWardrobe))]
public class NorasWardrobeEditor : Editor
{
    private const float ButtonHeight = 28f;
    private const float ButtonSpacing = 4f;
    private const float SideMargin = 40f;
    private const int DefaultColumns = 3;
    private const string FilterSessionKey = "NorasWardrobeEditor.OutfitFilter";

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
        MarkedForDeletion,
        TypeDeleted
    }

    private OutfitFilter _filter = OutfitFilter.All;

    private OutfitName? _pendingPreviewOutfit;
    private string _outfitSearchText = string.Empty;
    private Rect _searchAreaRect;

    private bool _usageStatsFoldout;
    private bool _usageIncludeDeleted;
    private readonly Dictionary<string, bool> _usageFoldouts = new Dictionary<string, bool>();

    private void OnEnable()
    {
        _pendingPreviewOutfit = null;
        _outfitSearchText = string.Empty;
        _filter = (OutfitFilter)SessionState.GetInt(FilterSessionKey, (int)OutfitFilter.All);
        EditorApplication.update += OnEditorUpdate;
    }

    private void OnDisable()
    {
        EditorApplication.update -= OnEditorUpdate;
    }

    private void OnEditorUpdate()
    {
        if (string.IsNullOrEmpty(_outfitSearchText)) { return; }

        EditorWindow focused = EditorWindow.focusedWindow;
        bool inspectorFocused = focused != null && focused.GetType().Name == "InspectorWindow";

        if (!inspectorFocused)
        {
            _outfitSearchText = string.Empty;
            Repaint();
        }
    }
    


    private static string GetFilterLabel(OutfitFilter filter)
    {
        switch (filter)
        {
            case OutfitFilter.All: return "All";
            case OutfitFilter.BandA: return "Only Band: A";
            case OutfitFilter.BandB: return "Only Band: B";
            case OutfitFilter.BandC: return "Only Band: C";
            case OutfitFilter.BandD: return "Only Band: D";
            case OutfitFilter.BandE: return "Only Band: E";
            case OutfitFilter.BandF: return "Only Band: F";
            case OutfitFilter.BandG: return "Only Band: G";
            case OutfitFilter.BandH: return "Only Band: H";
            case OutfitFilter.Unbanded: return "Only Unbanded";
            case OutfitFilter.TypeWork: return "Only Type: Work";
            case OutfitFilter.TypeMain: return "Only Type: Main";
            case OutfitFilter.TypePyjamas: return "Only Type: Pyjamas";
            case OutfitFilter.TypeNightOut: return "Only Type: NightOut";
            case OutfitFilter.TypeSpecial: return "Only Type: Special";
            case OutfitFilter.TypeStoryline: return "Only Type: Storyline";
            case OutfitFilter.TypeUndergarments: return "Only Type: Undergarments";
            case OutfitFilter.TypeDeleted: return "Only Type: Deleted";
            case OutfitFilter.MarkedForDeletion: return "Only Marked For Deletion";
            default: return "All";
        }
    }


    private static Func<Outfit, bool> GetFilterPredicate(OutfitFilter filter)
    {
        switch (filter)
        {
            case OutfitFilter.BandA: return o => o.outfitBand == OutfitBand.A;
            case OutfitFilter.BandB: return o => o.outfitBand == OutfitBand.B;
            case OutfitFilter.BandC: return o => o.outfitBand == OutfitBand.C;
            case OutfitFilter.BandD: return o => o.outfitBand == OutfitBand.D;
            case OutfitFilter.BandE: return o => o.outfitBand == OutfitBand.E;
            case OutfitFilter.BandF: return o => o.outfitBand == OutfitBand.F;
            case OutfitFilter.BandG: return o => o.outfitBand == OutfitBand.G;
            case OutfitFilter.BandH: return o => o.outfitBand == OutfitBand.H;
            case OutfitFilter.Unbanded: return o => o.outfitBand == OutfitBand.Unbanded;
            case OutfitFilter.TypeWork: return o => o.outfitType == OutfitType.Work;
            case OutfitFilter.TypeMain: return o => o.outfitType == OutfitType.Main;
            case OutfitFilter.TypePyjamas: return o => o.outfitType == OutfitType.Pyjamas;
            case OutfitFilter.TypeNightOut: return o => o.outfitType == OutfitType.NightOut;
            case OutfitFilter.TypeSpecial: return o => o.outfitType == OutfitType.Special;
            case OutfitFilter.TypeStoryline: return o => o.outfitType == OutfitType.Storyline;
            case OutfitFilter.TypeUndergarments: return o => o.outfitType == OutfitType.Undergarments;
            case OutfitFilter.TypeDeleted: return o => o.outfitType == OutfitType.Deleted;
            default: return null;
        }
    }

    private void AddFilterMenuItem(GenericMenu menu, OutfitFilter filter)
    {
        menu.AddItem(new GUIContent(GetFilterLabel(filter)), _filter == filter, () =>
        {
            _filter = filter;
            SessionState.SetInt(FilterSessionKey, (int)filter);
            Repaint();
        });
    }

    private void DrawFilterDropdown(GUIStyle style)
    {
        if (GUILayout.Button("Filter: " + GetFilterLabel(_filter) + "  \u25BE", style, GUILayout.Height(ButtonHeight)))
        {
            GenericMenu menu = new GenericMenu();
            AddFilterMenuItem(menu, OutfitFilter.All);
            AddFilterMenuItem(menu, OutfitFilter.BandA);
            AddFilterMenuItem(menu, OutfitFilter.BandB);
            AddFilterMenuItem(menu, OutfitFilter.BandC);
            AddFilterMenuItem(menu, OutfitFilter.BandD);
            AddFilterMenuItem(menu, OutfitFilter.BandE);
            AddFilterMenuItem(menu, OutfitFilter.BandF);
            AddFilterMenuItem(menu, OutfitFilter.BandG);
            AddFilterMenuItem(menu, OutfitFilter.BandH);
            AddFilterMenuItem(menu, OutfitFilter.Unbanded);
            menu.AddSeparator("");
            AddFilterMenuItem(menu, OutfitFilter.TypeWork);
            AddFilterMenuItem(menu, OutfitFilter.TypeMain);
            AddFilterMenuItem(menu, OutfitFilter.TypePyjamas);
            AddFilterMenuItem(menu, OutfitFilter.TypeNightOut);
            AddFilterMenuItem(menu, OutfitFilter.TypeSpecial);
            AddFilterMenuItem(menu, OutfitFilter.TypeStoryline);
            AddFilterMenuItem(menu, OutfitFilter.TypeUndergarments);
            AddFilterMenuItem(menu, OutfitFilter.TypeDeleted);
            menu.AddSeparator("");
            AddFilterMenuItem(menu, OutfitFilter.MarkedForDeletion);
            menu.ShowAsContext();
        }
    }

    public override void OnInspectorGUI()
    {
        NorasWardrobe me = (NorasWardrobe)target;

        if (!me.PreviewEnabled && _pendingPreviewOutfit.HasValue)
        {
            me.CancelPreviewOutfit();
            _pendingPreviewOutfit = null;
        }

        var clearAllStyle = new GUIStyle(GUI.skin.button)
        {
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }
        };


        

        var redButton = new GUIStyle(GUI.skin.button)
        {
            fontStyle = FontStyle.Bold,
            fontSize = 12,
            alignment = TextAnchor.MiddleCenter,
            padding = new RectOffset(3, 3, 3, 3)
        };
        
        
        Texture2D myTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(
            "Assets/Editor/butterflyeditor.png"
        );

        var boxStyle = new GUIStyle
        {
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft,
            padding = new RectOffset(5, 5, 5, 5)
        };

        boxStyle.normal.textColor = Color.white;
        boxStyle.normal.background = myTexture;


        var statsTitle = new GUIStyle(GUI.skin.label)
        {
            fontStyle = FontStyle.Bold,
            fontSize = 16,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = Color.white },
            padding = new RectOffset(3, 3, 3, 3)
        };


        var statsStyle = new GUIStyle(GUI.skin.label)
        {
            fontStyle = FontStyle.Bold,
            fontSize = 12,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = Color.white },
            padding = new RectOffset(3, 3, 3, 3)
        };


        var statsbuttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontStyle = FontStyle.Bold,
            fontSize = 12,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = Color.white },
            padding = new RectOffset(3, 3, 3, 3)
        };


        var resultsbuttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontStyle = FontStyle.Bold,
            fontSize = 14,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = new Color(0.7f, 0.4f, 1f) },
            padding = new RectOffset(3, 3, 3, 3)
        };


        
        EditorGUILayout.BeginVertical(boxStyle);
        
        DrawOutfitStats(me,  boxStyle,statsTitle, statsStyle, statsbuttonStyle);
        
        EditorGUILayout.Space();
        

        GUI.backgroundColor = Color.red;
        DrawButtonRow(me, redButton,
            ("Previous Outfit", () => { me.StepOutfitFiltered(-1, GetFilterPredicate(_filter)); SelectOutfitAsset(me); }),
            ("Next Outfit", () => { me.StepOutfitFiltered(1, GetFilterPredicate(_filter)); SelectOutfitAsset(me); }));

        DrawFilterDropdown(redButton);
        
        
        EditorGUILayout.Space();

        
        
        
        
        
        DrawOutfitSearch(me, statsTitle, resultsbuttonStyle);

        
        
        EditorGUILayout.Space();

        DrawOutfitTypeSection(me, clearAllStyle, "Storyline Outfits", OutfitType.Storyline, new Color(0.1f, 0.1f, 0.5f));
        EditorGUILayout.Space();
        DrawOutfitTypeSection(me, clearAllStyle, "Work Outfits", OutfitType.Work, Color.cyan);

        EditorGUILayout.Space();
        DrawOutfitTypeSection(me, clearAllStyle, "Main Outfits", OutfitType.Main, Color.green);

        EditorGUILayout.Space();
        DrawOutfitTypeSection(me, clearAllStyle, "PJs", OutfitType.Pyjamas, new Color(0.5f, 0.8f, 1f));

        EditorGUILayout.Space();
        DrawOutfitTypeSection(me, clearAllStyle, "Night Out", OutfitType.NightOut, new Color(1f, 0.6f, 0.8f));

        EditorGUILayout.Space();
        DrawOutfitTypeSection(me, clearAllStyle, "Special Outfits", OutfitType.Special, new Color(0.7f, 0.4f, 1f));

        EditorGUILayout.Space();
        DrawOutfitTypeSection(me, clearAllStyle, "Undergarments", OutfitType.Undergarments, Color.red);

        EditorGUILayout.Space();
        DrawOutfitTypeSection(me, clearAllStyle, "Deleted Outfits", OutfitType.Deleted, new Color(0.4f, 0.4f, 0.4f));

        EditorGUILayout.Space();
        GUI.backgroundColor = Color.yellow;

        EditorGUILayout.LabelField("Wings", EditorStyles.boldLabel);
        DrawButtonRow(me, clearAllStyle,
            ("Papilio", () => me.SetWings(WingsName.Papilio)),
            ("AngelWings", () => me.SetWings(WingsName.AngelWings)),
            ("WingPlaceholder2", () => me.SetWings(WingsName.WingPlaceholder2)));
        DrawButtonRow(me, clearAllStyle,
            ("WingPlaceholder3", () => me.SetWings(WingsName.WingPlaceholder3)),
            ("WingPlaceholder4", () => me.SetWings(WingsName.WingPlaceholder4)),
            ("WingPlaceholder5", () => me.SetWings(WingsName.WingPlaceholder5)));
        DrawButtonRow(me, clearAllStyle, ("None", () => me.SetWings(WingsName.None)));

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Apron", EditorStyles.boldLabel);
        DrawButtonRow(me, clearAllStyle,
            ("Apron", () => me.SetApron(ApronName.Apron)),
            ("ApronPlaceholder1", () => me.SetApron(ApronName.ApronPlaceholder1)),
            ("ApronPlaceholder2", () => me.SetApron(ApronName.ApronPlaceholder2)));
        DrawButtonRow(me, clearAllStyle,
            ("ApronPlaceholder3", () => me.SetApron(ApronName.ApronPlaceholder3)),
            ("ApronPlaceholder4", () => me.SetApron(ApronName.ApronPlaceholder4)),
            ("ApronPlaceholder5", () => me.SetApron(ApronName.ApronPlaceholder5)));
        DrawButtonRow(me, clearAllStyle, ("None", () => me.SetApron(ApronName.None)));

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Hat", EditorStyles.boldLabel);
        DrawButtonRow(me, clearAllStyle,
            ("Hat", () => me.SetHat(HatName.Hat)),
            ("HatPlaceholder1", () => me.SetHat(HatName.HatPlaceholder1)),
            ("HatPlaceholder2", () => me.SetHat(HatName.HatPlaceholder2)));
        DrawButtonRow(me, clearAllStyle,
            ("HatPlaceholder3", () => me.SetHat(HatName.HatPlaceholder3)),
            ("HatPlaceholder4", () => me.SetHat(HatName.HatPlaceholder4)),
            ("HatPlaceholder5", () => me.SetHat(HatName.HatPlaceholder5)));
        DrawButtonRow(me, clearAllStyle, ("None", () => me.SetHat(HatName.None)));

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Choker (Accessory)", EditorStyles.boldLabel);
        DrawButtonRow(me, clearAllStyle,
            ("Choker", () => me.SetChoker(ChokerAccessoryName.Choker)),
            ("WhiteLaceChoker", () => me.SetChoker(ChokerAccessoryName.WhiteLaceChoker)),
            ("BlackLaceChoker", () => me.SetChoker(ChokerAccessoryName.BlackLaceChoker)));
        DrawButtonRow(me, clearAllStyle,
            ("JezebelleChoker", () => me.SetChoker(ChokerAccessoryName.JezebelleChoker)),
            ("ChokerPlaceholder4", () => me.SetChoker(ChokerAccessoryName.ChokerPlaceholder4)),
            ("ChokerPlaceholder5", () => me.SetChoker(ChokerAccessoryName.ChokerPlaceholder5)));
        DrawButtonRow(me, clearAllStyle, ("None", () => me.SetChoker(ChokerAccessoryName.None)));

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Vice", EditorStyles.boldLabel);
        DrawButtonRow(me, clearAllStyle,
            ("Cigarette", () => me.SetVice(ViceName.Cigarette)),
            ("VicePlaceholder1", () => me.SetVice(ViceName.VicePlaceholder1)),
            ("VicePlaceholder2", () => me.SetVice(ViceName.VicePlaceholder2)));
        DrawButtonRow(me, clearAllStyle,
            ("VicePlaceholder3", () => me.SetVice(ViceName.VicePlaceholder3)),
            ("VicePlaceholder4", () => me.SetVice(ViceName.VicePlaceholder4)),
            ("VicePlaceholder5", () => me.SetVice(ViceName.VicePlaceholder5)));
        DrawButtonRow(me, clearAllStyle, ("None", () => me.SetVice(ViceName.None)));

        EditorGUILayout.Space();
        GUI.backgroundColor = new Color(0.9f, 0.8f, 0.5f);

        EditorGUILayout.LabelField("Shoes", EditorStyles.boldLabel);
        DrawButtonRow(me, clearAllStyle,
            ("WorkFlats", () => me.SetShoes(ShoesName.WorkFlats)),
            ("SilentShoes", () => me.SetShoes(ShoesName.SilentShoes)),
            ("Sandals", () => me.SetShoes(ShoesName.Sandals)));
        DrawButtonRow(me, clearAllStyle,
            ("Boots", () => me.SetShoes(ShoesName.Boots)),
            ("WhiteFlats", () => me.SetShoes(ShoesName.WhiteFlats)));
        DrawButtonRow(me, clearAllStyle,
            ("ShittyTrainers", () => me.SetShoes(ShoesName.ShittyTrainers)),
            ("FMB", () => me.SetShoes(ShoesName.FMB)));
        DrawButtonRow(me, clearAllStyle,
            ("BlackBowFlats", () => me.SetShoes(ShoesName.BlackBowFlats)),
            ("WhiteBowFlats", () => me.SetShoes(ShoesName.WhiteBowFlats)));
        DrawButtonRow(me, clearAllStyle,
            ("BlackBoots", () => me.SetShoes(ShoesName.BlackBoots)),
            ("BlackFMB", () => me.SetShoes(ShoesName.BlackFMB)));
        DrawButtonRow(me, clearAllStyle,
            ("PrimAndProper", () => me.SetShoes(ShoesName.PrimAndProper)),
            ("PinkBowFlats", () => me.SetShoes(ShoesName.PinkBowFlats)));
        DrawButtonRow(me, clearAllStyle,
            ("WhiteFMB", () => me.SetShoes(ShoesName.WhiteFMB)),
            ("RedFMB", () => me.SetShoes(ShoesName.RedFMB)));
        DrawButtonRow(me, clearAllStyle,
            ("Heels", () => me.SetShoes(ShoesName.Heels)));
        DrawButtonRow(me, clearAllStyle,
            ("StraplessHeelsBlack", () => me.SetShoes(ShoesName.StraplessHeelsBlack)),
            ("StraplessHeelsRed", () => me.SetShoes(ShoesName.StraplessHeelsRed)));
        DrawButtonRow(me, clearAllStyle,
            ("StraplessHeelsPink", () => me.SetShoes(ShoesName.StraplessHeelsPink)),
            ("StraplessHeelsSilver", () => me.SetShoes(ShoesName.StraplessHeelsSilver)));
        DrawButtonRow(me, clearAllStyle,
            ("WhiteBalletShoes", () => me.SetShoes(ShoesName.WhiteBalletShoes)));
        DrawButtonRow(me, clearAllStyle, ("None", () => me.SetShoes(ShoesName.None)));

        
        EditorGUILayout.Space();
        GUI.backgroundColor = new Color(0.8f, 0.7f, 0.9f);

        EditorGUILayout.LabelField("Necklace", EditorStyles.boldLabel);
        DrawButtonRow(me, clearAllStyle,
            ("Papilio", () => me.SetNecklace(NecklaceName.Butterfly)),
            ("Pearls", () => me.SetNecklace(NecklaceName.Pearls)),
            ("Cross", () => me.SetNecklace(NecklaceName.Cross)));
        DrawButtonRow(me, clearAllStyle,
            ("Heart", () => me.SetNecklace(NecklaceName.Heart)),
            ("AngelNecklace", () => me.SetNecklace(NecklaceName.AngelNecklace)));
        DrawButtonRow(me, clearAllStyle,
            ("CasualChoker", () => me.SetNecklace(NecklaceName.CasualChoker)),
            ("Star", () => me.SetNecklace(NecklaceName.Star)));
        DrawButtonRow(me, clearAllStyle,
            ("Ankh", () => me.SetNecklace(NecklaceName.Ankh)),
            ("CelticKnot", () => me.SetNecklace(NecklaceName.CelticKnot)));
        DrawButtonRow(me, clearAllStyle,
            ("Cherries", () => me.SetNecklace(NecklaceName.Cherries)),
            ("Love", () => me.SetNecklace(NecklaceName.Love)));
        DrawButtonRow(me, clearAllStyle,
            ("None", () => me.SetNecklace(NecklaceName.None)));
        
        
        EditorGUILayout.Space();
        GUI.backgroundColor = new Color(0.7f, 0.85f, 0.95f);

        EditorGUILayout.LabelField("Glasses", EditorStyles.boldLabel);
        DrawButtonRow(me, clearAllStyle,
            ("Professional", () => me.SetGlasses(GlassesName.Professional)),
            ("ProfessionalGlassesOnHead", () => me.SetGlasses(GlassesName.ProfessionalGlassesOnHead)));
        DrawButtonRow(me, clearAllStyle,
            ("GlaPlaceholder2", () => me.SetGlasses(GlassesName.GlaPlaceholder2)),
            ("GlaPlaceholder3", () => me.SetGlasses(GlassesName.GlaPlaceholder3)));
        DrawButtonRow(me, clearAllStyle,
            ("GlaPlaceholder4", () => me.SetGlasses(GlassesName.GlaPlaceholder4)),
            ("None", () => me.SetGlasses(GlassesName.None)));

        EditorGUILayout.Space();
        GUI.backgroundColor = new Color(0.6f, 0.75f, 0.6f);

        EditorGUILayout.LabelField("Body", EditorStyles.boldLabel);
        DrawButtonRow(me, clearAllStyle,
            ("Normal", () => me.SetBody(NoraBodies.Normal)),
            ("Sun", () => me.SetBody(NoraBodies.Sun)),
            ("Papilio", () => me.SetBody(NoraBodies.Papilio)));
        DrawButtonRow(me, clearAllStyle,
            ("Cloud", () => me.SetBody(NoraBodies.Cloud)),
            ("Lightning", () => me.SetBody(NoraBodies.Lightning)));
        DrawButtonRow(me, clearAllStyle,
            ("Indian", () => me.SetBody(NoraBodies.Indian)),
            ("IndianHeels", () => me.SetBody(NoraBodies.IndianHeels)),
            ("Asian", () => me.SetBody(NoraBodies.Asian)));
        DrawButtonRow(me, clearAllStyle,
            ("AsianHeels", () => me.SetBody(NoraBodies.AsianHeels)),
            ("Hispanic", () => me.SetBody(NoraBodies.Hispanic)),
            ("HispanicHeels", () => me.SetBody(NoraBodies.HispanicHeels)));
        DrawButtonRow(me, clearAllStyle,
            ("Black", () => me.SetBody(NoraBodies.Black)),
            ("BlackHeels", () => me.SetBody(NoraBodies.BlackHeels)),
            ("Pale", () => me.SetBody(NoraBodies.Pale)),
            ("PaleHeels", () => me.SetBody(NoraBodies.PaleHeels)));
        DrawButtonRow(me, clearAllStyle,
            ("PapilioBodyForHeels", () => me.SetBody(NoraBodies.PapilioBodyForHeels)),
            ("DemonBody", () => me.SetBody(NoraBodies.DemonBody)),
            ("DemonBodyForHeels", () => me.SetBody(NoraBodies.DemonBodyForHeels)));
        DrawButtonRow(me, clearAllStyle,
            ("SerpientBody", () => me.SetBody(NoraBodies.SerpientBody)),
            ("SerpientBodyHeels", () => me.SetBody(NoraBodies.SerpientBodyHeels)),
            ("SilicantBody", () => me.SetBody(NoraBodies.SilicantBody)));
        DrawButtonRow(me, clearAllStyle,
            ("SilicantBodyForHeels", () => me.SetBody(NoraBodies.SilicantBodyForHeels)),
            ("BodPlaceholder8", () => me.SetBody(NoraBodies.BodPlaceholder8)),
            ("BodPlaceholder9", () => me.SetBody(NoraBodies.BodPlaceholder9)));
        DrawButtonRow(me, clearAllStyle,
            ("PapilioBodyForHeels0", () => me.SetBody(NoraBodies.PapilioBodyForHeels0)));
        DrawButtonRow(me, clearAllStyle,
            ("BodyForHighHeels", () => me.SetBody(NoraBodies.BodyForHighHeels)));

        EditorGUILayout.Space();
        GUI.backgroundColor = new Color(0.6f, 0.8f, 0.85f);

        EditorGUILayout.LabelField("Eyes", EditorStyles.boldLabel);
        DrawButtonRow(me, clearAllStyle,
            ("Default", () => me.SetEyes(Eyes.Default)),
            ("Sun", () => me.SetEyes(Eyes.Sun)),
            ("Lightning", () => me.SetEyes(Eyes.Lightning)));
        DrawButtonRow(me, clearAllStyle,
            ("Papilio", () => me.SetEyes(Eyes.Papilio)),
            ("Cloud", () => me.SetEyes(Eyes.Cloud)),
            ("Invisible", () => me.SetEyes(Eyes.Invisible)));
        DrawButtonRow(me, clearAllStyle,
            ("DemonEyes", () => me.SetEyes(Eyes.DemonEyes)),
            ("SerpientEyes", () => me.SetEyes(Eyes.SerpientEyes)));
        DrawButtonRow(me, clearAllStyle,
            ("SilicantEyes", () => me.SetEyes(Eyes.SilicantEyes)),
            ("EyPlaceholder4", () => me.SetEyes(Eyes.EyPlaceholder4)));
        
        EditorGUILayout.Space();
        GUI.backgroundColor = new Color(0.6f, 0.9f, 0.6f);

        EditorGUILayout.LabelField("Hair", EditorStyles.boldLabel);
        DrawButtonRow(me, clearAllStyle,
            ("Default Hair", () => me.SetHair(HairName.LongBrownHair)),
            ("Work Hair", () => me.SetHair(HairName.WorkHair)),
            ("Work Hair Two", () => me.SetHair(HairName.WorkHairTwo)));
        DrawButtonRow(me, clearAllStyle,
            ("Casual Hair", () => me.SetHair(HairName.CasualHair)),
            ("Pyjama Hair", () => me.SetHair(HairName.PyjamaHair)),
            ("Dating Hair", () => me.SetHair(HairName.DatingHair)));
        DrawButtonRow(me, clearAllStyle,
            ("Dating Hair Two", () => me.SetHair(HairName.PapilioHair)),
            ("Out Hair", () => me.SetHair(HairName.OutHair)),
            ("Homeless Hair", () => me.SetHair(HairName.HomelessHair)));
        DrawButtonRow(me, clearAllStyle,
            ("Twin Tails Hair", () => me.SetHair(HairName.TwinTailsHair)),
            ("Up Hair", () => me.SetHair(HairName.UpHair)));
        DrawButtonRow(me, clearAllStyle,
            ("Updo", () => me.SetHair(HairName.UpDo)));
        DrawButtonRow(me, clearAllStyle,
            ("SunHair", () => me.SetHair(HairName.SunHair)),
            ("HeartHair", () => me.SetHair(HairName.HeartHair)));
        DrawButtonRow(me, clearAllStyle,
            ("CloudHair", () => me.SetHair(HairName.CloudHair)),
            ("AngelHair", () => me.SetHair(HairName.AngelHair)));
        DrawButtonRow(me, clearAllStyle,
            ("GingerHair", () => me.SetHair(HairName.GingerHair)),
            ("GingerTwinTails", () => me.SetHair(HairName.GingerTwinTails)));
        DrawButtonRow(me, clearAllStyle,
            ("BlondeTwinTails", () => me.SetHair(HairName.BlondeTwinTails)),
            ("DagnyHair", () => me.SetHair(HairName.DagnyHair)));
        DrawButtonRow(me, clearAllStyle,
            ("BlondeHair", () => me.SetHair(HairName.BlondeHair)),
            ("AsymmetricalHair", () => me.SetHair(HairName.AsymmetricalHair)));
        DrawButtonRow(me, clearAllStyle,
            ("BitchyBob", () => me.SetHair(HairName.BitchyBob)),
            ("LongPlaittedHair", () => me.SetHair(HairName.LongPlaittedHair)),
            ("SweetBob", () => me.SetHair(HairName.SweetBob)));
        DrawButtonRow(me, clearAllStyle,
            ("DemonHair", () => me.SetHair(HairName.DemonHair)),
            ("SerpientHair", () => me.SetHair(HairName.SerpientHair)),
            ("SilicantHair", () => me.SetHair(HairName.SilicantHair)));
        DrawButtonRow(me, clearAllStyle,
            ("HaPlaceholder7", () => me.SetHair(HairName.HaPlaceholder7)),
            ("HaPlaceholder8", () => me.SetHair(HairName.HaPlaceholder8)),
            ("HaPlaceholder9", () => me.SetHair(HairName.HaPlaceholder9)));
        DrawButtonRow(me, clearAllStyle,
            ("ShortMessyHair", () => me.SetHair(HairName.ShortMessyHair)));

        EditorGUILayout.Space();
        GUI.backgroundColor = Color.white;

        EditorGUILayout.LabelField("Random Outfits", EditorStyles.boldLabel);
        DrawOutfitActionButtonRow(me, clearAllStyle, ("Random Work", () => me.SetRandomOutfitOfType(OutfitType.Work)), ("Random Main", () => me.SetRandomOutfitOfType(OutfitType.Main)));
        DrawOutfitActionButtonRow(me, clearAllStyle, ("Random Night Out", () => me.SetRandomOutfitOfType(OutfitType.NightOut)), ("Random Pyjamas", () => me.SetRandomOutfitOfType(OutfitType.Pyjamas)));
        DrawOutfitActionButtonRow(me, clearAllStyle, ("Random Storyline", () => me.SetRandomOutfitOfType(OutfitType.Storyline)), ("Random Undergarments", () => me.SetRandomOutfitOfType(OutfitType.Undergarments)));
        DrawOutfitActionButtonRow(me, clearAllStyle, ("Random Special Outfit", () => me.SetRandomOutfitOfType(OutfitType.Special)));
        DrawOutfitActionButtonRow(me, clearAllStyle, ("Pick Random Band A", () => me.SetRandomOutfitOfBand(OutfitBand.A)), ("Pick Random Band B", () => me.SetRandomOutfitOfBand(OutfitBand.B)), ("Pick Random Band C", () => me.SetRandomOutfitOfBand(OutfitBand.C)), ("Pick Random Band D", () => me.SetRandomOutfitOfBand(OutfitBand.D)));
        DrawOutfitActionButtonRow(me, clearAllStyle, ("Pick Random Band E", () => me.SetRandomOutfitOfBand(OutfitBand.E)), ("Pick Random Band F", () => me.SetRandomOutfitOfBand(OutfitBand.F)), ("Pick Random Band G", () => me.SetRandomOutfitOfBand(OutfitBand.G)), ("Pick Random Band H", () => me.SetRandomOutfitOfBand(OutfitBand.H)));
        DrawOutfitActionButtonRow(me, clearAllStyle, ("Pick Random Deleted", () => me.SetRandomDeletedOutfit()));
        
        
        EditorGUILayout.EndVertical();
        DrawDefaultInspector();
    }

    private void DrawUsageStats(NorasWardrobe me, GUIStyle statStyle)
    {
        GUIStyle foldoutStyle = new GUIStyle(EditorStyles.foldout)
        {
            fontStyle = FontStyle.Bold,
            fontSize = 14
        };
        foldoutStyle.normal.textColor = Color.white;
        foldoutStyle.onNormal.textColor = Color.white;
        foldoutStyle.focused.textColor = Color.white;
        foldoutStyle.onFocused.textColor = Color.white;
        foldoutStyle.active.textColor = Color.white;
        foldoutStyle.onActive.textColor = Color.white;

        GUIStyle wrapStyle = new GUIStyle(statStyle) { wordWrap = true };

        _usageStatsFoldout = EditorGUILayout.Foldout(_usageStatsFoldout, "Item Usage Stats", true, foldoutStyle);
        if (!_usageStatsFoldout) { return; }

        _usageIncludeDeleted = EditorGUILayout.ToggleLeft("Include outfits of type Deleted", _usageIncludeDeleted, wrapStyle);

        List<Outfit> outfits = (me.Outfits ?? new List<Outfit>())
            .Where(o => o != null && o.thisOutfit != OutfitName.None && (_usageIncludeDeleted || o.outfitType != OutfitType.Deleted))
            .ToList();

        EditorGUILayout.LabelField($"Counting {outfits.Count} outfits", wrapStyle);

        DrawUsageCategory("Hair", outfits, o => o.Hair, foldoutStyle, wrapStyle);
        DrawUsageCategory("Body", outfits, o => o.Body, foldoutStyle, wrapStyle);
        DrawUsageCategory("Glasses", outfits, o => o.Glasses, foldoutStyle, wrapStyle);
        DrawUsageCategory("Shoes", outfits, o => o.Shoes, foldoutStyle, wrapStyle);
        DrawUsageCategory("Necklace", outfits, o => o.Necklace, foldoutStyle, wrapStyle);
        DrawUsageCategory("Eyes", outfits, o => o.Eyes, foldoutStyle, wrapStyle);
        DrawUsageCategory("Hat", outfits, o => o.Hat, foldoutStyle, wrapStyle);
        DrawUsageCategory("Wings", outfits, o => o.Wings, foldoutStyle, wrapStyle);
        DrawUsageCategory("Apron", outfits, o => o.Apron, foldoutStyle, wrapStyle);
        DrawUsageCategory("Choker", outfits, o => o.Choker, foldoutStyle, wrapStyle);
        DrawUsageCategory("Vice", outfits, o => o.Vice, foldoutStyle, wrapStyle);

        DrawUnusedItems(outfits, foldoutStyle, wrapStyle);
    }

    private void DrawUnusedItems(List<Outfit> outfits, GUIStyle foldoutStyle, GUIStyle statStyle)
    {
        _usageFoldouts.TryGetValue("Unused", out bool open);
        open = EditorGUILayout.Foldout(open, "Unused", true, foldoutStyle);
        _usageFoldouts["Unused"] = open;
        if (!open) { return; }

        EditorGUI.indentLevel++;

        DrawUnusedLine("Hair", GetUnusedNames(outfits, o => o.Hair), statStyle);
        DrawUnusedLine("Body", GetUnusedNames(outfits, o => o.Body), statStyle);
        DrawUnusedLine("Glasses", GetUnusedNames(outfits, o => o.Glasses), statStyle);
        DrawUnusedLine("Shoes", GetUnusedNames(outfits, o => o.Shoes), statStyle);
        DrawUnusedLine("Necklace", GetUnusedNames(outfits, o => o.Necklace), statStyle);
        DrawUnusedLine("Eyes", GetUnusedNames(outfits, o => o.Eyes), statStyle);
        DrawUnusedLine("Hat", GetUnusedNames(outfits, o => o.Hat), statStyle);
        DrawUnusedLine("Wings", GetUnusedNames(outfits, o => o.Wings), statStyle);
        DrawUnusedLine("Apron", GetUnusedNames(outfits, o => o.Apron), statStyle);
        DrawUnusedLine("Choker", GetUnusedNames(outfits, o => o.Choker), statStyle);
        DrawUnusedLine("Vice", GetUnusedNames(outfits, o => o.Vice), statStyle);

        EditorGUI.indentLevel--;
    }

    private static List<string> GetUnusedNames<T>(List<Outfit> outfits, Func<Outfit, T> selector) where T : struct
    {
        HashSet<T> used = new HashSet<T>(outfits.Select(selector));

        return System.Enum.GetValues(typeof(T)).Cast<T>()
            .Where(v => v.ToString() != "None" && !used.Contains(v))
            .Select(v => v.ToString())
            .ToList();
    }

    private static void DrawUnusedLine(string category, List<string> names, GUIStyle statStyle)
    {
        if (names.Count == 0)
        {
            EditorGUILayout.LabelField($"{category}: all items used", statStyle);
            return;
        }

        EditorGUILayout.LabelField($"{category} ({names.Count} unused): {string.Join(", ", names)}", statStyle);
    }

    private void DrawUsageCategory<T>(string title, List<Outfit> outfits, Func<Outfit, T> selector, GUIStyle foldoutStyle, GUIStyle statStyle) where T : struct
    {
        _usageFoldouts.TryGetValue(title, out bool open);
        open = EditorGUILayout.Foldout(open, title, true, foldoutStyle);
        _usageFoldouts[title] = open;
        if (!open) { return; }

        Dictionary<T, List<Outfit>> groups = outfits.GroupBy(selector).ToDictionary(g => g.Key, g => g.ToList());

        List<T> values = System.Enum.GetValues(typeof(T)).Cast<T>()
            .Where(v => v.ToString() != "None")
            .OrderByDescending(v => groups.ContainsKey(v) ? groups[v].Count : 0)
            .ThenBy(v => v.ToString())
            .ToList();

        OutfitBand[] bands = (OutfitBand[])System.Enum.GetValues(typeof(OutfitBand));
        OutfitType[] types = (OutfitType[])System.Enum.GetValues(typeof(OutfitType));

        EditorGUI.indentLevel++;

        foreach (T value in values)
        {
            List<Outfit> users;
            if (!groups.TryGetValue(value, out users)) { users = new List<Outfit>(); }

            string itemKey = title + "/" + value;
            string itemLabel = users.Count == 0
                ? $"{value}: unused"
                : $"{value}: {users.Count}";

            if (users.Count == 0)
            {
                EditorGUILayout.LabelField(itemLabel, statStyle);
                continue;
            }

            _usageFoldouts.TryGetValue(itemKey, out bool itemOpen);
            itemOpen = EditorGUILayout.Foldout(itemOpen, itemLabel, true, foldoutStyle);
            _usageFoldouts[itemKey] = itemOpen;
            if (!itemOpen) { continue; }

            EditorGUI.indentLevel++;

            string bandsKey = itemKey + "/Bands";
            _usageFoldouts.TryGetValue(bandsKey, out bool bandsOpen);
            bandsOpen = EditorGUILayout.Foldout(bandsOpen, "Bands", true, foldoutStyle);
            _usageFoldouts[bandsKey] = bandsOpen;

            if (bandsOpen)
            {
                EditorGUI.indentLevel++;
                foreach (OutfitBand band in bands)
                {
                    int count = users.Count(u => u.outfitBand == band);
                    if (count > 0) { EditorGUILayout.LabelField($"{band}: {count}", statStyle); }
                }

                EditorGUI.indentLevel--;
            }

            string typesKey = itemKey + "/Types";
            _usageFoldouts.TryGetValue(typesKey, out bool typesOpen);
            typesOpen = EditorGUILayout.Foldout(typesOpen, "Types", true, foldoutStyle);
            _usageFoldouts[typesKey] = typesOpen;

            if (typesOpen)
            {
                EditorGUI.indentLevel++;
                foreach (OutfitType type in types)
                {
                    int count = users.Count(u => u.outfitType == type);
                    if (count > 0) { EditorGUILayout.LabelField($"{type}: {count}", statStyle); }
                }

                EditorGUI.indentLevel--;
            }

            EditorGUI.indentLevel--;
        }

        EditorGUI.indentLevel--;
    }

    private void DrawOutfitSearch(NorasWardrobe me, GUIStyle titleStyle, GUIStyle labelStyle)
    {
        EditorGUILayout.BeginVertical();

        EditorGUILayout.LabelField("Search Outfits", titleStyle);

        var searchFieldStyle = new GUIStyle(EditorStyles.textField)
        {
            fontSize = 18,
            alignment = TextAnchor.MiddleLeft
        };

        _outfitSearchText = EditorGUILayout.TextField(_outfitSearchText, searchFieldStyle, GUILayout.Height(ButtonHeight));
        
        
        if (!string.IsNullOrEmpty(_outfitSearchText))
        {
            string query = _outfitSearchText.ToLowerInvariant().Trim();

            OutfitBand? bandQuery = null;

            if (query.StartsWith("band") && query.Substring(4).Trim().Length == 1)
            {
                string bandLetter = query.Substring(4).Trim();

                foreach (OutfitBand candidate in System.Enum.GetValues(typeof(OutfitBand)))
                {
                    if (candidate.ToString().ToLowerInvariant() == bandLetter) { bandQuery = candidate; }
                }
            }

            List<OutfitName> matches;

            if (bandQuery.HasValue)
            {
                matches = (me.Outfits ?? new List<Outfit>())
                    .Where(o => o != null && o.thisOutfit != OutfitName.None && o.outfitBand == bandQuery.Value)
                    .Select(o => o.thisOutfit)
                    .Distinct()
                    .ToList();
            }
            else
            {
                bool queryIsNumeric = int.TryParse(query, out int numericQuery);

                matches = System.Enum.GetValues(typeof(OutfitName))
                    .Cast<OutfitName>()
                    .Where(o => o != OutfitName.None &&
                        (o.ToString().ToLowerInvariant().Contains(query) ||
                         (queryIsNumeric && (int)o == numericQuery)))
                    .ToList();
            }

            EditorGUILayout.BeginVertical(GUI.skin.box);

            if (matches.Count == 0)
            {
                EditorGUILayout.LabelField("No matches", EditorStyles.miniLabel);
            }
            else
            {
                Color previousColor = GUI.backgroundColor;
                GUI.backgroundColor = Color.cyan;

                foreach (var match in matches)
                {
                    if (GUILayout.Button($"{match} [{(int)match}]", labelStyle))
                    {
                        me.ToggleOutfit(match, true);
                        SelectOutfitAsset(me);
                        EditorUtility.SetDirty(me);
                    }
                }

                GUI.backgroundColor = previousColor;
            }

            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.EndVertical();

        if (Event.current.type == EventType.Repaint)
        {
            _searchAreaRect = GUILayoutUtility.GetLastRect();
        }

        if (!string.IsNullOrEmpty(_outfitSearchText) &&
            Event.current.type == EventType.MouseDown &&
            !_searchAreaRect.Contains(Event.current.mousePosition))
        {
            _outfitSearchText = string.Empty;
            GUI.FocusControl(null);
            Repaint();
        }
    }

    private static int CountCanSpawn(List<Outfit> outfits, OutfitType? type = null)
    {
        return outfits.Count(o => o.SpawnAs && o.outfitType != OutfitType.Deleted && (type == null || o.outfitType == type));
    }

    private static int CountByBand(List<Outfit> outfits, OutfitBand band)
    {
        return outfits.Count(o => o.outfitBand == band && o.outfitType != OutfitType.Deleted);
    }

    private static int CountTotalByBand(List<Outfit> outfits, OutfitBand band)
    {
        return outfits.Count(o => o.outfitBand == band);
    }

    private static int CountMarkedByBand(List<Outfit> outfits, OutfitBand band)
    {
        return outfits.Count(o => o.outfitBand == band && o.outfitType != OutfitType.Deleted);
    }

    private static int CountSpawnableByBand(List<Outfit> outfits, OutfitBand band)
    {
        return outfits.Count(o => o.outfitBand == band && o.SpawnAs && o.outfitType != OutfitType.Deleted && o.outfitType != OutfitType.Deleted);
    }

    private static int CountMarkedForDeletion(List<Outfit> outfits)
    {
        return outfits.Count(o => o.outfitType == OutfitType.Deleted);
    }

    private void DrawOutfitStats(NorasWardrobe me, GUIStyle boxStyle, GUIStyle titleStyle, GUIStyle statStyle, GUIStyle buttonStyle)
    {
        var outfits = (me.Outfits ?? new List<Outfit>()).Where(o => o != null && o.thisOutfit != OutfitName.None).ToList();

        int canSpawnCount = CountCanSpawn(outfits);
        int markedForDeletionCount = CountMarkedForDeletion(outfits);
        
        
        EditorGUILayout.BeginVertical();
        
        
        EditorGUILayout.LabelField("Number of outfits: ", titleStyle);

        EditorGUILayout.Space();
        foreach (OutfitType type in System.Enum.GetValues(typeof(OutfitType)))
        {
            int count = outfits.Count(o => o.outfitType == type);
            int canSpawn = CountCanSpawn(outfits, type);
            EditorGUILayout.LabelField($"{count} {type}, of which {(canSpawn == 0 ? "none" : $"{canSpawn}")} are spawnable.", statStyle);
        }

        EditorGUILayout.Space();
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Outfits by band:", titleStyle);
        EditorGUILayout.Space();

        foreach (OutfitBand band in System.Enum.GetValues(typeof(OutfitBand)))
        {
            int bandTotal = CountTotalByBand(outfits, band);
            int bandMarked = CountMarkedByBand(outfits, band);
            int bandSpawnable = CountSpawnableByBand(outfits, band);
            string emptyWarning = bandSpawnable == 0 ? " - EMPTY, skipped when spawning" : string.Empty;
            EditorGUILayout.LabelField($"{bandTotal - bandMarked} Outfits for Band {band} ({bandTotal} - {bandMarked} Marked for deletion), {bandSpawnable} spawnable{emptyWarning}", statStyle);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField($"{markedForDeletionCount} Outfits Marked For Deletion", statStyle);
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField($"{canSpawnCount} Can be used when spawning Nora", statStyle);
        EditorGUILayout.Space();
        EditorGUILayout.Space();
        EditorGUILayout.LabelField($"Total {outfits.Count} Outfits", statStyle);
        EditorGUILayout.LabelField($"Current Outfit ID: {me.currentOutfit}", statStyle);

        
        DrawUsageStats(me, statStyle);

        
        EditorGUILayout.Space();
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button($"Jump To Asset", buttonStyle, GUILayout.Height(ButtonHeight)))
        {
            SelectOutfitAsset(me);
        }
        if (GUILayout.Button($"Copy Outfit ID", buttonStyle, GUILayout.Height(ButtonHeight)))
        {
            EditorGUIUtility.systemCopyBuffer = me.currentOutfit.ToString();
        }
        
        
        EditorGUILayout.EndHorizontal();

        if (GUILayout.Button($"Re-Apply\n{me.currentOutfit}", buttonStyle, GUILayout.Height(42)))
        {
            me.SetMainOutfit(me.currentOutfit);
            SelectOutfitAsset(me);
        }
        
        EditorGUILayout.EndVertical();
        EditorGUILayout.Space();
    }

    private static void SelectOutfitAsset(NorasWardrobe me)
    {
        Outfit matchingOutfit = (me.Outfits ?? new List<Outfit>()).FirstOrDefault(o => o != null && o.thisOutfit == me.currentOutfit);

        if (matchingOutfit == null)
        {
            Debug.LogWarning($"NorasWardrobeEditor: No Outfit asset found matching {me.currentOutfit}.");
            return;
        }

        Selection.activeObject = matchingOutfit;
        EditorGUIUtility.PingObject(matchingOutfit);
    }

    private void DrawOutfitTypeSection(NorasWardrobe me, GUIStyle style, string sectionLabel, OutfitType type, Color color)
    {
        GUI.backgroundColor = color;
        EditorGUILayout.LabelField(sectionLabel, EditorStyles.boldLabel);

        var outfits = (me.Outfits ?? new List<Outfit>())
            .Where(o => o != null && o.outfitType == type)
            .ToList();

        if (outfits.Count == 0)
        {
            EditorGUILayout.LabelField("(No outfits assigned)", EditorStyles.miniLabel);
            return;
        }

        for (int i = 0; i < outfits.Count; i += DefaultColumns)
        {
            var rowOutfits = outfits.Skip(i).Take(DefaultColumns).ToArray();
            DrawOutfitButtonRow(me, style, rowOutfits);
        }
    }

    private void DrawOutfitButtonRow(NorasWardrobe me, GUIStyle style, Outfit[] outfits)
    {
        if (outfits == null || outfits.Length == 0) { return; }

        float slotWidth = GetButtonWidth(outfits.Length);

        EditorGUILayout.BeginHorizontal();
        foreach (var outfit in outfits)
        {
            string label = string.IsNullOrEmpty(outfit.outfitTitle) ? outfit.thisOutfit.ToString() : outfit.outfitTitle;
            OutfitName outfitName = outfit.thisOutfit;

            if (me.PreviewEnabled && _pendingPreviewOutfit.HasValue && _pendingPreviewOutfit.Value == outfitName)
            {
                float halfWidth = (slotWidth - ButtonSpacing) / 2f;

                if (GUILayout.Button("Apply", style, GUILayout.Height(ButtonHeight), GUILayout.Width(halfWidth)))
                {
                    me.ApplyPreviewOutfit(outfitName);
                    _pendingPreviewOutfit = null;
                    SelectOutfitAsset(me);
                    EditorUtility.SetDirty(me);
                }
                if (GUILayout.Button("Cancel", style, GUILayout.Height(ButtonHeight), GUILayout.Width(halfWidth)))
                {
                    me.CancelPreviewOutfit();
                    _pendingPreviewOutfit = null;
                    EditorUtility.SetDirty(me);
                }
            }
            else
            {
                if (GUILayout.Button(label, style, GUILayout.Height(ButtonHeight), GUILayout.Width(slotWidth)))
                {
                    if (me.PreviewEnabled)
                    {
                        me.SetMainOutfitPreview(outfitName);
                        _pendingPreviewOutfit = outfitName;
                    }
                    else
                    {
                        me.ToggleOutfit(outfitName);
                        SelectOutfitAsset(me);
                    }
                    EditorUtility.SetDirty(me);
                }
            }
        }
        EditorGUILayout.EndHorizontal();
    }

    private static float GetButtonWidth(int columnCount)
    {
        float totalWidth = EditorGUIUtility.currentViewWidth - SideMargin;
        float totalSpacing = ButtonSpacing * (columnCount - 1);
        return (totalWidth - totalSpacing) / columnCount;
    }

    private static void DrawOutfitActionButtonRow(NorasWardrobe me, GUIStyle style, params (string Label, System.Action OnClick)[] buttons)
    {
        if (buttons == null || buttons.Length == 0) { return; }

        float buttonWidth = GetButtonWidth(buttons.Length);

        EditorGUILayout.BeginHorizontal();
        foreach (var button in buttons)
        {
            if (GUILayout.Button(button.Label, style, GUILayout.Height(ButtonHeight), GUILayout.Width(buttonWidth)))
            {
                button.OnClick();
                SelectOutfitAsset(me);
                EditorUtility.SetDirty(me);
            }
        }
        EditorGUILayout.EndHorizontal();
    }

    private static void DrawButtonRow(NorasWardrobe me, GUIStyle style, params (string Label, System.Action OnClick)[] buttons)
    {
        if (buttons == null || buttons.Length == 0) { return; }

        float buttonWidth = GetButtonWidth(buttons.Length);

        EditorGUILayout.BeginHorizontal();
        foreach (var button in buttons)
        {
            if (GUILayout.Button(button.Label, style, GUILayout.Height(ButtonHeight), GUILayout.Width(buttonWidth)))
            {
                button.OnClick();
                EditorUtility.SetDirty(me);
            }
        }
        EditorGUILayout.EndHorizontal();
    }
}
#endif

public enum HairName
{
    LongBrownHair,
    WorkHair,
    WorkHairTwo,
    CasualHair,
    PyjamaHair,
    DatingHair,
    PapilioHair,
    OutHair,
    HomelessHair,
    TwinTailsHair,
    UpHair,
    UpDo,
    SunHair,
    HeartHair,
    CloudHair,
    AngelHair,
    BlondeHair,
    GingerHair,
    GingerTwinTails,
    BlondeTwinTails,
    DagnyHair,
    AsymmetricalHair,
    ShortMessyHair,
    BitchyBob,
    LongPlaittedHair,
    SweetBob,
    DemonHair,
    SerpientHair,
    SilicantHair,
    HaPlaceholder7,
    HaPlaceholder8,
    HaPlaceholder9
}


public enum ShoesName
{
    WorkFlats,
    SilentShoes,
    Sandals,
    Boots,
    WhiteFlats,
    ShittyTrainers,
    FMB,
    BlackBowFlats,
    WhiteBowFlats,
    BlackBoots,
    BlackFMB,
    PrimAndProper,
    PinkBowFlats,
    WhiteFMB,
    RedFMB,
    Heels,
    StraplessHeelsBlack,
    StraplessHeelsRed,
    StraplessHeelsPink,
    StraplessHeelsSilver,
    WhiteBalletShoes,
    None
}

public enum NecklaceName
{
    None,
    Butterfly,
    Pearls,
    Cross,
    Heart,
    AngelNecklace,
    CasualChoker,
    Star,
    Ankh,
    CelticKnot,
    Cherries,
    Love
}

public enum GlassesName
{
    None,
    Professional,
    ProfessionalGlassesOnHead,
    GlaPlaceholder2,
    GlaPlaceholder3,
    GlaPlaceholder4
}

public enum NoraBodies
{
    Normal,
    Sun,
    Papilio,
    Cloud,
    Lightning,
    Indian,
    IndianHeels,
    Asian,
    AsianHeels,
    Hispanic,
    HispanicHeels,
    Black,
    BlackHeels,
    Pale,
    BodyForHighHeels,
    PaleHeels,
    PapilioBodyForHeels,
    DemonBody,
    DemonBodyForHeels,
    SerpientBody,
    SerpientBodyHeels,
    SilicantBody,
    SilicantBodyForHeels,
    BodPlaceholder8,
    BodPlaceholder9,
    PapilioBodyForHeels0
}

public enum Eyes
{
    Default,
    Sun,
    Lightning,
    Papilio,
    Cloud,
    Invisible,
    DemonEyes,
    SerpientEyes,
    SilicantEyes,
    EyPlaceholder4
}

public enum WingsName
{
    None,
    Papilio,
    AngelWings,
    WingPlaceholder2,
    WingPlaceholder3,
    WingPlaceholder4,
    WingPlaceholder5
}

public enum ApronName
{
    None,
    Apron,
    ApronPlaceholder1,
    ApronPlaceholder2,
    ApronPlaceholder3,
    ApronPlaceholder4,
    ApronPlaceholder5
}

public enum HatName
{
    None,
    Hat,
    HatPlaceholder1,
    HatPlaceholder2,
    HatPlaceholder3,
    HatPlaceholder4,
    HatPlaceholder5
}

public enum ChokerAccessoryName
{
    None,
    Choker,
    WhiteLaceChoker,
    BlackLaceChoker,
    JezebelleChoker,
    ChokerPlaceholder4,
    ChokerPlaceholder5
}

public enum ViceName
{
    None,
    Cigarette,
    VicePlaceholder1,
    VicePlaceholder2,
    VicePlaceholder3,
    VicePlaceholder4,
    VicePlaceholder5
}

public enum OutfitBand
{
    A,
    B,
    C,
    D,
    E,
    F,
    G,
    H,
    Unbanded
}

public enum OutfitType
{
    Work,
    Main,
    Pyjamas,
    NightOut,
    Special,
    Storyline,
    Undergarments,
    Deleted
}

public enum OutfitName
{
    None,
    Work,
    WorkTwo,
    WorkThree,
    WorkFour,
    WorkSuitThree,
    Casual,
    Fitness,
    Pyjamas,
    Housecoat,
    Nightie,
    RisqueNightie,
    Rinoa,
    StraplessTopWithCardiAndSkirt,
    Domme,
    HalterSkirter,
    GreyCheckHalterDress,
    SweaterAndSkirt,
    TurtleneckAndSkirt,
    CheckTopAndJeans,
    KnottedBlousseAndSkirt,
    RuffleBlousseAndSkirt,
    LooseTopAndLongSkirt,
    TurtleneckAndMediumSkirt,
    WoolenJumper,
    Edea,
    DitzyDress,
    LittleBlackDress,
    WorkPantSuit,
    Casual3,
    StraplessRuffleDress,
    CheckBodySuit,
    ElegantDress,
    NightOutRuffle,
    Wedding,
    Funeral,
    Homelessness,
    Lingerie,
    ShortsAndTights,
    CleanBandit,
    ChurchDress,
    Fae,
    Undergarments,
    StealthSuit,
    Conservative,
    ButtonDress,
    Traditional,
    WoolyAndJeans,
    KnottedAndShorts,
    Modest,
    StrappyTopAndSkirt,
    Shortie,
    TopWithSkirt,
    WoolyModesty,
    FrootCardiganTop,
    CasualShortDress,
    StrappyTopAndShorts,
    WorkCardiAndSkirt,
    LeatherTube,
    CasualTeeAndPants,
    BlazerAndSkirt,
    StrappyDress,
    HalterDressAndTights,
    ShortSleeveDress,
    CropTopAndSkirt,
    StraplessAndPants,
    TurtleneckAndPants,
    FloatyTopAndSkirt,
    TubeDressAndTights,
    TankTopAndSkirt,
    StraplessCardiAndSkirt,
    FitnessAerobics,
    StringyTopAndSkirt,
    Nothinatall,
    DuckTeeAndSkirt,
    StrappyTopAndPants,
    StraplessTopAndSkirt,
    ThirdDate,
    CasualTopAndPants,
    TwilightDress,
    AllInOne,
    ModestCardiAndSkirt,
    CasualTopAndSkirt,
    SkimpyTopAndShorts,
    MinidressWithSleeves,
    JezebelleDress,
    AltWork,
    FlutedDressAndTights,
    RockDress,
    ShortsAndTeeShirt,
    SkimpyTopAndMidSkirt,
    RevealingDress,
    FloatyDress,
    LowTopLongSkirt,
    WoolyAndSkirt,
    DressOverLeggings,
    FreeSpiritDress,
    SummerDress,
    SkimpyTopAndSkirt,
    TightTeeAndPants,
    CasualSuit,
    BlousseAndSkirt,
    OffShoulderTopAndSkirt,
    LowBlousseAndSkirt,
    TankTopAndShorts,
    WoolyModestyTwo,
    SweaterAndSkirtTwo,
    CorruptedStrappyDress,
    TurtleneckAndSkirtAlt,
    TankTopAndSkirtAlt,
    LooseBlousseAndSkirt,
    SheerRuffleDress,
    LongStrappyDress,
    CasualTopAndLongSkirt,
    TubeDressAndCardi,
    RuffleBlousseAndPants,
    TankTopAndModestSkirt,
    StrappyTopAndFloatySkirt,
    ShortDressCardiAndTights,
    CutOutDress,
    BlousseAndPants,
    FloatyTopAndTinySkirt,
    HeartDress,
    TinyShinyDress,
    WavyDress,
    RuffleTopAndSkirt,
    RuffleTopWithPants,
    RuffleTopWithMaxiSkirt,
    Microdress,
    ExtremeRuffleDress,
    WorkRuffleAndSkirt,
    WavyDressAndTights,
    CompactDress,
    LightJacketAndPants,
    BlousseAndLongSkirt,
    CasualOveralls,
    BusinessDress,
    CasualTopAndPantsAlt,
    LooseTopAndTinySkirt,
    StrappyTopAndFloatySkirtTwo,
    Romper,
    SplitDress,
    LeopardSuit,
    Traditionalt,
    TiedTopAndSkirt,
    FloatyBlousseAndSkirt,
    TightLittleDress,
    TightCropTopAndSkirt,
    FlirtyDress,
    NewTraditionDress,
    FrilledDress,
    SleevelessBlousseAndSkirt,
    PVCSuit,
    WavyTopAndSkirt,
    ModestShortSleevedDress,
    FloatyBlousseAndCutoffs,
    PartyDress,
    ConservativeDressAndCardi,
    FittedDress,
    PrincessDress,
    StraplessWithTights,
    FloatyBlousseAndLongSkirt,
    StraplessTopAndFlares,
    Gothica,
    StrappyTopAndTrousers,
    StylishSuit,
    ModestEveningDress,
    ConservativeEveningDress,
    FrilledSkirtAndTop,
    BridesmaidDress,
    LiberalDress,
    ShareholderMeetingDress,
    RuffleCollarTopAndSkirt,
    RuffleCollarDress,
    LowRuffleAndSkirt,
    CroppedShirtAndSkirt,
    CroptopSkirtAndCardi,
    TightDress,
    TeardropDress,
    CroppedDressAndTights,
    ClingyDress,
    ClingySkirtAndTop,
    CropTopAndShorts,
    StylishJacketAndSkirt,
    KnottedCardiAndSkirt,
    JumperOverShirtAndSkirt,
    RelaxedShirtAndPants,
    RuffleTopAndRuffleSkirt,
    RipplyTopAndPants,
    LabTechnician,
    LayeredSweaterAndPants,
    ButterflyDress,
    StylishJacketAndLongSkirt,
    LayeredSweaterAndLongSkirt,
    VestAndShorts,
    VestAndSkirt,
    TiedTopSkirtAndStocks,
    ProfessionalTopAndSkirt,
    StretchyDress,
    ShortDressAndJacket,
    PrettyDress,
    DressWithBlousse,
    BlousseDress,
    BlousseTopAndPants,
    CroppedShirtAndTinySkirt,
    RelaxedDressAndBlousse,
    ShortStretchyDressAndTights,
    CasualJeansAndHoodie,
    ModestShortSleeveTopAndSkirt,
    ModestBlousseTopWithSkirtTop,
    ConservativeBlousseTopWithLongSkirt,
    ConservativeLayeredSweaterAndSkirt,
    EhYo,
    RelaxedLayeredBlousseAndSkirt,
    ShortSleevedRelaxedDress,
    RelaxedCollarShirtAndSkirt,
    FrillishDress,
    LayeredSweaterAndMiniskirtTop,
    RelaxedDressAndStocks,
    RuffleTopAndPoofySkirt,
    TurtleneckAndShortSkirt,
    HoldupSkirtAndCropTop,
    LooseBlousseAndLongSkirt,
    StraplessFlickDress,
    PapilioTopAndSkirt,
    LightningDress,
    SunDress,
    CloudDress,
    ProfessionalTopAndTrousers,
    TiedTopAndShorts,
    ShortModestDress,
    JeansSkirtAndTop,
    RelaxedLayeredBlousseAndJeans,
    ModestSleevelessDressAndTights,
    JustDivorcedDress,
    VeeNeckDress,
    VeeNeckDressAndShirt,
    LooseShirtAndSkirt,
    LooseShirtAndTinySkirt,
    TinyTopAndTinySkirt,
    VeeNeckDressShirtAndTights,
    TinyTopSkirtAndTights,
    TiedTopAndTinySkirt,
    Ballet,
    VeeNeckBlousseAndSkirt,
    PoofyDress,
    LooseShirtAndPleatedSkirt,
    RelaxedTopAndPleatedSkirt,
    SleevelessTopAndPleatedSkirt,
    ShortPleatedSkirtAndTop,
    TightCropTopAndPleatedSkirt,
    Angel,
    NothinatallPapilio,
    BlackUnderthings,
    WhiteUnderthings,
    RedUnderthings,
    PinkUnderthings,
    RelaxedDressAndTights,
    LayeredSweaterAndPleatedSkirt,
    StrappyRedDress,
    ShortDressWithBows,
    ShortStretchyDress,
    SluttyDress,
    VickieDress,
    GracefulVickieDress,
    PleatedDressWithCollar,
    CollaredBlousseAndPants,
    CollaredBlousseAndLongSkirt,
    BlazerAndTrousers,
    CocktailDress,
    CollaredTopAndPleatedSkirt,
    LongDressAndShirt,
    ShortDressAndShirt,
    LongModestDress,
    TinyTopAndPleatedSkirt,
    FirstDate,
    HoodieAndPleatedSkirt,
    CollaredTopAndPants,
    DanceClass,
    LongFloweryDress,
    ClingyTopAndPleatedSkirt,
    SkateClass,
    StylishJacketAndShortSkirt,
    LayeredTopAndLongSkirt,
    MiniskirtWithLayeredTop,
    WoolyJumperAndPleatedSkirt,
    ConservativeAtWork,
    HorDress,
    CroppedDress,
    ModestDressWithTee,
    Petticoat,
    StringyDress,
    RelaxedStringyDress,
    RelaxedStrappyTopAndSkirt,
    OpenBlousseAndSkirt,
    OpenBlousseAndPleatedSkirt,
    TuckedBlousseAndSkirt,
    TuckedBlousseAndLongSkirt,
    Dagny,
    LongModestDressAndCardi,
    UntuckedBlousseAndTinySkirt,
    BusinessDressAndCardi,
    PrettyPetticoat,
    AltWorkDress,
    ShortVickieDress,
    OpenStringyDress,
    BlousseTuckedInTinySkirt,
    StringyDressTwo,
    ClingyTopAndTinySkirt,
    ClingyTopAndPants,
    ModestWorkWear,
    GoodChristianWife,
    StringyTopSkirtAndCardi,
    SleevelessTopAndSkirt,
    ShortStrappyDress,
    BookClub,
    EdeaWho,
    ClingyTopAndJeans,
    JeansAndTopWithCardi,
    SkirtWithTightsCardiAndTop,
    CroppedBlousseAndPleatedSkirt,
    ImprovedStringyDress,
    EdeaSweats,
    CasualWorkSweaterAndSkirt,
    SecondDate,
    EdeaPartyDress,
    MiniskirtWithLayeredTopTwo,
    ClingyTopAndShorts,
    StraplessShortDressAndCardi,
    LayeredTopAndMediumSkirt,
    Maggie,
    ElegantDressTwo,
    AsymRuffleTopAndPleatedSkirt,
    TinyTopAndShorts,
    FlickedBlousseAndSkirt,
    CollaredShirtCardiAndSkirt,
    NightShirt,
    LuckyDress,
    Demon,
    Serpient,
    Silicant,
    WifelyDress,
    NothinatallSilicant,
    NothinatallSerpient,
    NothinatallDemon
}


