using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DanceFloorFrame
{
    public Color[] cells = new Color[0];
}

[CreateAssetMenu(fileName = "DanceFloorPattern", menuName = "Dance Floor/Pattern")]
public class DanceFloorPattern : ScriptableObject
{
    public const int MaxDimension = 64;

    public int columns = 8;
    public int rows = 4;
    public float framesPerSecond = 2f;
    public bool loop = true;
    public List<DanceFloorFrame> frames = new List<DanceFloorFrame>();

    public int CellCount => columns * rows;

    private void OnValidate()
    {
        columns = Mathf.Clamp(columns, 1, MaxDimension);
        rows = Mathf.Clamp(rows, 1, MaxDimension);
        framesPerSecond = Mathf.Max(0.01f, framesPerSecond);

        int count = CellCount;

        for (int i = 0; i < frames.Count; i++)
        {
            if (frames[i] == null)
            {
                frames[i] = new DanceFloorFrame();
            }

            if (frames[i].cells == null || frames[i].cells.Length != count)
            {
                Color[] resized = new Color[count];

                if (frames[i].cells != null)
                {
                    Array.Copy(frames[i].cells, resized, Mathf.Min(frames[i].cells.Length, count));
                }

                frames[i].cells = resized;
            }
        }
    }
}