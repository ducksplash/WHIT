using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

#if UNITY_EDITOR

using UnityEditor;

#endif


public class NoraManager : MonoBehaviour
{
    private const string StoredOutfitKey = "NorasOutfit";
    private const string LogTag = "[NoraManager] ";

    public OutfitName CurrentOutfit = OutfitName.Work;
    private List<OutfitName> usedOutfits = new List<OutfitName>();
    public bool IsDead;
    public bool DebugLogging = true;
    public List<Deaths> DeathTexts = new List<Deaths>();
    public PlayerStatus PlayerStatus;

    private void Start()
    {
        EventManager.OnKillPlayer += KillPlayer;
    }


    private void Log(string message)
    {
        if (DebugLogging) { Debug.Log(LogTag + message); }
    }


    
    public async void InitialiseNora(bool outfitOverride = false)
    {
        Log($"InitialiseNora called (frame {Time.frameCount}), outfitOverride={outfitOverride}");

        while (StoredPrefs.Instance == null || !StoredPrefs.Instance.IsReady)
        {
            await Task.Yield();
        }

        Log($"StoredPrefs ready (frame {Time.frameCount})");

        while (GameMaster.Instance == null || GameMaster.Instance.NorasWardrobe == null)
        {
            await Task.Yield();
        }

        await Task.Yield();
        await Task.Yield();

        if (this == null) { return; }

        Log($"Wardrobe found, continuing (frame {Time.frameCount})");

        NorasWardrobe wardrobe = GameMaster.Instance.NorasWardrobe;

        if (outfitOverride)
        {
            CurrentOutfit = OutfitName.Work;
            Log("Override requested, applying Work");
            wardrobe.SetMainOutfit(CurrentOutfit);
            return;
        }

        if (wardrobe.TryApplyPyjamas())
        {
            CurrentOutfit = wardrobe.currentOutfit;
            Log($"Pyjama time in the flat, wearing {CurrentOutfit} (not stored)");
            return;
        }

        int stored = StoredPrefs.Instance.GetInt(StoredOutfitKey, 0);

        Log($"Stored value for '{StoredOutfitKey}' = {stored}");

        if (stored == (int)OutfitName.None)
        {
            Log("Nothing stored, first spawn");
            wardrobe.SelectAndApplyFirstOutfit();
            CurrentOutfit = wardrobe.currentOutfit;
            Log($"First spawn outfit is {CurrentOutfit}");
            return;
        }

        if (IsStoredOutfitUsable(wardrobe, stored))
        {
            CurrentOutfit = (OutfitName)stored;
            Log($"Applying stored outfit {CurrentOutfit}");
            wardrobe.ToggleOutfit(CurrentOutfit, true);
        }
        else
        {
            Log("Stored outfit not usable, selecting a new one");
            SetNorasOutfit();
        }
    }


    private bool IsStoredOutfitUsable(NorasWardrobe wardrobe, int stored)
    {
        if (!Enum.IsDefined(typeof(OutfitName), stored))
        {
            Log($"Stored value {stored} is not a defined OutfitName");
            return false;
        }

        OutfitName storedOutfit = (OutfitName)stored;

        if (storedOutfit == OutfitName.None)
        {
            Log("Stored outfit is None");
            return false;
        }

        if (!wardrobe.IsOutfitRestorable(storedOutfit))
        {
            Log($"Stored outfit {storedOutfit} cannot be restored (no Outfit asset, marked for deletion, or burned)");
            return false;
        }

        return true;
    }


    public void KillPlayer(Death causeOfDeath)
    {
        if (GameMaster.Instance.PLAYERBUSY) return;
        if (GameMaster.Instance.PauseManager.IsPaused)
        {
            GameMaster.Instance.PauseManager.UnpauseGame();
        }
        
        if (IsDead) return;

        GameMaster.Instance.NoraManager.IsDead = true;
        GameMaster.Instance.PLAYERBUSY = true;
        
        EventManager.Death();
        
        Debug.Log("is busy yet?"+GameMaster.Instance.PLAYERBUSY);

        string cause = "unknown";

        foreach (Deaths deathtxt in DeathTexts)
        {
            if (deathtxt.DeathType == causeOfDeath)
            {
                cause = deathtxt.DeathText;
            }
        }
        
        
        Player.Instance.CauseDeath(cause);
    }

    public void RespawnPlayer()
    {
        Player.Instance.Respawn();
    }

    

    public void SetNorasOutfit()
    {
        NorasWardrobe wardrobe = GameMaster.Instance.NorasWardrobe;

        int diedTimes = Player.Instance != null ? GameMaster.Instance.NoraManager.PlayerStatus.NumberOfDeaths : 0;

        Log($"SetNorasOutfit: deaths={diedTimes}, outfit before={wardrobe.currentOutfit}, StoredPrefs ready={StoredPrefs.Instance != null && StoredPrefs.Instance.IsReady}");

        wardrobe.SelectAndApplyOutfitForDeaths(diedTimes);

        CurrentOutfit = wardrobe.currentOutfit;

        Log($"SetNorasOutfit: outfit after={CurrentOutfit}, '{StoredOutfitKey}' now reads {StoredPrefs.Instance.GetInt(StoredOutfitKey, 0)}");

    }
    
    
    
    

    public void SaveNora()
    {
        InitialiseNora();
    }
    
    

}



#if UNITY_EDITOR


[CustomEditor(typeof(NoraManager))]
public class NoraManagerEditor : Editor
{
    private NoraManager manager;

    private void OnEnable()
    {
        manager = (NoraManager)target;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(12);
        EditorGUILayout.LabelField("Testing Tools", EditorStyles.boldLabel);

        using (new EditorGUI.DisabledScope(!Application.isPlaying))
        {
            EditorGUILayout.HelpBox(
                Application.isPlaying
                    ? "Runtime testing controls"
                    : "Enter Play Mode to use these buttons",
                MessageType.Info);

            EditorGUILayout.Space(4);

            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.backgroundColor = new Color(0.9f, 0.3f, 0.3f);
                if (GUILayout.Button("Kill Player", GUILayout.Height(32)))
                {
                    manager.KillPlayer(Death.Drowned);
                }

                GUI.backgroundColor = new Color(0.3f, 0.75f, 0.4f);
                if (GUILayout.Button("Respawn Player", GUILayout.Height(32)))
                {
                    manager.RespawnPlayer();
                }

                GUI.backgroundColor = Color.white;
            }

            EditorGUILayout.Space(8);

            if (GUILayout.Button("Re-Initialise Nora (use stored outfit)", GUILayout.Height(28)))
            {
                manager.InitialiseNora();
            }

            if (GUILayout.Button("Select New Outfit", GUILayout.Height(28)))
            {
                manager.SetNorasOutfit();
            }
        }
    }
}
#endif

public enum Death
{
    Electrocuted,
    Drowned,
    DrownedInBlood,
    Frozen,
    Asphyxiated,
    Burned,
    Stabbed,
    Beaten,
    Sawn,
    Vanished,
    DeathPlaceholder1,
    DeathPlaceholder2,
    DeathPlaceholder3,
    DeathPlaceholder4,
    DeathPlaceholder5,
    DeathPlaceholder6,
    DeathPlaceholder7,
    DeathPlaceholder8,
    DeathPlaceholder9,
    DeathPlaceholder10,
    DeathPlaceholder11,
    DeathPlaceholder12,
    DeathPlaceholder13,
    DeathPlaceholder14,
    DeathPlaceholder15,
    DeathPlaceholder16,
    DeathPlaceholder17,
    DeathPlaceholder18,
    DeathPlaceholder19,
    DeathPlaceholder20,
    DeathPlaceholder21,
    Simulated
}