using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "TileRegistry", menuName = "Game/Tile Registry")]
public class TileRegistry : ScriptableObject
{
    [System.Serializable]
    public struct tileAssetType
    {
        public string key;          // p.ej. "Water", "Lava", "SpawnGoblin"
        public TileBase tile;       // Tile/RuleTile/AnimatedTile…
        public GameObject prefab;   // opcional, para mobs/props
    }

    public tileAssetType[] entries;

    // Diccionarios en runtime (no serializados)
    private Dictionary<string, TileBase> _tiles;
    private Dictionary<string, GameObject> _prefabs;
    private Dictionary<TileBase, string> _keyByTile;

    public void BuildCaches()
    {
        if (_tiles != null) return;

        _tiles     = new Dictionary<string, TileBase>();
        _prefabs   = new Dictionary<string, GameObject>();
        _keyByTile = new Dictionary<TileBase, string>();

        foreach (var e in entries)
        {
            if (string.IsNullOrWhiteSpace(e.key)) continue;

            if (e.tile)
            {
                _tiles[e.key] = e.tile;
                // clave reversa: de TileBase -> key
                if (!_keyByTile.ContainsKey(e.tile))
                    _keyByTile.Add(e.tile, e.key);
            }
            if (e.prefab) _prefabs[e.key] = e.prefab;
        }
    }

    public bool TryGetKeyByTile(TileBase tile, out string key)
    {
        BuildCaches();
        if (tile == null) { key = null; return false; }
        return _keyByTile.TryGetValue(tile, out key);
    }

    public bool TryGetTile(string key, out TileBase tile)
    {
        BuildCaches();
        return _tiles.TryGetValue(key, out tile);
    }

    public bool TryGetPrefab(string key, out GameObject prefab)
    {
        BuildCaches();
        return _prefabs.TryGetValue(key, out prefab);
    }
}