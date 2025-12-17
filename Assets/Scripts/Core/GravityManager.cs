using UnityEngine;

public class GravityManager : MonoBehaviour
{
    public GridManager grid;

    public void ApplyGravity()
    {
        for (int c = 0; c < grid.cols; c++)
        {
            for (int r = grid.rows - 1; r >= 0; r--)
            {
                if (!grid.HasTile(r, c))
                {
                    for (int rr = r - 1; rr >= 0; rr--)
                    {
                        if (grid.HasTile(rr, c))
                        {
                            Tile t = grid.GetTile(rr, c);
                            grid.Move(t, r, c);
                            break;
                        }
                    }
                }
            }
        }
    }
}
