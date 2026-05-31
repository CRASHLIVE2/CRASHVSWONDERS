using UnityEngine;
using UnityEngine.Tilemaps;

public enum TileDirection
{
    None,
    Up,
    Down,
    Left,
    Right
}

[CreateAssetMenu(menuName = "Tiles/Directional Tile", fileName = "DirectionalTile")]
public class DirectionalTile : Tile
{
    public TileDirection direction = TileDirection.None;
}
