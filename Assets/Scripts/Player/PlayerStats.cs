using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Player
{
    public class PlayerStats : MonoBehaviour
    {
        [Header("Health & Energy")]
        public float maxEnergy = 100f;
        public float currentEnergy = 100f;
        public int maxLives = 3;
        public int currentLives = 3;
        
        [Header("Daily Schedule")]
        public int currentDay = 1;
        public float currentTimeOfDay = 6f; // 6 AM start
        public float timeSpeed = 60f; // 1 real minute = 1 game hour
        
        [Header("Activity Tracking")]
        public bool hasEatenBreakfast = false;
        public bool hasEatenLunch = false;
        public bool hasEatenDinner = false;
        public bool hasStudied = false;
        public bool hasExercised = false;
        public bool hasSocialized = false;
        public bool hasSlept = false;
        
        [Header("UI References")]
        public Slider energySlider;
        public TextMeshProUGUI livesText;
        public TextMeshProUGUI dayText;
        public TextMeshProUGUI timeText;
        public TextMeshProUGUI energyText;
        
        // Events
        public System.Action OnDayComplete;
        public System.Action OnGameOver;
        public System.Action OnEnergyDepleted;
        
        void Start()
        {
            UpdateUI();
        }
        
        void Update()
        {
            UpdateTimeOfDay();
            
            // Check for game conditions
            if (currentEnergy <= 0)
            {
                OnEnergyDepleted?.Invoke();
            }
            
            if (currentLives <= 0)
            {
                OnGameOver?.Invoke();
            }
        }
        
        void UpdateTimeOfDay()
        {
            currentTimeOfDay += Time.deltaTime / timeSpeed; // 60 seconds = 1 hour
            
            // Handle day cycle
            if (currentTimeOfDay >= 24f)
            {
                CompleteDay();
                currentTimeOfDay = 6f; // Reset to 6 AM next day
            }
            
            UpdateUI();
        }
        
        public void ConsumeEnergy(float amount)
        {
            currentEnergy = Mathf.Max(0, currentEnergy - amount);
            UpdateUI();
        }
        
        public void RestoreEnergy(float amount)
        {
            currentEnergy = Mathf.Min(maxEnergy, currentEnergy + amount);
            UpdateUI();
        }
        
        public void FullRestoreEnergy()
        {
            currentEnergy = maxEnergy;
            UpdateUI();
        }
        
        public void LoseLife()
        {
            currentLives = Mathf.Max(0, currentLives - 1);
            UpdateUI();
            
            Debug.Log($"Vida perdida. Vidas restantes: {currentLives}");
        }
        
        public void GainLife()
        {
            currentLives = Mathf.Min(maxLives, currentLives + 1);
            UpdateUI();
        }
        
        public void EatMeal(float energyAmount, string mealType)
        {
            RestoreEnergy(energyAmount);
            
            switch (mealType.ToLower())
            {
                case "desayuno":
                    hasEatenBreakfast = true;
                    break;
                case "almuerzo":
                    hasEatenLunch = true;
                    break;
                case "cena":
                    hasEatenDinner = true;
                    break;
            }
            
            Debug.Log($"Comida {mealType}: Energía restaurada en {energyAmount}");
        }
        
        public void Study(float energyCost)
        {
            if (currentEnergy >= energyCost)
            {
                ConsumeEnergy(energyCost);
                hasStudied = true;
                Debug.Log("Estudio completado");
            }
        }
        
        public void Exercise(float energyCost)
        {
            if (currentEnergy >= energyCost)
            {
                ConsumeEnergy(energyCost);
                hasExercised = true;
                Debug.Log("Ejercicio completado");
            }
        }
        
        public void Socialize(float energyCost)
        {
            if (currentEnergy >= energyCost)
            {
                ConsumeEnergy(energyCost);
                hasSocialized = true;
                Debug.Log("Socialización completada");
            }
        }
        
        public void Sleep()
        {
            if (!hasSlept)
            {
                FullRestoreEnergy();
                hasSlept = true;
                Debug.Log("Sueño completado. Energía restaurada");
            }
        }
        
        void CompleteDay()
        {
            currentDay++;
            
            // Reset daily activities
            ResetDailyActivities();
            
            // Check daily requirements
            CheckDailyRequirements();
            
            OnDayComplete?.Invoke();
            Debug.Log($"Día {currentDay} completado");
        }
        
        void ResetDailyActivities()
        {
            hasEatenBreakfast = false;
            hasEatenLunch = false;
            hasEatenDinner = false;
            hasStudied = false;
            hasExercised = false;
            hasSocialized = false;
            hasSlept = false;
        }
        
        void CheckDailyRequirements()
        {
            bool allRequirementsMet = hasEatenBreakfast && hasEatenLunch && hasEatenDinner 
                                      && hasStudied && hasExercised && hasSocialized && hasSlept;
            
            if (!allRequirementsMet)
            {
                Debug.LogWarning("No completaste todas las actividades diarias requeridas");
                LoseLife();
            }
            else
            {
                Debug.Log("¡Excelente! Completaste todas las actividades del día");
                // Reward for completing day successfully
                GainLife();
            }
        }
        
        void UpdateUI()
        {
            if (energySlider)
            {
                energySlider.value = currentEnergy / maxEnergy;
            }
            
            if (livesText)
            {
                livesText.text = $"Vidas: {currentLives}/{maxLives}";
            }
            
            if (dayText)
            {
                dayText.text = $"Día: {currentDay}";
            }
            
            if (timeText)
            {
                int hours = Mathf.FloorToInt(currentTimeOfDay);
                int minutes = Mathf.FloorToInt((currentTimeOfDay - hours) * 60);
                timeText.text = $"{hours:00}:{minutes:00}";
            }
            
            if (energyText)
            {
                energyText.text = $"Energía: {currentEnergy:F0}/{maxEnergy}";
            }
        }
        
        // Get current day progress percentage
        public float GetDayProgress()
        {
            return currentTimeOfDay / 24f;
        }
        
        // Get completed activities count
        public int GetCompletedActivities()
        {
            int count = 0;
            if (hasEatenBreakfast) count++;
            if (hasEatenLunch) count++;
            if (hasEatenDinner) count++;
            if (hasStudied) count++;
            if (hasExercised) count++;
            if (hasSocialized) count++;
            if (hasSlept) count++;
            return count;
        }
    }
}