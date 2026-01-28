using UnityEngine;
using UnityEditor;

namespace World
{
    public class WorldGenerator : MonoBehaviour
    {
        [Header("World Settings")]
        public int worldWidth = 20;
        public int worldHeight = 15;
        public float tileSize = 1f;
        
        [Header("Zone Prefabs")]
        public GameObject residentialZonePrefab;
        public GameObject educationalZonePrefab;
        public GameObject commercialZonePrefab;
        public GameObject sportsZonePrefab;
        public GameObject financialZonePrefab;
        
        [Header("Tile Sprites")]
        public Sprite grassSprite;
        public Sprite roadSprite;
        public Sprite buildingSprite;
        
        private ZoneType[,] worldGrid;
        
        void Start()
        {
            GenerateWorld();
        }
        
        void GenerateWorld()
        {
            worldGrid = new ZoneType[worldWidth, worldHeight];
            
            // Create a basic world layout
            CreateWorldLayout();
            
            // Instantiate zones
            InstantiateZones();
            
            Debug.Log("Mundo generado exitosamente");
        }
        
        void CreateWorldLayout()
        {
            // Define basic zone layout (5 zones arranged in a cross pattern)
            
            // Residential zone (center)
            CreateZoneInArea(7, 5, 6, 5, ZoneType.Residential);
            
            // Educational zone (top)
            CreateZoneInArea(7, 10, 6, 5, ZoneType.Educational);
            
            // Commercial zone (right)
            CreateZoneInArea(14, 5, 6, 5, ZoneType.Commercial);
            
            // Sports zone (bottom)
            CreateZoneInArea(7, 0, 6, 5, ZoneType.Sports);
            
            // Financial zone (left)
            CreateZoneInArea(0, 5, 6, 5, ZoneType.Financial);
            
            // Fill remaining with roads/empty
            FillEmptySpaces();
        }
        
        void CreateZoneInArea(int startX, int startY, int width, int height, ZoneType zoneType)
        {
            for (int x = startX; x < startX + width && x < worldWidth; x++)
            {
                for (int y = startY; y < startY + height && y < worldHeight; y++)
                {
                    if (x >= 0 && y >= 0)
                    {
                        worldGrid[x, y] = zoneType;
                    }
                }
            }
        }
        
        void FillEmptySpaces()
        {
            for (int x = 0; x < worldWidth; x++)
            {
                for (int y = 0; y < worldHeight; y++)
                {
                    if (worldGrid[x, y] == ZoneType.Residential && IsBorderTile(x, y))
                    {
                        // Create roads around zones
                        worldGrid[x, y] = (ZoneType)(-1); // Road
                    }
                }
            }
        }
        
        bool IsBorderTile(int x, int y)
        {
            return x == 0 || x == worldWidth - 1 || y == 0 || y == worldHeight - 1;
        }
        
        void InstantiateZones()
        {
            for (int x = 0; x < worldWidth; x++)
            {
                for (int y = 0; y < worldHeight; y++)
                {
                    Vector3 position = new Vector3(x * tileSize, y * tileSize, 0);
                    ZoneType zoneType = worldGrid[x, y];
                    
                    GameObject zoneObject = CreateZoneObject(zoneType, position);
                    if (zoneObject != null)
                    {
                        zoneObject.transform.SetParent(transform);
                    }
                }
            }
        }
        
        GameObject CreateZoneObject(ZoneType zoneType, Vector3 position)
        {
            GameObject prefab = null;
            
            switch (zoneType)
            {
                case ZoneType.Residential:
                    prefab = residentialZonePrefab;
                    break;
                case ZoneType.Educational:
                    prefab = educationalZonePrefab;
                    break;
                case ZoneType.Commercial:
                    prefab = commercialZonePrefab;
                    break;
                case ZoneType.Sports:
                    prefab = sportsZonePrefab;
                    break;
                case ZoneType.Financial:
                    prefab = financialZonePrefab;
                    break;
            }
            
            if (prefab != null)
            {
                return Instantiate(prefab, position, Quaternion.identity);
            }
            else
            {
                // Create default tile
                return CreateDefaultTile(position);
            }
        }
        
        GameObject CreateDefaultTile(Vector3 position)
        {
            GameObject tile = new GameObject("DefaultTile");
            tile.transform.position = position;
            
            SpriteRenderer renderer = tile.AddComponent<SpriteRenderer>();
            renderer.sprite = grassSprite;
            renderer.sortingOrder = 0;
            
            // Add collider for player interaction
            BoxCollider2D collider = tile.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            
            return tile;
        }
        
        // Utility method to get zone at position
        public ZoneType GetZoneAtPosition(Vector3 worldPosition)
        {
            int x = Mathf.FloorToInt(worldPosition.x / tileSize);
            int y = Mathf.FloorToInt(worldPosition.y / tileSize);
            
            if (x >= 0 && x < worldWidth && y >= 0 && y < worldHeight)
            {
                return worldGrid[x, y];
            }
            
            return ZoneType.Residential; // Default
        }
        
        // Get zone center position
        public Vector3 GetZoneCenter(ZoneType zoneType)
        {
            // Find center of first occurrence of zone type
            for (int x = 0; x < worldWidth; x++)
            {
                for (int y = 0; y < worldHeight; y++)
                {
                    if (worldGrid[x, y] == zoneType)
                    {
                        return new Vector3(x * tileSize + 2.5f, y * tileSize + 2.5f, 0);
                    }
                }
            }
            
            return Vector3.zero;
        }
    }
    
#if UNITY_EDITOR
    [CustomEditor(typeof(WorldGenerator))]
    public class WorldGeneratorEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            
            WorldGenerator generator = (WorldGenerator)target;
            
            if (GUILayout.Button("Generate World"))
            {
                generator.GenerateWorld();
            }
        }
    }
#endif
}