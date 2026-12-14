using System;
using System.Collections.Generic;
using UnityEngine;

public static class EventManager
{    
    
    public static event Action OnGameStarted = () => { };
    public static event Action OnLevelLoaded = () => { };
    public static event Action OnTorchCollected = () => { };
    public static event Action OnPhoneCollected = () => { };
    public static event Action OnNotepadCollected = () => { };
    public static event Action OnPlayerDataLoaded = () => { };
    public static event Action OnEvidenceLoaded = () => { };
    public static event Action OnEvidenceCollected = () => { };
    public static event Action OnPhoneOpened = () => { };
    public static event Action<Transform> OnStartComputer = (ComputerTransform) => { };
    public static event Action<Transform> OnStartPhone = (PhoneTransform) => { };
    public static event Action<Transform> OnStartNotepad = (NorepadTransform) => { };
    public static event Action OnStopComputer = () => { };
    public static event Action OnStopPhone = () => { };
    public static event Action<NPCController> OnEngageNPC = (selectedNPC) => { };
    public static event Action OnDisengageNPC = () => { };
    public static event Action<NPC> OnNextNPC = (selectedNPC) => { };
    public static event Action<NPC> OnPrevNPC = (selectedNPC) => { };
    public static event Action<NPC> OnExitNPC = (selectedNPC) => { };
    public static event Action OnStopNotepad = () => { };
    public static event Action OnCameraOpen = () => { };
    public static event Action OnCameraClosed = () => { };
    public static event Action<EvidenceName> OnAutoCollectEvidence = (EvidenceName) => { };
    public static event Action<bool> OnPaused = (GamePaused) => { };
    public static event Action<QuestText> OnQuestLoaded = (QuestText) => { };
    public static event Action<bool> OnDebugCameraToggle = (DebugCamEnabled) => { };
    public static event Action<bool> OnDialogueCanProceed = (toggle) => { };
    
    
    public static event Action<NPCController> OnRegisterNPC = (NPCCont) => { };
    
    
    public static event Action<GameObject> OnRegisterNotepad = (NotepadObj) => { };
    public static event Action<GameObject> OnRegisterTorch = (TorchObj) => { };
    public static event Action<GameObject> OnRegisterPhone = (PhoneObj) => { };
    public static event Action OnUpdateCorkboard = () => { };
    public static event Action<Seat> OnNoraSit = (thisSeat) => { };
    public static event Action<Bed> OnNoraSleep = (thisBed) => { };
    public static event Action OnSpawnPlayer = () => { };
    public static event Action OnDeath = () => { };
    public static event Action OnCrouch = () => { };
    public static event Action OnUnCrouch = () => { };
    public static event Action OnKelliStarted = () => { };
    public static event Action OnKelliStopped = () => { };
    public static event Action<DoorAccessPanel> OnKelliFoundDevice = (AccessPanel) => { };
    public static event Action<MazeAccessPanel> OnKelliFoundMazeDevice = (AccessPanel) => { };
    public static event Action OnKelliLostDevice = () => { };
    
    
    public static event Action<string> OnKelliUnlockGate = (GateID) => { };
    
    public static event Action OnDoLoadingSwirl = () => { };
    public static event Action OnUnDoLoadingSwirl = () => { };

    public static event Action OnSlideTickerIn = () => { };

    public static event Action OnSlideTickerOut = () => { };
    public static event Action OnResetThirdPersonState = () => { };

    public static event Action OnStartThoughtVignette = () => { };
    public static event Action OnEndThoughtVignette;
    
    public static event Action OnMazeDoorUsed = () => { };
    public static event Action<GameObject> OnBloodPipeLoaded = (Pipe) => { };
    public static event Action<Death> OnKillPlayer = (death) => { };
    // cheev
    
    public static event Action<SteamAchievements> OnUnlockAchievement = (SteamAchievements) => { };
    
    public static event Action<string, bool> OnOutfitWasChanged = (OutfitName, isDeleted) => { };
    
    public static void UnlockAchievement(SteamAchievements thisCheevo)
    {
        OnUnlockAchievement.Invoke(thisCheevo);
    }

    public static void ResetThirdPersonState()
    {
        OnResetThirdPersonState.Invoke();
    }

    public static void StartThoughtVignette()
    {
        OnStartThoughtVignette.Invoke();
    }

    public static void BloodPipeLoaded(GameObject BloodPipe)
    {
        OnBloodPipeLoaded.Invoke(BloodPipe);
    }

    public static void EndThoughtVignette()
    {
        OnEndThoughtVignette?.Invoke();
    }
    public static void EngageNPC(NPCController thisNPC)
    {
        OnEngageNPC?.Invoke(thisNPC);
    }
    public static void DisengageNPC()
    {
        OnDisengageNPC?.Invoke();
    }

    public static void NPCPrev(NPC thisNPC)
    {
        OnPrevNPC?.Invoke(thisNPC);
    }

    public static void NPCNext(NPC thisNPC)
    {
        OnNextNPC?.Invoke(thisNPC);
    }

    public static void NPCExit(NPC thisNPC)
    {
        OnExitNPC?.Invoke(thisNPC);
    }

    public static void MazeDoorUsed()
    {
        OnMazeDoorUsed.Invoke();
    }

    public static void Death()
    {
        OnDeath.Invoke();
    }



    public static void OutfitWasChanged(string OutfitName, bool isDeleted = false)
    {
        if (!Application.isPlaying) return;
        OnOutfitWasChanged.Invoke(OutfitName, isDeleted);
    }



    public static void KelliUnlockGate(string GateID)
    {
        OnKelliUnlockGate.Invoke(GateID);
    }


    
    public static void SpawnPlayer()
    {
        OnSpawnPlayer.Invoke();
    }

    
    public static void Crouch()
    {
        OnCrouch.Invoke();
    }
    public static void UnCrouch()
    {
        OnUnCrouch.Invoke();
    }

    public static void KillPlayer(Death death)
    {
        OnKillPlayer.Invoke(death);
    }

    public static void KelliStarted()
    {
        OnKelliStarted.Invoke();
    }

    public static void KelliStopped()
    {
        OnKelliStopped.Invoke();
    }

    public static void KelliFoundDevice(DoorAccessPanel foundDevice)
    {
        OnKelliFoundDevice.Invoke(foundDevice);
    }

    public static void KelliFoundDeviceMaze(MazeAccessPanel foundDevice)
    {
        OnKelliFoundMazeDevice.Invoke(foundDevice);
    }

    public static void KelliLostDevice()
    {
        OnKelliLostDevice.Invoke();
    }

    
    public static void GameStartedEvent()
    {
        OnGameStarted.Invoke();
    }

    public static void LevelLoaded()
    {
        OnLevelLoaded.Invoke();
    }
    
    public static void TorchCollectedEvent()
    {
        //Debug.Log("TorchCollectedEvent");
        OnTorchCollected.Invoke();
    }
    
    public static void NotepadCollectedEvent()
    {
        //Debug.Log("NotepadCollected");
        OnNotepadCollected.Invoke();
    }
    public static void PhoneCollectedEvent()
    {
        //Debug.Log("PhoneCollectedEvent");
        OnPhoneCollected.Invoke();
    }
    
    public static void GamePaused(bool GamePaused)
    {
        //Debug.Log("OnPaused");
        OnPaused.Invoke(GamePaused);
    }
    
    public static void PlayerDataLoaded()
    {
        ////Debug.Log("PlayerDataLoaded");
        OnPlayerDataLoaded.Invoke();
    }
    public static void PhoneOpened()
    {
        //Debug.Log("PhoneOpened");
        OnPhoneOpened.Invoke();
    }
    public static void EvidenceLoaded()
    {
        //Debug.Log("EvidenceLoaded");
        OnEvidenceLoaded.Invoke();
    }
    public static void EvidenceCollected()
    {
        OnEvidenceCollected.Invoke();
    }
    public static void StartComputer(Transform pcTransform)
    {
        OnStartComputer.Invoke(pcTransform);
    }
    public static void StartPhone(Transform phoneTransform)
    {
        OnStartPhone.Invoke(phoneTransform);
    }
    public static void StartNotepad(Transform notepadTransform)
    {
        OnStartNotepad.Invoke(notepadTransform);
    }
    public static void AutocollectEvidence(EvidenceName evidenceName)
    {
        //Debug.Log("AutocollectEvidence");
        OnAutoCollectEvidence.Invoke(evidenceName);
    }
    public static void StopComputer()
    {
        OnStopComputer.Invoke();
    }
    public static void StopPhone()
    {
        OnStopPhone.Invoke();
    }
    public static void StopNotepad()
    {
        OnStopNotepad.Invoke();
    }
    public static void CameraOpen()
    {
        OnCameraOpen.Invoke();
    }
    public static void CameraClosed()
    {
        OnCameraClosed.Invoke();
    }
    public static void QuestLoaded(QuestText QuestText)
    {
        OnQuestLoaded.Invoke(QuestText);
    }

    public static void DebugCamEnabled(bool debugCamOn)
    {
        OnDebugCameraToggle.Invoke(debugCamOn);
    }

    public static void RegisterNPC(NPCController thisNPC)
    {
        Debug.Log("Register "+thisNPC.thisNPC);
        OnRegisterNPC.Invoke(thisNPC);
    }


    public static void RegisterNotepad(GameObject thisNotepad)
    {
        Debug.Log("Register "+thisNotepad.transform.name);
        OnRegisterNotepad.Invoke(thisNotepad);
    }


    public static void RegisterTorch(GameObject thisTorch)
    {
        Debug.Log("Register "+thisTorch.transform.name);
        OnRegisterTorch.Invoke(thisTorch);
    }


    public static void RegisterPhone(GameObject thisPhone)
    {
        Debug.Log("Register "+thisPhone.transform.name);
        OnRegisterPhone.Invoke(thisPhone);
    }

    public static void UpdateCorkboard()
    {
        OnUpdateCorkboard.Invoke();
    }

    public static void NoraSit(Seat selectedSeat)
    {
        OnNoraSit.Invoke(selectedSeat);
    }
    public static void NoraSleep(Bed selectedBed)
    {
        OnNoraSleep.Invoke(selectedBed);
    }
    public static void DialogueCanProceed(bool toggle)
    {
        OnDialogueCanProceed.Invoke(toggle);
    }

    public static void DoLoadingSwirl()
    {
        OnDoLoadingSwirl.Invoke();
    }

    public static void UnDoLoadingSwirl()
    {
        OnUnDoLoadingSwirl.Invoke();
    }

    public static void SlideTickerIn()
    {
        OnSlideTickerIn.Invoke();
    }

    public static void SlideTickerOut()
    {
        OnSlideTickerOut.Invoke();
    }

    
}

