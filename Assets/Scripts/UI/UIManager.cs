using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI matchesText;
    public TextMeshProUGUI levelText;

    int matches = 0;

    void Start()
    {
        UpdateMatches();
        UpdateLevel(1);
    }

    public void AddMatch()
    {
        matches++;
        UpdateMatches();
    }

    public void ResetMatches()
    {
        matches = 0;
        UpdateMatches();
    }

    void UpdateMatches()
    {
        matchesText.text = "Matches: " + matches;
    }

    public void UpdateLevel(int level)
    {
        levelText.text = "Level: " + level;
    }
}
