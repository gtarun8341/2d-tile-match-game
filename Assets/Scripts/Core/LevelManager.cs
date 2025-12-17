using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GridManager grid;

    public LevelData[] levels;
    public int currentLevel = 0;

    public GameObject levelCompletePanel;
    public GameObject youWinPanel;
    private AudioManager audioManager;

    void Awake()
    {
        audioManager = AudioManager.Instance;
    }
    void Start()
    {
        levelCompletePanel.SetActive(false);
        youWinPanel.SetActive(false);

        LoadLevel(currentLevel);
    }

    void LoadLevel(int index)
    {

        levelCompletePanel.SetActive(false);
        youWinPanel.SetActive(false);

        grid.Clear();

        LevelData level = levels[index];
        grid.BuildRandom(level);
        grid.EnsurePlayableBoard();

        UIManager ui = FindObjectOfType<UIManager>();
        ui.UpdateLevel(index + 1);
        ui.ResetMatches();
    }

    public void CheckLevelComplete()
    {
        if (!grid.IsEmpty())
            return;

        levelCompletePanel.SetActive(false);
        youWinPanel.SetActive(false);


        if (currentLevel >= levels.Length - 1)
        {
            audioManager?.Play(audioManager.gameWin);
            youWinPanel.SetActive(true);
        }
        else
        {
            audioManager?.Play(audioManager.levelComplete);
            levelCompletePanel.SetActive(true);
        }

    }


    public void LoadNextLevel()
    {
        levelCompletePanel.SetActive(false);

        currentLevel++;

        if (currentLevel >= levels.Length)
        {
            youWinPanel.SetActive(true);
            return;
        }

        LoadLevel(currentLevel);
    }


    public void RestartGame()
    {
        youWinPanel.SetActive(false);
        currentLevel = 0;
        LoadLevel(currentLevel);
    }
}
