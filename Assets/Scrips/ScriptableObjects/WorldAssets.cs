using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "WorldAssets", menuName = "Scriptable Objects/WorldAssets")]
public class WorldAssets : ScriptableObject
{
    public TileBase WorldDefaultBlock;
    public GameObject StartDoor;
    public GameObject ExitDoor;
}
