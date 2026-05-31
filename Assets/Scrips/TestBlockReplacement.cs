using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapSpawner : MonoBehaviour
{
    //-----------------------------------------------------------

    [System.Serializable] //Esto es nesesario para mostrar la nueva Struct en el inspector, porque unity no sabe interpretar structs que no sean las suyas por defecto
    public struct TileToPrefab
    {
        public TileBase tile; //Bolque o color a remplazar, Su asset de tile
        public GameObject prefab; //Gameobject que remplazara el Bloque especifico 

    }
    //------------------------------------------------------------

    private Tilemap TilemapComponent;   // Referencia del componente tilemap en el gameobject
    public List<TileToPrefab> mappings = new();
    public bool clearAfterSpawn = true; // bool que decide si se debe borrar el boque o tile al instanciar el prefab
    public Transform parentForSpawns;   // opcional

    void Awake() {
        TilemapComponent = GetComponent<Tilemap>();    
    } 

    void Start() => SpawnFromTiles();

    public void SpawnFromTiles()
    {
        if (TilemapComponent == null) TilemapComponent = GetComponent<Tilemap>();

        var bounds = TilemapComponent.cellBounds; //variable que guarda las posiciones de cada tile o cuadro  

        foreach (var pos in bounds.allPositionsWithin) //Recorre cada celda del tilemap
        {
            var tile = TilemapComponent.GetTile(pos); //busca si en posicion actual hay un tile, si es asi lo guarda

            if (tile == null) continue; // Si no hay un tile en esa celda salta este ciclo

            foreach (var m in mappings) 
            {
                if (tile == m.tile && m.prefab != null) //Verifica si el tile que hay es igual al que esta en la estructura, y comprueba que tambien exista un gameobject
                {
                    Vector3 world = TilemapComponent.GetCellCenterWorld(pos); //Guarda la posicion en el mundo de la posicion del tile  

                    Instantiate(m.prefab, world, Quaternion.identity, parentForSpawns); // Crea el gameobject

                    if (clearAfterSpawn) TilemapComponent.SetTile(pos, null); //elimina el tile
                    
                    break;
                }
            }
        }
    }
}
