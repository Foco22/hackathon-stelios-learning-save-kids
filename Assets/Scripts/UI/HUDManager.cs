using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UI
{
    public class HUDManager : MonoBehaviour
    {
        [Header("Player Stats UI")]
        public Slider energySlider;
        public TextMeshProUGUI energyText;
        public TextMeshProUGUI livesText;
        public TextMeshProUGUI dayText;
        public TextMeshProUGUI timeText;
        
        [Header("Economic UI")]
        public TextMeshProUGUI moneyText;
        public TextMeshProUGUI savingsText;
        public TextMeshProUGUI savingsRateText;
        
        [Header("Activity Status")]
        public Image breakfastIcon;
        public Image lunchIcon;
        public Image dinnerIcon;
        public Image studyIcon;
        public Image exerciseIcon;
        public Image socialIcon;
        public Image sleepIcon;
        
        public Color completedColor = Color.green;
        public Color incompleteColor = Color.gray;
        
        [Header("Mini-Map")]
        public RectTransform miniMap;
        public RectTransform playerMiniMapIcon;
        public GameObject[] zoneIcons;
        
        [Header("Notifications")]
        public GameObject notificationPanel;
        public TextMeshProUGUI notificationText;
        public float notificationDuration = 3f;
        
        private Player.PlayerStats playerStats;
        private Economy.EconomicSystem economicSystem;
        
        void Start()
        {
            InitializeReferences();
            SubscribeToEvents();
        }
        
        void InitializeReferences()
        {
            playerStats = FindObjectOfType<Player.PlayerStats>();
            economicSystem = FindObjectOfType<Economy.EconomicSystem>();
        }
        
        void SubscribeToEvents()
        {
            if (playerStats != null)
            {
                // Subscribe to player stat changes
                playerStats.OnDayComplete += OnDayCompleted;
                playerStats.OnEnergyDepleted += OnEnergyDepleted;
                playerStats.OnGameOver += OnGameOver;
            }
        }
        
        void Update()
        {
            UpdatePlayerStatsUI();
            UpdateEconomicUI();
            UpdateActivityStatus();
            UpdateMiniMap();
        }
        
        void UpdatePlayerStatsUI()
        {
            if (playerStats == null) return;
            
            // Energy
            if (energySlider)
            {
                energySlider.value = playerStats.currentEnergy / playerStats.maxEnergy;
            }
            
            if (energyText)
            {
                energyText.text = $"Energía: {playerStats.currentEnergy:F0}/{playerStats.maxEnergy}";
            }
            
            // Lives
            if (livesText)
            {
                livesText.text = $"Vidas: {playerStats.currentLives}/{playerStats.maxLives}";
            }
            
            // Day
            if (dayText)
            {
                dayText.text = $"Día: {playerStats.currentDay}";
            }
            
            // Time
            if (timeText)
            {
                int hours = Mathf.FloorToInt(playerStats.currentTimeOfDay);
                int minutes = Mathf.FloorToInt((playerStats.currentTimeOfDay - hours) * 60);
                timeText.text = $"{hours:00}:{minutes:00}";
            }
        }
        
        void UpdateEconomicUI()
        {
            if (economicSystem == null) return;
            
            if (moneyText)
            {
                moneyText.text = $"${economicSystem.currentMoney:F2}";
            }
            
            if (savingsText)
            {
                savingsText.text = $"${economicSystem.savings:F2}";
            }
            
            if (savingsRateText)
            {
                float rate = economicSystem.CalculateSavingsRate();
                savingsRateText.color = rate >= 20f ? Color.green : Color.red;
                savingsRateText.text = $"Ahorro: {rate:F1}%";
            }
        }
        
        void UpdateActivityStatus()
        {
            if (playerStats == null) return;
            
            if (breakfastIcon) breakfastIcon.color = playerStats.hasEatenBreakfast ? completedColor : incompleteColor;
            if (lunchIcon) lunchIcon.color = playerStats.hasEatenLunch ? completedColor : incompleteColor;
            if (dinnerIcon) dinnerIcon.color = playerStats.hasEatenDinner ? completedColor : incompleteColor;
            if (studyIcon) studyIcon.color = playerStats.hasStudied ? completedColor : incompleteColor;
            if (exerciseIcon) exerciseIcon.color = playerStats.hasExercised ? completedColor : incompleteColor;
            if (socialIcon) socialIcon.color = playerStats.hasSocialized ? completedColor : incompleteColor;
            if (sleepIcon) sleepIcon.color = playerStats.hasSlept ? completedColor : incompleteColor;
        }
        
        void UpdateMiniMap()
        {
            if (playerStats == null || playerMiniMapIcon == null) return;
            
            // Update player position on minimap (simplified)
            Vector3 playerWorldPos = playerStats.transform.position;
            Vector2 playerMapPos = new Vector2(
                (playerWorldPos.x / 100f) * miniMap.rect.width, // Assuming world is 100 units wide
                (playerWorldPos.y / 100f) * miniMap.rect.height
            );
            
            playerMiniMapIcon.anchoredPosition = playerMapPos;
        }
        
        public void ShowNotification(string message)
        {
            if (notificationPanel == null || notificationText == null) return;
            
            notificationText.text = message;
            notificationPanel.SetActive(true);
            
            Invoke("HideNotification", notificationDuration);
        }
        
        void HideNotification()
        {
            if (notificationPanel != null)
            {
                notificationPanel.SetActive(false);
            }
        }
        
        // Event Handlers
        void OnDayCompleted()
        {
            ShowNotification($"¡Día {playerStats.currentDay} completado! +1 Vida");
        }
        
        void OnEnergyDepleted()
        {
            ShowNotification("¡Sin energía! Necesitas dormir");
        }
        
        void OnGameOver()
        {
            ShowNotification("¡Game Over! Inténtalo de nuevo");
        }
        
        // Public methods for external calls
        public void OnEconomyTransaction(string type, float amount)
        {
            ShowNotification($"{type}: ${amount:F2}");
        }
        
        public void OnZoneEntered(string zoneName)
        {
            ShowNotification($"Entraste en: {zoneName}");
        }
        
        public void OnActivityCompleted(string activity)
        {
            ShowNotification($"¡{activity} completado!");
        }
    }
}