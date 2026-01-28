using UnityEngine;

namespace World
{
    public enum ZoneType
    {
        Residential,
        Educational,
        Commercial,
        Sports,
        Financial
    }
    
    public class Zone : MonoBehaviour
    {
        [Header("Zone Configuration")]
        public ZoneType zoneType;
        public string zoneName;
        public Color zoneColor = Color.white;
        public bool isUnlocked = true;
        
        [Header("Buildings")]
        public Transform[] buildingPositions;
        public GameObject[] buildingPrefabs;
        
        [Header("Zone Features")]
        public float energyRestoreAmount = 0f;
        public float visitCost = 0f;
        public string activityType = "";
        
        private BoxCollider2D zoneCollider;
        
        void Start()
        {
            zoneCollider = GetComponent<BoxCollider2D>();
            GenerateBuildings();
        }
        
        void GenerateBuildings()
        {
            if (buildingPositions == null || buildingPrefabs == null) return;
            
            for (int i = 0; i < buildingPositions.Length && i < buildingPrefabs.Length; i++)
            {
                if (buildingPrefabs[i] != null)
                {
                    Instantiate(buildingPrefabs[i], buildingPositions[i].position, Quaternion.identity, transform);
                }
            }
        }
        
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                Player.PlayerStats playerStats = other.GetComponent<Player.PlayerStats>();
                if (playerStats != null)
                {
                    OnPlayerEnter(playerStats);
                }
            }
        }
        
        void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                OnPlayerExit(other.GetComponent<Player.PlayerStats>());
            }
        }
        
        void OnPlayerEnter(Player.PlayerStats playerStats)
        {
            Debug.Log($"Jugador entró en la zona: {zoneName}");
            
            // Apply zone effects
            if (energyRestoreAmount > 0)
            {
                playerStats.RestoreEnergy(energyRestoreAmount);
            }
            
            // Check if player can afford to visit this zone
            if (visitCost > 0)
            {
                Economy.EconomicSystem economicSystem = FindObjectOfType<Economy.EconomicSystem>();
                if (economicSystem != null)
                {
                    if (economicSystem.SpendMoney(visitCost, $"Visitar {zoneName}"))
                    {
                        Debug.Log($"Costo de visita {visitCost} pagado");
                    }
                    else
                    {
                        Debug.LogWarning("No puedes pagar la visita a esta zona");
                    }
                }
            }
        }
        
        void OnPlayerExit(Player.PlayerStats playerStats)
        {
            Debug.Log($"Jugador salió de la zona: {zoneName}");
        }
        
        // Get zone description for UI
        public string GetZoneDescription()
        {
            switch (zoneType)
            {
                case ZoneType.Residential:
                    return "Zona Residencial: Hogar y servicios básicos";
                case ZoneType.Educational:
                    return "Zona Educativa: Escuelas y bibliotecas";
                case ZoneType.Commercial:
                    return "Zona Comercial: Tiendas y restaurantes";
                case ZoneType.Sports:
                    return "Zona Deportiva: Gimnasios y parques";
                case ZoneType.Financial:
                    return "Zona Financiera: Bancos y asesores";
                default:
                    return "Zona desconocida";
            }
        }
    }
}