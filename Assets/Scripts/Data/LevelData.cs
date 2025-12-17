using UnityEngine;

[System.Serializable]
public class LevelData
{
    public int rows = 6;
    public int cols = 6;

    // optional: blocked cells (row, col)
    public Vector2Int[] blockedCells;
}