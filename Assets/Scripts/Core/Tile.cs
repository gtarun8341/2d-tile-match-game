using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{
    public int type;
    public int row;
    public int col;
    public Image icon;

    private GridManager grid;
    private MatchManager match;
    private AudioManager audioManager;


    void Awake()
    {
        match = FindObjectOfType<MatchManager>();
        audioManager = AudioManager.Instance;

    }

    public void Init(GridManager g, int t, int r, int c, Sprite sprite)
    {
        grid = g;
        type = t;
        row = r;
        col = c;
        icon.sprite = sprite;
    }


    public bool IsFree()
    {
        return true;
    }

    public void OnTileClick()
    {
        audioManager?.Play(audioManager.tileSelect);

        Debug.Log($"Clicked tile [{row},{col}] type {type}");
        match.OnTileClicked(this);
    }

}
