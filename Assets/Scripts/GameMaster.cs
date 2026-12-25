using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using Steamworks;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class GameMaster : MonoBehaviour
{
    private static GameMaster _instance;
    public static GameMaster Instance => _instance ??= FindObjectOfType<GameMaster>();

    public TimeZoneInfo GameTimeZone { get; private set; }

    GameData saveData = new GameData();

    [Header("Debug Mode Toggle")]
    public bool DEBUGGERY;

    public bool EnforceSteam = false;

    public bool InGame;

    public DevModeScene devModeScene = DevModeScene.NorasFlat;

    [Header("Global Components")]
    public DialogueManager DialogueManager;
    public TravelCompanion TravelCompanion;
    public OnboardingManager OnboardingManager;
    public TerminalEventManager TerminalEventManager;
    public EvidenceManager EvidenceManager;
    public LanguageManager LanguageManager;

    public NorasWardrobe NorasWardrobe;

    public SmokeVignetteController SmokeVignetteController;

    public NoraManager NoraManager;

    public DeviceType DeviceType;
    public InputManager InputManager;
    public PauseManager PauseManager;
    public Player Player;
    public QuestManager QuestManager;
    public AudioSlave AudioSlave;
    public LoadingManager LoadingManager;
    public DebugCamera DebugCam;
    public int DefaultFOV;
    public int targetFPS = 30;

    public string NORASPCPASSWORD = "1629";

    public float MouseSensitivity = 0.2f;

    public bool PLAYERBUSY;
    public bool INAMEETING;
    public bool POWER_SUPPLY_ENABLED;
    public bool INCINERATOR_ENABLED;
    public bool ONLADDER;

    public GAMELEVEL THISLEVEL;

    public Scene ThisScene;
    public CanvasGroup DevModeIcon;

    [Header("Spawn Points")]

    [Header("ETV Studio")]
    public Vector3 SPAWNPOINTETV;
    public Vector3 SPAWNROTETV;

    [Header("Nora's Old Flat")]
    public Vector3 SPAWNPOINTNORASOLDFLAT;
    public Vector3 SPAWNROTNORASOLDFLAT;

    [Header("Train Station")]
    public Vector3 SPAWNPOINTTRAINSTATION;
    public Vector3 SPAWNROTTRAINSTATION;

    [Header("Entering Tawley")]
    public Vector3 SPAWNPOINTENTERINGTAWLEY;
    public Vector3 SPAWNROTENTERINGTAWLEY;

    [Header("Nora's Flat")]
    public Vector3 SPAWNPOINTNORASFLAT;
    public Vector3 SPAWNROTNORASFLAT;

    [Header("Tawley Meats")]
    public Vector3 SPAWNPOINTTAWLEYMEATS;
    public Vector3 SPAWNROTTAWLEYMEATS;

    [Header("Tawley Meats Maze")]
    public Vector3 SPAWNPOINTTAWLEYMEATSMAZE;
    public Vector3 SPAWNROTTAWLEYMEATSMAZE;

    [Header("Roark Outside")]
    public Vector3 SPAWNPOINTROARKOUTSIDE;
    public Vector3 SPAWNROTROARKOUTSIDE;

    [Header("Roark Inside")]
    public Vector3 SPAWNPOINTROARKINSIDE;
    public Vector3 SPAWNROTROARKINSIDE;

    [Header("The Blood Tub")]
    public Vector3 SPAWNPOINTTHEBLOODTUB;
    public Vector3 SPAWNROTTHEBLOODTUB;

    public Volume PostProcessingGlobalVolume;

    [Min(0f)]
    public float saturationFadeDuration = 1.5f;

    public static bool GarbageRun;

    private bool SteamLoaded;
    private bool DialoguesLoaded;
    private bool EvidenceLoaded;

    public int nightTimeStartsAt = 17;
    public int nightTimeEndsAt = 6;

    private bool m_bInitialized;
    public static bool Initialized => Instance.m_bInitialized;

    private bool _dialogueManagerReady;
    private bool _evidenceManagerReady;

    private Coroutine _saturationFade;

    public void NotifyDialogueManagerReady()
    {
        _dialogueManagerReady = true;
        TryGetSetGo();
    }

    public void NotifyEvidenceManagerReady()
    {
        _evidenceManagerReady = true;
        TryGetSetGo();
    }

    private void Start()
    {
        InputManager.FullScreen.action.performed += toggleFullScreen;
        
        FromColourToGreyscale();

    }

    void toggleFullScreen(InputAction.CallbackContext callbackContext = new InputAction.CallbackContext())
    {
        Screen.fullScreen = !Screen.fullScreen;
    }

    private void TryGetSetGo()
    {
        if (InGame) return;

        SteamLoaded = SteamManager.Initialized;

        bool steamOk = !EnforceSteam || SteamLoaded;

        if (!steamOk)
        {
            Debug.Log("Could Not Start — Steam not ready");
            return;
        }

        if (!_dialogueManagerReady)
        {
            Debug.Log("Could Not Start — DialogueManager not ready");
            return;
        }

        if (!_evidenceManagerReady)
        {
            Debug.Log("Could Not Start — EvidenceManager not ready");
            return;
        }

        InGame = true;

        Debug.Log("GameMaster: all systems ready, starting level.");

        StartLevel();

#if UNITY_EDITOR
        if (EditorPrefs.HasKey("PlayModeStartScene_TargetLevel"))
        {
            string targetLevelName =
                EditorPrefs.GetString("PlayModeStartScene_TargetLevel", string.Empty);

            EditorPrefs.DeleteKey("PlayModeStartScene_TargetLevel");

            if (Enum.TryParse(targetLevelName, out GAMELEVEL targetLevel) &&
                targetLevel != GAMELEVEL.ETV)
            {
                StartCoroutine(LoadDevelopmentLevelAfterStartup(targetLevel));
            }
        }
#endif
    }

#if UNITY_EDITOR

    private IEnumerator LoadDevelopmentLevelAfterStartup(GAMELEVEL targetLevel)
    {
        yield return null;

        Debug.Log(
            $"[Editor Play Shortcut] Bootstrap complete. " +
            $"Loading development level: {targetLevel}");

        if (LoadingManager == null)
        {
            Debug.LogError(
                "[Editor Play Shortcut] LoadingManager is not assigned.");

            yield break;
        }

        LoadingManager.LoadLevel(targetLevel);
    }
#endif

    void Awake()
    {
        SetTargetFrameRate(targetFPS);

        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        GameTimeZone = GetGameTimeZone();

        m_bInitialized = SteamAPI.Init();

        if (!m_bInitialized)
        {
            Debug.LogError("[Steamworks.NET] SteamAPI_Init() failed.", this);
        }

        if (DEBUGGERY)
        {
            DevModeIcon.alpha = 1;
        }
    }

    public void FromColourToGreyscale()
    {
        if (PostProcessingGlobalVolume == null)
        {
            Debug.LogWarning("Post Processing Global Volume is not assigned.");
            return;
        }

        VolumeProfile profile = PostProcessingGlobalVolume.profile;

        if (profile == null)
        {
            Debug.LogWarning("Post Processing Volume Profile is missing.");
            return;
        }

        StopSaturationFade();

        if (!profile.TryGet<ColourPreservationPostProcess>(out var effect))
            effect = profile.Add<ColourPreservationPostProcess>(true);

        effect.active = true;
        effect.intensity.overrideState = true;
        effect.intensity.value = 1f;

    }

    public void FromGreyscaleToColour()
    {
        if (PostProcessingGlobalVolume == null || PostProcessingGlobalVolume.profile == null) return;

        if (!PostProcessingGlobalVolume.profile.TryGet<ColourPreservationPostProcess>(out var effect)) return;

        StopSaturationFade();

        effect.intensity.overrideState = true;

        if (!Application.isPlaying || !isActiveAndEnabled || saturationFadeDuration <= 0f) { effect.intensity.value = 0f; return; }

        _saturationFade = StartCoroutine(FadeSaturation(effect));
    }

    private void StopSaturationFade()
    {
        if (_saturationFade == null) return;

        StopCoroutine(_saturationFade);
        _saturationFade = null;
    }

    private IEnumerator FadeSaturation(ColourPreservationPostProcess effect)
    {
        float startIntensity = effect.intensity.value;
        float elapsed = 0f;

        while (elapsed < saturationFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / saturationFadeDuration);
            float eased = Mathf.SmoothStep(0f, 1f, t);

            effect.intensity.value = Mathf.Lerp(startIntensity, 0f, eased);

            yield return null;
        }

        effect.intensity.value = 0f;
        _saturationFade = null;

        Debug.Log("Saturation restored.");
    }

    public void SetTargetFrameRate(int fps)
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = fps;

        Time.fixedDeltaTime = 1f / fps;
    }

    public void StartLevel(GAMELEVEL level = GAMELEVEL.ETV)
    {
        THISLEVEL = level;

        System.GC.Collect();
        Resources.UnloadUnusedAssets();

        switch (level)
        {
            case GAMELEVEL.ETV:
                StartLevelETV();
                break;

            case GAMELEVEL.MainMenu:
            case GAMELEVEL.NorasOldFlat:
                StartLevelNorasOldFlat();
                break;

            case GAMELEVEL.FarsetCentralStation:
                StartLevelTrainStation();
                break;

            case GAMELEVEL.EnteringTawley:
                StartLevelEnteringTawley();
                break;

            case GAMELEVEL.NorasFlat:
                StartLevelNorasFlat();
                break;

            case GAMELEVEL.TawleyMeats:
                StartLevelTawleyMeats();
                break;

            case GAMELEVEL.TawleyMeatsMaze:
                StartLevelTawleyMeatsMaze();
                break;

            case GAMELEVEL.RoarkOutside:
                StartLevelRoarkOutside();
                break;

            case GAMELEVEL.RoarkInside:
                StartLevelRoarkInside();
                break;


            case GAMELEVEL.TheBloodTub:
                StartLevelTheBloodTub();
                break;

            default:
                Debug.LogWarning($"No setup defined for {level}. Falling back to NorasFlat.");
                StartLevelNorasFlat();
                break;
        }
    }

    public void StartLevelETV()
    {
        THISLEVEL = GAMELEVEL.ETV;
        Player.Instance.Spawn();

        StartAudio(AudioProfile.NorasFlat);
        EventManager.GameStartedEvent();
        EventManager.LevelLoaded();

        Debug.Log("override: 'set a work outfit' is set to " + !DEBUGGERY);
        NoraManager.InitialiseNora(!DEBUGGERY);

        LoadingManager.SceneFadeIn();
        DialogueManager.PlayThought(ThoughtName.StartingWork);
    }

    public void StartLevelNorasOldFlat()
    {
        THISLEVEL = GAMELEVEL.NorasOldFlat;

        NoraManager.InitialiseNora();

        Player.Instance.Spawn();
        StartAudio(AudioProfile.NorasFlat);
        EventManager.GameStartedEvent();
        EventManager.LevelLoaded();
        LoadingManager.SceneFadeIn();
    }

    public void StartLevelTrainStation()
    {
        THISLEVEL = GAMELEVEL.FarsetCentralStation;

        NoraManager.InitialiseNora(true);

        Player.Instance.Spawn();
        StartAudio(AudioProfile.FarsetCentralStation);
        EventManager.GameStartedEvent();
        EventManager.LevelLoaded();
        LoadingManager.SceneFadeIn();
    }

    public void StartLevelEnteringTawley()
    {
        THISLEVEL = GAMELEVEL.EnteringTawley;

        NoraManager.InitialiseNora(true);

        Player.Instance.Spawn();
        StartAudio(AudioProfile.FarsetCentralStation);
        EventManager.GameStartedEvent();
        EventManager.LevelLoaded();
        LoadingManager.SceneFadeIn();
    }

    public void StartLevelNorasFlat()
    {
        THISLEVEL = GAMELEVEL.NorasFlat;

        DateTime now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, GameTimeZone);

        int hour = now.Hour;

        bool isNight;
        if (nightTimeStartsAt < nightTimeEndsAt)
            isNight = hour >= nightTimeStartsAt && hour < nightTimeEndsAt;
        else
            isNight = hour >= nightTimeStartsAt || hour < nightTimeEndsAt;

        if (isNight)
        {
            NorasWardrobe.SetRandomOutfitOfType(OutfitType.Pyjamas);
        }
        else
        {
            NoraManager.InitialiseNora();
        }

        Player.Instance.Spawn();
        StartAudio(AudioProfile.NorasFlat);
        EventManager.GameStartedEvent();
        EventManager.LevelLoaded();
        LoadingManager.SceneFadeIn();
    }

    public void StartLevelTawleyMeats()
    {
        THISLEVEL = GAMELEVEL.TawleyMeats;
        Player.Instance.Spawn();
        NoraManager.InitialiseNora();
        StartAudio(AudioProfile.TawleyMeats);
        EventManager.GameStartedEvent();
        EventManager.LevelLoaded();
        LoadingManager.SceneFadeIn();

        EventManager.UnlockAchievement(SteamAchievements.WorkMeating);
    }

    public void StartLevelTawleyMeatsMaze()
    {
        THISLEVEL = GAMELEVEL.TawleyMeatsMaze;
        Player.Instance.Spawn();
        NoraManager.InitialiseNora();
        StartAudio(AudioProfile.TawleyMeats);
        EventManager.GameStartedEvent();
        EventManager.LevelLoaded();
        LoadingManager.SceneFadeIn();

        EventManager.UnlockAchievement(SteamAchievements.WorkMeatingCancelled);
    }

    public void StartLevelRoarkOutside()
    {
        THISLEVEL = GAMELEVEL.RoarkOutside;
        Player.Instance.Spawn();
        NoraManager.InitialiseNora();
        StartAudio(AudioProfile.RoarkOutside);
        EventManager.GameStartedEvent();
        EventManager.LevelLoaded();
        LoadingManager.SceneFadeIn();
    }

    public void StartLevelRoarkInside()
    {
        THISLEVEL = GAMELEVEL.RoarkInside;
        Player.Instance.Spawn();
        NoraManager.InitialiseNora();
        StartAudio(AudioProfile.RoarkInside);
        EventManager.GameStartedEvent();
        EventManager.LevelLoaded();
        LoadingManager.SceneFadeIn();
    }

    public void StartLevelTheBloodTub()
    {
        THISLEVEL = GAMELEVEL.TheBloodTub;
        Player.Instance.Spawn();
        NoraManager.InitialiseNora();
        StartAudio(AudioProfile.TheBloodTub);
        EventManager.GameStartedEvent();
        EventManager.LevelLoaded();
        LoadingManager.SceneFadeIn();
    }

    public Dictionary<string, string> CutSceneSeen = new();

    public void StartAudio(AudioProfile selectedAudioProfile)
    {
        AudioSlave.StopBGA();
        AudioSlave.StopBGM();

        Debug.Log("Playing Audio Profile - " + selectedAudioProfile);

        switch (selectedAudioProfile)
        {
            case AudioProfile.MainMenu:
            case AudioProfile.NorasFlat:
                AudioSlave.PlayBGA(BGAResource.Rain);
                break;
        }
    }

    private TimeZoneInfo GetGameTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("GMT Standard Time");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
        }
    }
}

public enum GAMELEVEL
{
    ETV,
    MainMenu,
    NorasFlat,
    NorasOldFlat,
    TawleyMeats,
    RoarkOutside,
    RoarkInside,
    FarsetCentralStation,
    EnteringTawley,
    TawleyMeatsMaze,
    TheBloodTub
}

public enum DevModeScene
{
    ETV,
    MainMenu,
    NorasFlat,
    NorasOldFlat,
    TawleyMeats,
    RoarkOutside,
    RoarkInside,
    FarsetCentralStation,
    EnteringTawley,
    TawleyMeatsMaze,
    TheBloodTub
}

public enum AudioProfile
{
    ETV,
    MainMenu,
    NorasFlat,
    NorasOldFlat,
    TawleyMeats,
    RoarkOutside,
    RoarkInside,
    FarsetCentralStation,
    EnteringTawley,
    TawleyMeatsMaze,
    TheBloodTub
}

#if UNITY_EDITOR

[CustomEditor(typeof(GameMaster))]
public class GameMasterEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GameMaster simulator = (GameMaster)target;

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Death Color Change Test", EditorStyles.boldLabel);

        if (GUILayout.Button("Set To Greyscale"))
        {
            simulator.FromColourToGreyscale();
        }

        if (GUILayout.Button("Return To Colour"))
        {
            simulator.FromGreyscaleToColour();
        }

        GUI.enabled = true;
    }
}

#endif