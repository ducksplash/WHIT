using UnityEngine;
using System.Collections;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class DeathSimulator : MonoBehaviour
{
    public NoraManager noraManager;

    public float TimeBetweenKillAndRespawnSeconds = 5;
    public float TimeBetweenRespawnAndKillSeconds = 5;
    public int maxDeaths = 256;

    private Coroutine simulationCoroutine;
    private bool isSimulating;

    public void StartSimulatingDeath()
    {
        if (!Application.isPlaying || isSimulating || noraManager == null)
            return;

        isSimulating = true;
        simulationCoroutine = StartCoroutine(DeathSimulation());
    }

    public void StopSimulatingDeath()
    {
        if (!Application.isPlaying)
            return;

        isSimulating = false;

        if (simulationCoroutine != null)
        {
            StopCoroutine(simulationCoroutine);
            simulationCoroutine = null;
        }
    }

    private IEnumerator DeathSimulation()
    {
        int deaths = 0; 
        while (isSimulating && deaths < maxDeaths)
        {
            noraManager.KillPlayer(Death.Vanished);
            deaths++;

            yield return new WaitForSeconds(TimeBetweenKillAndRespawnSeconds);

            if (!isSimulating)
                break;

            noraManager.RespawnPlayer();

            yield return new WaitForSeconds(TimeBetweenRespawnAndKillSeconds);
        }

        simulationCoroutine = null;
    }

    private void OnDisable()
    {
        if (Application.isPlaying)
            StopSimulatingDeath();
    }
}

#if UNITY_EDITOR

[CustomEditor(typeof(DeathSimulator))]
public class DeathSimulatorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        DeathSimulator simulator = (DeathSimulator)target;

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Death Simulation", EditorStyles.boldLabel);

        GUI.enabled = Application.isPlaying;

        if (GUILayout.Button("Start Simulating Death"))
        {
            simulator.StartSimulatingDeath();
        }

        if (GUILayout.Button("Stop Simulating Death"))
        {
            simulator.StopSimulatingDeath();
        }

        GUI.enabled = true;

        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox(
                "Death simulation can only be started in Play Mode.",
                MessageType.Info
            );
        }
    }
}

#endif