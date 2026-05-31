using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;

public class GM_CreateLevel : MonoBehaviour
{
    //222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222
    public enum Direction { Left, Right, Down, Up } 
    public enum GenerationType { Cave, Snake }
    public enum ChunkType { None, Main, Extra, Shop }
    /// "Cave es una generacion tipo spelunky" 
    /// "Snake comienza en un punto y fluye sin limitar la zona pero Se establece la cantidad de chunks que puede crear

    public struct ChunkPropierties /// Propiedades de un chunk
    {
        public Vector2Int Position;
        public Direction? CameFrom;
        public Direction? GoTo;
        public bool ChunkLoaded;
        public ChunkType Type;
        public bool IsStartChunk;
        public bool IsExitChunk;
    }
    public TileRegistry tilesToReplace;
    public WorldAssets worldData;
    public GameObject NewPlayer;

    [Header("Masters Tilemaps")]
    //Referencias a tilemaps Existences
    public Tilemap Solid_TM;
    public Tilemap Entities_TM;
    public Tilemap ProceduralBlocks_TM;

    [Header("Catálogo de prefabs de chunk")]
    //Chunks a generar o crear
    public GameObject[] StartChunks;
    public GameObject[] ExitChunks;
    public GameObject[] PathChunks;
    public GameObject[] TreasureChunks;
    public GameObject[] ShopChunks;

    [Header("Configuracion de generacion")]
    public GenerationType LevelGenerationType;
    public Vector2Int GridSize;
    public int chunkSize = 12;
    public int seed = 0;

    [Header("Pesos direccionales (mayor => más probable)")] ///Variables de pesos, esta aumentan la probabilidad de que un siguiente chunk generado se incline mas hacia una direccion
    public int wLeft = 1;
    public int wRight = 1;
    public int wDown = 3;
    public int wUp = 0; 

    [Header("Variables Internas no relevantes")]
    public int maxStepsSafety = 1_000; ///Intentos maximos en un ciclo para evitar bucle infinito
    private Vector3 TileOffset = new Vector3(0.5f, 0.5f, 0);
    bool LeftIsValid;
    bool RightIsValid;
    bool UpIsValid;
    bool DownIsValid;
    private ChunkPropierties[,] GridArea;
    private Stack<Vector2Int> pathStack = new Stack<Vector2Int>(); /// Es una lista en la que se guardan las coordenadas del camino generado en orden
    private List<Vector2Int> finalPath = new List<Vector2Int>(); /// Lista que guarda las coordenadas del camino definitivo
    private List<Vector2Int> NonPathChunks = new List<Vector2Int>(); /// Lista que guarda las coordenadas de los chunks que no forman parte del camino
    private Vector2Int CurrentChunkPos;
    [SerializeField] private int usedSeed;
    private bool generated;
    private readonly Dictionary<string, Tilemap> ctm_Cache = new();
    bool ErrorGeneration = false;
    string Errortype = "Sin causa exacta";
    Vector2 prevchunk;

    GameObject Test1;
    GameObject Test2;

    //222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222222

    // Ejecucion
    void Awake()
    {
        BuildTilemapCache();
        SetAllowedDirections();

        GenerateLevelMap(LevelGenerationType);

        /// Muestra ruta en consola
        Debug.Log("Ruta final (start->end): " + string.Join(" -> ", finalPath));
        Debug.Log("Chunks totales generados: " + finalPath.Count);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            ClearMap();
        }
    }
    // Funciones Importantes
    void SetAllowedDirections() //Inicializar Que direcciones se pueden utilizar
    {
        LeftIsValid = (wLeft > 0) ? true : false;
        RightIsValid = (wRight > 0) ? true : false;
        UpIsValid = (wUp > 0) ? true : false;
        DownIsValid = (wDown > 0) ? true : false;
    }
    void GenerateLevelMap(GenerationType g) // Funcion que crea el mapa nivel
    {
        SetGameSeed();

        switch (g)
        {
            case GenerationType.Cave:
                GenerateCaveMap();
                break;
            case GenerationType.Snake:
                Debug.Log("Snake Generation");
                break;
        }

        if (!generated) Debug.LogWarning("No se pudo generar ruta (ajusta pesos/seed).");
    }
    private void SetChunks() // Coloca los Chunks
    {
        for (int y = 0; y < GridSize.y; y++)
        {
            for (int x = 0; x < GridSize.x; x++)
            {
                var baseOffset = new Vector3Int(x * chunkSize, y * chunkSize, 0); //variable para ayudar a posicionar los chunks en las coordenadas correctas en el Grid
                BakeChunkIntoMaster(SelectChunkToPlace(GridArea[x,y]), baseOffset, GridArea[x,y]); 
            }
        }
    }
    void BakeChunkIntoMaster(GameObject chunkPrefab, Vector3Int baseOffset, ChunkPropierties chunkvalues) // Crea temporalmente un chunk en la escena, copia sus tiles para pasarlos a los tiles maestros con offset y lo destruye.
    {
        var inst = Instantiate(chunkPrefab, Vector3.zero, Quaternion.identity); //Crea un prefab del Chunk y lo guarda para eliminarlo mas tarde de la escena
        var srcMaps = inst.GetComponentsInChildren<Tilemap>(includeInactive: true);// Obtiene todos los Tilemaps hijos del prefab del chunk

        foreach (var src in srcMaps) //Recorre todos los tilemaps encontrados
        {
            /// Elegimos hacia que Tilemap Maestro se va a colocar
            Tilemap MasterTile = GetDestinationByName(src.name);
            if (MasterTile == null) continue;

            /// Recorremos el área útil del Tilemap del prefab
            var bounds = src.cellBounds;

            foreach (var pos in bounds.allPositionsWithin)
            {
                var tile = src.GetTile(pos); //se guarda el tile del chunk en una variable
                if (tile == null) continue;

                var MasterTileCellPos = pos + baseOffset;

                if (tilesToReplace != null && tilesToReplace.TryGetKeyByTile(tile, out var key))
                {
                    switch (key)
                    {
                        case "StartTile":
                            Test1 = Instantiate(worldData.StartDoor, MasterTileCellPos + TileOffset , Quaternion.identity);
                            var player = GameObject.FindGameObjectWithTag("Player");
                            if (player != null)
                            {
                                player.transform.position = MasterTileCellPos + TileOffset;
                            }
                            else
                            {
                                Instantiate(NewPlayer, MasterTileCellPos + TileOffset, Quaternion.identity);
                            }
                                continue; 

                        case "EndTile":
                            Test2 = Instantiate(worldData.ExitDoor, MasterTileCellPos + TileOffset , Quaternion.identity);
                            continue;

                        case "MonsterTile":

                            continue;

                        case "TreasureTile":

                            continue;

                        case "ShopItem":

                            continue;

                        case "DefaultBlock":

                            tile = worldData.WorldDefaultBlock;
                                MasterTile.SetTile(MasterTileCellPos, tile);
                                MasterTile.SetTransformMatrix(MasterTileCellPos, src.GetTransformMatrix(pos));
                                MasterTile.SetTileFlags(MasterTileCellPos, TileFlags.None); 
                                MasterTile.SetColor(MasterTileCellPos, src.GetColor(pos));
                            continue;

                        case "LeftBlock":

                            if (chunkvalues.GoTo == Direction.Left || chunkvalues.CameFrom == Direction.Left)
                            {
                                continue;
                            }
                            else
                            {
                                tile = worldData.WorldDefaultBlock;
                                MasterTile.SetTile(MasterTileCellPos, tile);
                                MasterTile.SetTransformMatrix(MasterTileCellPos, src.GetTransformMatrix(pos));
                                MasterTile.SetTileFlags(MasterTileCellPos, TileFlags.None); 
                                MasterTile.SetColor(MasterTileCellPos, src.GetColor(pos));
                            }
                            continue;

                        case "RightBlock":

                            if (chunkvalues.GoTo == Direction.Right || chunkvalues.CameFrom == Direction.Right)
                            {
                                continue;
                            }
                            else
                            {
                                tile = worldData.WorldDefaultBlock;
                                MasterTile.SetTile(MasterTileCellPos, tile);
                                MasterTile.SetTransformMatrix(MasterTileCellPos, src.GetTransformMatrix(pos));
                                MasterTile.SetTileFlags(MasterTileCellPos, TileFlags.None); 
                                MasterTile.SetColor(MasterTileCellPos, src.GetColor(pos));
                            }
                            continue;

                        case "UpBlock":

                            if (chunkvalues.GoTo == Direction.Up || chunkvalues.CameFrom == Direction.Up)
                            {
                                continue;
                            }
                            else
                            {
                                tile = worldData.WorldDefaultBlock;
                                MasterTile.SetTile(MasterTileCellPos, tile);
                                MasterTile.SetTransformMatrix(MasterTileCellPos, src.GetTransformMatrix(pos));
                                MasterTile.SetTileFlags(MasterTileCellPos, TileFlags.None); 
                            }
                            continue;

                        case "DownBlock":

                            if (chunkvalues.GoTo == Direction.Down || chunkvalues.CameFrom == Direction.Down)
                            {
                                continue;
                            }
                            else
                            {
                                tile = worldData.WorldDefaultBlock;
                                MasterTile.SetTile(MasterTileCellPos, tile);
                                MasterTile.SetTransformMatrix(MasterTileCellPos, src.GetTransformMatrix(pos));
                                MasterTile.SetTileFlags(MasterTileCellPos, TileFlags.None);
                                MasterTile.SetColor(MasterTileCellPos, src.GetColor(pos));
                            }
                            continue;
                    }
                }

                // Copiamos las propiedades del tile del prefab y lo colocamos en el del Tilemap Mestro
                MasterTile.SetTile(MasterTileCellPos, tile);
                MasterTile.SetTransformMatrix(MasterTileCellPos, src.GetTransformMatrix(pos));
                MasterTile.SetTileFlags(MasterTileCellPos, TileFlags.None); 
                MasterTile.SetColor(MasterTileCellPos, src.GetColor(pos));
                
            }
            AssertChunkSize(src);
        }
        Destroy(inst);
    }
    
    // Funciones de generacion
    private void GenerateCaveMap() // Generacion tipo cueva
    {
        if (wUp != 0)
        {
            wUp = 0; //En la generacion tipo cueva no pueden generarce chunks de camino hacia arriba por ende se setea a 0, para no generar camino en esa direccion
            SetAllowedDirections();
        }
        //Se establecem las propiedades por defecto de cada chunk -+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+

        GridArea = new ChunkPropierties[GridSize.x, GridSize.y];
        for (int y = 0; y < GridSize.y; y++)
            for (int x = 0; x < GridSize.x; x++)
                GridArea[x, y] = new ChunkPropierties { Position = new Vector2Int(x, y), Type = ChunkType.None };

        // -+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+

        // Se selecciona de manera aleatoria el chunk de inicio /_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/

        int startX = UnityEngine.Random.Range(0, GridSize.x);
        CurrentChunkPos = new Vector2Int(startX, GridSize.y - 1);

        var startChunk = GridArea[CurrentChunkPos.x, CurrentChunkPos.y];

        startChunk.ChunkLoaded = true;
        startChunk.Type = ChunkType.Main;
        GridArea[CurrentChunkPos.x, CurrentChunkPos.y] = startChunk;
        

        pathStack.Push(CurrentChunkPos); /// Guarda la coordenada

        // /_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_//_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/

        //Comienza la generacion del camino

        int steps = 0;
        while (steps++ < maxStepsSafety)
        {
            bool randomBool = false;

            List<Direction> AvailableDirections = GetAvailableDirections(CurrentChunkPos); /// Se optienen las direcciones disponibles

            // Finalizacion de la generacion --------------------------------------------------------------------------------

            if (CurrentChunkPos.y == 0) /// alcanzó última fila = End
            {
                bool TempBool;
                if (AvailableDirections.Count != 0)
                {
                    TempBool = UnityEngine.Random.value < 0.5f;
                    randomBool = TempBool;
                }
                else
                {
                    randomBool = true;
                }
            }

            if (randomBool) /// Condicion que al cumplirse termine la generacion
            {
                Cave_BuildFinalPath();
                Cave_CleanNonPathChunks();
                TryToPlaceSpecialChunks();
                Cave_FillRemainingChunks();
                SetChunks();

                generated = true;

                if (ErrorGeneration)
                {
                    Debug.Log("Se Hubo un error en la generacion, Motivo: " + Errortype);
                    //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                }
                break;
            }
            // ---------------------------------------------------------------------------------------------------------------

            // establecer la siguiente direccion +-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-++-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+

            if (AvailableDirections.Count == 0) /// si no hay direcciones disponibles en el chunk actual, se entra en esta condicional
            {
                pathStack.Pop();
                if (pathStack.Count == 0) break; /// sin solución con este start
                CurrentChunkPos = pathStack.Peek();
                ErrorGeneration = true;
                Errortype = "Error 0 - Se comenzo en un chunk sin salida";
                continue;
            }

            Direction chosen = SelectDirectionBasedOnWeight(AvailableDirections); /// Direccion elegida

            Vector2Int next = CurrentChunkPos + DirectionToDelta(chosen); /// Variable que representa la posicion del siguiente chunk

            // +-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-++-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-++-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+

            // set GoTo, CameFrom y otras propiedades del chunk actual /_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/

            var Set_GoToValue_FromChunk = GridArea[CurrentChunkPos.x, CurrentChunkPos.y];
            Set_GoToValue_FromChunk.GoTo = chosen;
            Set_GoToValue_FromChunk.Type = ChunkType.Main;
            GridArea[CurrentChunkPos.x, CurrentChunkPos.y] = Set_GoToValue_FromChunk;

            var Set_CameFrom_FromChunk = GridArea[next.x, next.y];
            Set_CameFrom_FromChunk.CameFrom = Opposite(chosen);
            Set_CameFrom_FromChunk.ChunkLoaded = true;
            Set_CameFrom_FromChunk.Type = ChunkType.Main;
            GridArea[next.x, next.y] = Set_CameFrom_FromChunk;

            prevchunk = CurrentChunkPos;
            CurrentChunkPos = next;
            pathStack.Push(CurrentChunkPos);

            // /_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/_\_/
        }

        //Funciones locales

        void Cave_BuildFinalPath() // Funcion que guarda en finalPath las coordenadas finales y establece el chunks de inicio y final
        {
            finalPath.Clear();

            foreach (var p in pathStack) finalPath.Insert(0, p); // invertir stack a lista start->end
            if (finalPath.Count > 0)
            {
                var StartChunk = GridArea[finalPath[0].x, finalPath[0].y];
                StartChunk.IsStartChunk = true;
                StartChunk.Type = ChunkType.Main;
                GridArea[StartChunk.Position.x, StartChunk.Position.y] = StartChunk;

                var ExitChunk = GridArea[finalPath[^1].x, finalPath[^1].y];
                ExitChunk.IsExitChunk = true;
                ExitChunk.Type = ChunkType.Main;
                GridArea[ExitChunk.Position.x, ExitChunk.Position.y] = ExitChunk;
            }
        }
        void Cave_CleanNonPathChunks() // Limpia los chunks que se generaron pero que no son parte del camino
        {
            // Convertimos la ruta final en un HashSet para búsquedas rápidas
            var pathSet = new HashSet<Vector2Int>(finalPath);
            int ChunksCleaned = 0;

            for (int y = 0; y < GridSize.y; y++)
            {
                for (int x = 0; x < GridSize.x; x++)
                {
                    // Si este chunk está cargado pero no forma parte del camino limpiarlo
                    if (GridArea[x, y].ChunkLoaded && !pathSet.Contains(new Vector2Int(x, y)))
                    {
                        var chunk = GridArea[x, y];
                        chunk.ChunkLoaded = false;
                        chunk.CameFrom = null;
                        chunk.GoTo = null;
                        chunk.Type = ChunkType.None;
                        GridArea[x, y] = chunk;

                        NonPathChunks.Add(new Vector2Int(x, y));

                        ChunksCleaned++; // solo una variable para debugear
                    }
                }
            }

            Debug.Log("Chunks fuera del camino limpiados: " + ChunksCleaned);
        }
        void Cave_FillRemainingChunks()
        {
            NonPathChunks.Clear();
            for (int y = 0; y < GridSize.y; y++)
                for (int x = 0; x < GridSize.x; x++)
                {
                    var c = GridArea[x, y];
                    if (!c.ChunkLoaded)
                    {
                        c.ChunkLoaded = true;
                        c.Type = ChunkType.Extra;
                        GridArea[x, y] = c;
                    }
                }
        }

    }
    bool TryToPlaceSpecialChunks()
    {
        var candidates = new List<Vector2Int>();
        var pathSet = new HashSet<Vector2Int>(finalPath);

        foreach (var p in finalPath)
        {
            // vecinos laterales
            Vector2Int LeftChunk  = new Vector2Int(p.x - 1, p.y);
            Vector2Int RightChunk = new Vector2Int(p.x + 1, p.y);

            void Cave_TryAdd(Vector2Int CurrentChunk)
            {
                if (CurrentChunk.x < 0 || CurrentChunk.x >= GridSize.x || CurrentChunk.y < 0 || CurrentChunk.y >= GridSize.y) return;

                if (pathSet.Contains(CurrentChunk)) return;       

                var c = GridArea[CurrentChunk.x, CurrentChunk.y];

                if (c.Type != ChunkType.None) return;

                candidates.Add(CurrentChunk);
            }

            Cave_TryAdd(LeftChunk);
            Cave_TryAdd(RightChunk);
        }

        if (candidates.Count == 0)
        {
            Debug.Log("NO se pudo generar una tienda");
            return false;
        }
        int idx = UnityEngine.Random.Range(0, candidates.Count);
        var pos = candidates[idx];

        var chunk = GridArea[pos.x, pos.y];
        chunk.Type = ChunkType.Shop;
        chunk.ChunkLoaded = true; 
        GridArea[pos.x, pos.y] = chunk;
        Debug.Log("Se genero una tienda");

        return true;
    }
    Tilemap GetDestinationByName(string srcName) => ctm_Cache.TryGetValue(srcName, out var tm) ? tm : null; // Mapea el nombre del Tilemap del prefab al Tilemap maestro correspondiente.

    // Otras funciones
    private void BuildTilemapCache() // funcion que crea elementos en un diccionario (key y value), se guardaran los chunks temporalmente para colocarlos en el MasterTile
    {
        ctm_Cache.Clear();

        ctm_Cache["Solid_TM"] = Solid_TM;
        ctm_Cache["ProceduralBlocks_TM"] = ProceduralBlocks_TM;
        ctm_Cache["Entities_TM"] = Entities_TM;
    }
    private void SetGameSeed() // Funcion que escoge una semilla, Si la semilla = 0, La semilla sera aleatoria
    {
        usedSeed = (seed == 0) ? Environment.TickCount : seed;
        UnityEngine.Random.InitState(usedSeed);
        Debug.Log($"Seed usada: {usedSeed}");
    }    
    List<Direction> GetAvailableDirections(Vector2Int pos) // Funcion que Obtiene las firecciones disponibles
    {
        var DirectionsList = new List<Direction>(3);

        // Left
        if (pos.x > 0 && LeftIsValid)
        {
            var clc = new Vector2Int(pos.x - 1, pos.y); /// se guarda el chunks que esta a la izquierda del chunk actual

            /// comprueba que el chunk izquierdo no este ocupado, si no lo esta se guarda como una direccion disponible
            if (!GridArea[clc.x, clc.y].ChunkLoaded) DirectionsList.Add(Direction.Left);
        }
        // Right
        if (pos.x < GridSize.x - 1 && RightIsValid)
        {
            var crc = new Vector2Int(pos.x + 1, pos.y); /// se guarda el chunks que esta a la derecha del chunk actual

            /// comprueba que el chunk derecho no este ocupado, si no lo esta se guarda como una direccion disponible
            if (!GridArea[crc.x, crc.y].ChunkLoaded) DirectionsList.Add(Direction.Right);
        }
        // Down (permitido en cave)
        if (pos.y > 0 && DownIsValid)
        {
            var cdc = new Vector2Int(pos.x, pos.y - 1); /// se guarda el chunks que esta abajo del chunk actual

            /// comprueba que el chunk de abajo no este ocupado, si no lo esta se guarda como una direccion disponible
            if (!GridArea[cdc.x, cdc.y].ChunkLoaded) DirectionsList.Add(Direction.Down);
        }
        // Up
        if (pos.y < GridSize.y -1 && UpIsValid)
        {
            var cuc = new Vector2Int(pos.x, pos.y + 1); /// se guarda el chunks que esta abajo del chunk actual

            /// comprueba que el chunk de abajo no este ocupado, si no lo esta se guarda como una direccion disponible
            if (!GridArea[cuc.x, cuc.y].ChunkLoaded) DirectionsList.Add(Direction.Up);
        }

        var c = GridArea[pos.x, pos.y];
        // Si un chunk viene por ejemplo de la izquierda el siguiente chunk tambien tendra como direccion disponible la izquierda,
        //entonces la siguiente condicional elimina la direccion de la que viene el ultimo chunk si esta esta disponible, porque ya esta ocupado
        if (c.CameFrom.HasValue)
        {
            DirectionsList.Remove(c.CameFrom.Value); // elimina la direccion que ya esta ocupada
        }

        return DirectionsList;
    }
    Direction SelectDirectionBasedOnWeight(List<Direction> options) //funcion que elige una direccion aleatoria basado en los pesos
    {
        int total = 0;

        foreach (var d in options) total += GetWeightOfDirection(d); //ciclo donde se suman los pesos de las direcciones disponibles

        int pick = UnityEngine.Random.Range(0, total); // se selecciona un numero aleatorio

        int acc = 0;

        foreach (var d in options) // Bucle que selecciona otro numero aleatorio
        {
            acc += GetWeightOfDirection(d);
            if (pick < acc) return d; // si el primer numero es menor que el segundo retorna la direccion seleccionada
        }
        return options[options.Count - 1]; // si no se selecciona alguno, se selecciona eel ultimo
    }
    int GetWeightOfDirection(Direction d) // funcion que devuelve el peso de X direccion
    {
        switch (d)
        {
            case Direction.Left: return wLeft;
            case Direction.Right: return wRight;
            case Direction.Down: return wDown;
            case Direction.Up: return wUp;
        }
        return 1;
    }
    static Vector2Int DirectionToDelta(Direction d) //Guarda la direccion donde se debe generar el siguiente chunk
    {
        switch (d)
        {
            case Direction.Left: return new Vector2Int(-1, 0);
            case Direction.Right: return new Vector2Int(1, 0);
            case Direction.Down: return new Vector2Int(0, -1);
            case Direction.Up:  return new Vector2Int( 0,1);
        }
        return Vector2Int.zero;
    }
    static Direction Opposite(Direction d) // Funcion que regresa una direccion contraria
    {
        switch (d)
        {
            case Direction.Left:
                return Direction.Right;
            case Direction.Right:
                return Direction.Left;
            case Direction.Down:
                return Direction.Up;
            case Direction.Up:
                return Direction.Down;
            default:
                return d;
        }
    }
    GameObject SelectChunkToPlace(ChunkPropierties chunk) //Selecciona un prefab de chunks aleatorio para colocar, el chunk se generara en base a el tipo de chunk
    {
        GameObject chunkSeleccionado;
        
        switch (chunk.Type)
        {
            case ChunkType.Main:

                if (chunk.IsStartChunk && StartChunks != null)
                {
                    chunkSeleccionado = StartChunks[UnityEngine.Random.Range(0, StartChunks.Length)];
                    return chunkSeleccionado;
                }
                else if (chunk.IsExitChunk && ExitChunks != null)
                {
                    chunkSeleccionado = ExitChunks[UnityEngine.Random.Range(0, ExitChunks.Length)];
                    return chunkSeleccionado;
                }
                else
                {
                    chunkSeleccionado = PathChunks[UnityEngine.Random.Range(0, PathChunks.Length)];
                    return chunkSeleccionado;
                }

            case ChunkType.Shop:

                chunkSeleccionado = ShopChunks[UnityEngine.Random.Range(0, ShopChunks.Length)];
                return chunkSeleccionado;

            case ChunkType.Extra:

                //if (UnityEngine.Random.Range(0, 10) > 2) chunkSeleccionado = PathChunks[UnityEngine.Random.Range(0, PathChunks.Length)];

                //else 
                chunkSeleccionado = TreasureChunks[UnityEngine.Random.Range(0, TreasureChunks.Length)];

                return chunkSeleccionado;

            default:
                Debug.Log("Error al colocar pieza");
                chunkSeleccionado = PathChunks[UnityEngine.Random.Range(0, PathChunks.Length)];
                return chunkSeleccionado;
        }
    }

    // Funciones de debug000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000
    void ClearMap()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    void AssertChunkSize(Tilemap src)
    {
        var size = src.cellBounds.size;
        if (size.x != chunkSize || size.y != chunkSize)
            Debug.LogWarning($"Chunk '{src.name}' size {size} != {chunkSize}x{chunkSize}");
    }
    /*string DebugPathCoordinates(bool mode)
    {
        string templog = "XD";
        if (mode)
        {
            templog = CurrentChunkPos.ToString();
            return templog;
        }
        else { templog = "Se retrocedio al chunk anterior: " + prevchunk; return templog; }
        

    }*/
    void OnDrawGizmos()
    {
        var pathSet = new HashSet<Vector2Int>(finalPath);
        bool drawOnXY = true;

        if (GridArea == null) return;

        Vector3 CellPos(int x, int y) => drawOnXY ? new Vector3(x, y, 0f) : new Vector3(x, 0f, y);

        Vector3 CellSizeWire  = drawOnXY ? new Vector3(0.95f, 0.95f, 0.01f) : new Vector3(0.95f, 0.01f, 0.95f);
        Vector3 CellSizeSolid = drawOnXY ? new Vector3(0.9f, 0.9f, 0.01f) : new Vector3(0.9f, 0.02f, 0.9f);

        // celdas
        for (int y = 0; y < GridSize.y; y++)
        {
            for (int x = 0; x < GridSize.x; x++)
            {
                var pos = CellPos(x, y);

                // fondo wire
                Gizmos.color = new Color(0.6f, 0.6f, 0.6f, 0.3f);
                Gizmos.DrawWireCube(pos, CellSizeWire);

                // según tipo de chunk
                var chunk = GridArea[x, y];
                switch (chunk.Type)
                {
                    case ChunkType.Main:
                        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.4f);   // azul
                        break;
                    case ChunkType.Extra:
                        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.4f); //Rojo
                        break;
                    case ChunkType.Shop:
                        Gizmos.color = new Color(0.2f, 1f, 0.2f, 0.4f); //Verde
                        break;
                    default:
                        Gizmos.color = new Color(0.5f, 0.5f, 0.5f, 0.3f);   // gris
                        break;
                }

                // leve offset para evitar z-fighting
                var offset = drawOnXY ? Vector3.zero : Vector3.up * 0.05f;
                Gizmos.DrawCube(pos + offset, CellSizeSolid);
            }
        }

        // ruta final
        if (finalPath != null && finalPath.Count > 0)
        {
            Gizmos.color = Color.yellow;
            for (int i = 0; i < finalPath.Count; i++)
            {
                var p = finalPath[i];
                var pos = CellPos(p.x, p.y);
                Gizmos.DrawCube(pos, CellSizeSolid * 0.6f);

                if (i + 1 < finalPath.Count)
                {
                    var nextPos = CellPos(finalPath[i + 1].x, finalPath[i + 1].y);
                    Gizmos.DrawLine(pos, nextPos);
                }
            }

            // start / end
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(CellPos(finalPath[0].x, finalPath[0].y), 0.2f);
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(CellPos(finalPath[^1].x, finalPath[^1].y), 0.2f);
        }
    }
}
