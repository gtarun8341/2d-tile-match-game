using UnityEngine;

[CreateAssetMenu(
    fileName = "TileSpriteDatabase",
    menuName = "Game Data/Tile Sprite Database"
)]
public class TileSpriteDatabase : ScriptableObject
{
    public Sprite[] sprites;

    public Sprite GetSprite(int type)
    {
        if (type < 0 || type >= sprites.Length)
            return null;

        return sprites[type];
    }
}
