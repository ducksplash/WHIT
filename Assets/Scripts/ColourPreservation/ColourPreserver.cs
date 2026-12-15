using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class ColourPreserver : MonoBehaviour
{
    public static readonly HashSet<ColourPreserver> ActivePreservers = new HashSet<ColourPreserver>();

    public bool preserveColour = true;
    public bool debugLogging;
    public bool debugIgnoreDepth;

    public string RendererFilterKeywords;

    private readonly List<Renderer> m_allRenderers = new List<Renderer>();
    private readonly List<Material> m_materialScratch = new List<Material>();
    private Renderer[] m_buffer = new Renderer[8];
    private uint[] m_submeshMasks = new uint[8];
    private string[] m_filterKeywords;
    private bool m_keywordsBuilt;
    private int m_lastBuildFrame = -1;

    private void OnEnable()
    {
        ActivePreservers.Add(this);
        m_lastBuildFrame = -1;

        if (debugLogging)
        {
            int maskable = 0;
            Renderer[] found = GetComponentsInChildren<Renderer>(true);

            for (int i = 0; i < found.Length; i++)
            {
                if (IsMaskable(found[i]))
                    maskable++;
            }

            Debug.Log(
                "[ColourPreserver] OnEnable '" + name + "' renderers=" + found.Length +
                " maskable=" + maskable + " preservers=" + ActivePreservers.Count, this);
        }
    }

    private void OnDisable()
    {
        ActivePreservers.Remove(this);
    }

    private void OnTransformChildrenChanged()
    {
        m_lastBuildFrame = -1;
    }

    private void OnValidate()
    {
        m_lastBuildFrame = -1;
        m_keywordsBuilt = false;
        m_filterKeywords = null;
    }

    public Renderer[] GetRenderers()
    {
        int frame = Time.frameCount;

        if (frame == m_lastBuildFrame)
            return m_buffer;

        m_lastBuildFrame = frame;

        GetComponentsInChildren(true, m_allRenderers);

        if (m_buffer.Length < m_allRenderers.Count)
        {
            int newSize = Mathf.NextPowerOfTwo(m_allRenderers.Count);
            m_buffer = new Renderer[newSize];
            m_submeshMasks = new uint[newSize];
        }

        BuildFilterKeywords();

        int count = 0;

        for (int i = 0; i < m_allRenderers.Count; i++)
        {
            Renderer candidate = m_allRenderers[i];

            if (!IsMaskable(candidate))
                continue;

            uint mask = ComputeSubmeshMask(candidate);

            if (mask == 0)
                continue;

            m_buffer[count] = candidate;
            m_submeshMasks[count] = mask;
            count++;
        }

        for (int i = count; i < m_buffer.Length; i++)
        {
            m_buffer[i] = null;
            m_submeshMasks[i] = 0;
        }

        return m_buffer;
    }

    public uint[] GetSubmeshMasks()
    {
        return m_submeshMasks;
    }

    public void SetPreservation(bool enabled)
    {
        preserveColour = enabled;
    }

    private void BuildFilterKeywords()
    {
        if (m_keywordsBuilt)
            return;

        m_keywordsBuilt = true;

        if (string.IsNullOrWhiteSpace(RendererFilterKeywords))
        {
            m_filterKeywords = null;
            return;
        }

        string[] entries = RendererFilterKeywords.Split(',');
        List<string> keywords = new List<string>();

        for (int i = 0; i < entries.Length; i++)
        {
            string keyword = entries[i].Trim();

            if (!string.IsNullOrEmpty(keyword))
                keywords.Add(keyword);
        }

        m_filterKeywords = keywords.Count > 0 ? keywords.ToArray() : null;
    }

    private uint ComputeSubmeshMask(Renderer candidate)
    {
        candidate.GetSharedMaterials(m_materialScratch);

        int count = m_materialScratch.Count;

        if (count == 0)
            return m_filterKeywords == null ? 1u : 0u;

        if (m_filterKeywords == null)
            return count >= 32 ? uint.MaxValue : (1u << count) - 1u;

        uint mask = 0;
        int limit = Mathf.Min(count, 32);

        for (int i = 0; i < limit; i++)
        {
            Material material = m_materialScratch[i];

            if (material == null)
                continue;

            if (NameMatchesFilter(material.name))
                mask |= 1u << i;
        }

        return mask;
    }

    private bool NameMatchesFilter(string materialName)
    {
        for (int j = 0; j < m_filterKeywords.Length; j++)
        {
            if (materialName.IndexOf(m_filterKeywords[j], StringComparison.OrdinalIgnoreCase) >= 0)
                return true;
        }

        return false;
    }

    private static bool IsMaskable(Renderer candidate)
    {
        if (candidate == null)
            return false;

        if (!candidate.enabled || candidate.forceRenderingOff)
            return false;

        if (!candidate.gameObject.activeInHierarchy)
            return false;

        if (candidate.shadowCastingMode == ShadowCastingMode.ShadowsOnly)
            return false;

        return candidate is MeshRenderer || candidate is SkinnedMeshRenderer;
    }
}