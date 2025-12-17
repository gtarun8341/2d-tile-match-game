using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public RectTransform gridRoot;
    public GameObject tilePrefab;
    public TileSpriteDatabase spriteDatabase;

    public int rows = 6;
    public int cols = 6;
    public float cellSize = 80f;

    private Tile[,] grid;

    void Awake()
    {
        grid = new Tile[rows, cols];
    }

    public void Build(int[,] layout)
    {
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int type = layout[r, c];
                if (type < 0) continue;

                GameObject go = Instantiate(tilePrefab, gridRoot);
                RectTransform rt = go.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(c * cellSize, -r * cellSize);

                Tile tile = go.GetComponent<Tile>();
                tile.Init(this, type, r, c, spriteDatabase.GetSprite(type));

                grid[r, c] = tile;
            }
        }
    }

    void FitGridToPanel()
    {
        RectTransform panel = (RectTransform)gridRoot.parent;

        float scaleX = panel.rect.width / gridRoot.sizeDelta.x;
        float scaleY = panel.rect.height / gridRoot.sizeDelta.y;

        float scale = Mathf.Min(scaleX, scaleY);

        gridRoot.localScale = Vector3.one * scale;
    }


    public void BuildRandom(LevelData level)
    {
        rows = level.rows;
        cols = level.cols;

        gridRoot.sizeDelta = new Vector2(
        cols * cellSize,
        rows * cellSize
    );

        FitGridToPanel();

        grid = new Tile[rows, cols];

        List<int> availableTypes = new List<int>();

        int usableCells = rows * cols - level.blockedCells.Length;

        int pairCount = usableCells / 2;

        for (int i = 0; i < pairCount; i++)
        {
            int type = Random.Range(0, spriteDatabase.sprites.Length);
            availableTypes.Add(type);
            availableTypes.Add(type);
        }

        for (int i = 0; i < availableTypes.Count; i++)
        {
            int rnd = Random.Range(i, availableTypes.Count);
            (availableTypes[i], availableTypes[rnd]) = (availableTypes[rnd], availableTypes[i]);
        }

        int index = 0;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (IsBlocked(level.blockedCells, r, c))
                    continue;

                int type = availableTypes[index++];

                GameObject go = Instantiate(tilePrefab, gridRoot);
                RectTransform rt = go.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(c * cellSize, -r * cellSize);

                Tile tile = go.GetComponent<Tile>();
                tile.Init(this, type, r, c, spriteDatabase.GetSprite(type));

                grid[r, c] = tile;
            }
        }
    }

    bool IsBlocked(Vector2Int[] blocks, int r, int c)
    {
        foreach (var b in blocks)
            if (b.x == r && b.y == c)
                return true;

        return false;
    }


    public bool HasTile(int r, int c)
    {
        if (r < 0 || c < 0 || r >= rows || c >= cols) return false;
        return grid[r, c] != null;
    }

    public void Remove(Tile t)
    {
        grid[t.row, t.col] = null;
        Destroy(t.gameObject, 0.1f);
    }

    public Tile GetTile(int r, int c)
    {
        if (r < 0 || c < 0 || r >= rows || c >= cols) return null;
        return grid[r, c];
    }

    public void Move(Tile t, int newRow, int newCol)
    {
        grid[t.row, t.col] = null;

        t.row = newRow;
        t.col = newCol;

        grid[newRow, newCol] = t;

        RectTransform rt = t.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(
            newCol * cellSize,
            -newRow * cellSize
        );
    }
    public bool IsEmpty()
    {
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (grid[r, c] != null)
                    return false;

        return true;
    }

    public void Clear()
    {
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r, c] != null)
                    Destroy(grid[r, c].gameObject);

                grid[r, c] = null;
            }
        }
    }

    public bool HasValidMatch()
    {
        List<Tile> tiles = new List<Tile>();

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r, c] != null)
                    tiles.Add(grid[r, c]);
            }
        }

        for (int i = 0; i < tiles.Count; i++)
        {
            for (int j = i + 1; j < tiles.Count; j++)
            {
                if (tiles[i].type == tiles[j].type &&
                    HasPath(tiles[i], tiles[j]))
                {
                    return true;
                }
            }
        }

        return false;
    }

    public void EnsurePlayableBoard()
    {
        int safety = 0;

        while (!HasValidMatch())
        {
            Debug.Log("Dead board detected → reshuffling");
            Reshuffle();

            safety++;
            if (safety > 10)
            {
                Debug.LogError("Failed to generate a playable board");
                break;
            }
        }
    }


    public bool HasPath(Tile start, Tile end)
    {
        bool[,] visited = new bool[rows, cols];
        Queue<Vector2Int> q = new Queue<Vector2Int>();

        q.Enqueue(new Vector2Int(start.row, start.col));
        visited[start.row, start.col] = true;

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        while (q.Count > 0)
        {
            Vector2Int cur = q.Dequeue();

            for (int i = 0; i < 4; i++)
            {
                int nr = cur.x + dr[i];
                int nc = cur.y + dc[i];

                if (nr < 0 || nc < 0 || nr >= rows || nc >= cols)
                    continue;

                if (visited[nr, nc])
                    continue;

                if (nr == end.row && nc == end.col)
                    return true;

                if (grid[nr, nc] == null)
                {
                    visited[nr, nc] = true;
                    q.Enqueue(new Vector2Int(nr, nc));
                }
            }
        }

        return false;
    }

    public void Reshuffle()
    {
        List<int> types = new List<int>();

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r, c] != null)
                {
                    types.Add(grid[r, c].type);
                    Destroy(grid[r, c].gameObject);
                    grid[r, c] = null;
                }
            }
        }

        for (int i = 0; i < types.Count; i++)
        {
            int rnd = Random.Range(i, types.Count);
            (types[i], types[rnd]) = (types[rnd], types[i]);
        }

        int index = 0;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (index >= types.Count) return;

                GameObject go = Instantiate(tilePrefab, gridRoot);
                RectTransform rt = go.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(c * cellSize, -r * cellSize);

                Tile tile = go.GetComponent<Tile>();
                tile.Init(this, types[index], r, c, spriteDatabase.GetSprite(types[index]));

                grid[r, c] = tile;
                index++;
            }
        }
    }



}
