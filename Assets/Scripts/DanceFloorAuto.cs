using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DanceFloorAuto : MonoBehaviour
{
    private static readonly int IntensityId = Shader.PropertyToID("_Intensity");
    private static readonly int EdgeSoftnessId = Shader.PropertyToID("_EdgeSoftness");

    [SerializeField] private DanceFloorController controller;
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private DanceFloorPattern assetPattern;
    [SerializeField] private float secondsPerPattern = 5f;
    [SerializeField] private float intensityMin = 1f;
    [SerializeField] private float intensityMax = 4f;
    [SerializeField] private float intensityPeriod = 6f;
    [SerializeField] private float edgeSoftnessMin = 0.005f;
    [SerializeField] private float edgeSoftnessMax = 0.08f;
    [SerializeField] private float edgeSoftnessPeriod = 9f;

    private readonly List<DanceFloorMode> sequence = new List<DanceFloorMode>();
    private MaterialPropertyBlock block;

    private void Reset()
    {
        controller = GetComponent<DanceFloorController>();
        targetRenderer = GetComponent<Renderer>();
    }

    private void Awake()
    {
        if (controller == null)
        {
            controller = GetComponent<DanceFloorController>();
        }

        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<Renderer>();
        }

        block = new MaterialPropertyBlock();
    }

    private void Start()
    {
        BuildSequence();
        StartCoroutine(RunSequence());
    }

    private void Update()
    {
        float intensityWave = 0.5f + 0.5f * Mathf.Sin(Time.time * Mathf.PI * 2f / Mathf.Max(0.01f, intensityPeriod));
        float softnessWave = 0.5f + 0.5f * Mathf.Sin(Time.time * Mathf.PI * 2f / Mathf.Max(0.01f, edgeSoftnessPeriod));

        targetRenderer.GetPropertyBlock(block);
        block.SetFloat(IntensityId, Mathf.Lerp(intensityMin, intensityMax, intensityWave));
        block.SetFloat(EdgeSoftnessId, Mathf.Lerp(edgeSoftnessMin, edgeSoftnessMax, softnessWave));
        targetRenderer.SetPropertyBlock(block);
    }

    private void BuildSequence()
    {
        sequence.Clear();

        foreach (DanceFloorMode value in Enum.GetValues(typeof(DanceFloorMode)))
        {
            if (value == DanceFloorMode.Static)
            {
                continue;
            }

            if (value == DanceFloorMode.Asset && assetPattern == null)
            {
                continue;
            }

            sequence.Add(value);
        }
    }

    private IEnumerator RunSequence()
    {
        yield return null;

        int index = 0;
        WaitForSeconds wait = new WaitForSeconds(secondsPerPattern);

        while (true)
        {
            DanceFloorMode current = sequence[index];

            if (current == DanceFloorMode.Asset)
            {
                controller.PlayPattern(assetPattern);
            }
            else
            {
                controller.Play(current);
            }

            yield return wait;

            index = (index + 1) % sequence.Count;
        }
    }
}