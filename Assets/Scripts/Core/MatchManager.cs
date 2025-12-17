using UnityEngine;

public class MatchManager : MonoBehaviour
{
    public GridManager grid;

    private UIManager ui;
    private GravityManager gravity;
    private LevelManager levelManager;
    private AudioManager audioManager;

    Tile first;
    Tile second;

    void Awake()
    {
        ui = FindObjectOfType<UIManager>();
        gravity = FindObjectOfType<GravityManager>();
        levelManager = FindObjectOfType<LevelManager>();
        audioManager = AudioManager.Instance;
    }

    public void OnTileClicked(Tile tile)
    {
        if (first == null)
        {
            first = tile;
            return;
        }

        second = tile;


        if (first != second &&
            first.type == second.type &&
            grid.HasPath(first, second))
        {
            audioManager?.Play(audioManager.match);

            grid.Remove(first);
            grid.Remove(second);

            ui?.AddMatch();
            gravity?.ApplyGravity();
            grid.EnsurePlayableBoard();

            // if (!grid.HasValidMatch())
            // {
            //     Debug.Log("No valid moves → reshuffling");
            //     grid.Reshuffle();
            // }

            levelManager?.CheckLevelComplete();
        }


        first = null;
        second = null;
    }
}
