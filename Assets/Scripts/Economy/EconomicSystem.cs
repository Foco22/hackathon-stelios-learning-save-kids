using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Economy
{
    public class EconomicSystem : MonoBehaviour
    {
        [Header("Money Settings")]
        public float dailyIncome = 100f;
        public float currentMoney = 500f;
        public float savings = 0f;
        public const float MINIMUM_SAVINGS_RATE = 0.20f; // 20%
        
        [Header("Daily Expenses")]
        public float foodCost = 20f;      // 15-20% 
        public float educationCost = 15f; // 10-15%
        public float transportCost = 8f;  // 5-10%
        public float sportsCost = 8f;      // 5-10%
        public float socialCost = 8f;      // 5-10%
        
        [Header("UI References")]
        public TextMeshProUGUI moneyText;
        public TextMeshProUGUI savingsText;
        public TextMeshProUGUI savingsRateText;
        
        private float totalExpenses;
        private float dailySavingsRequired;
        
        void Start()
        {
            UpdateUI();
            CalculateDailyExpenses();
        }
        
        void CalculateDailyExpenses()
        {
            totalExpenses = foodCost + educationCost + transportCost + sportsCost + socialCost;
            dailySavingsRequired = (dailyIncome * MINIMUM_SAVINGS_RATE);
        }
        
        public bool CanAfford(float amount)
        {
            return currentMoney >= amount;
        }
        
        public bool SpendMoney(float amount, string category)
        {
            if (!CanAfford(amount))
            {
                Debug.LogWarning($"No hay suficiente dinero para {category}");
                return false;
            }
            
            currentMoney -= amount;
            UpdateUI();
            
            // Check if still can save minimum required
            float remainingMoney = currentMoney - totalExpenses;
            if (remainingMoney < dailySavingsRequired)
            {
                Debug.LogWarning("¡Cuidado! No podrás ahorrar el 20% mínimo");
                // This would trigger losing a life
                GameManager.instance.LoseLife();
            }
            
            return true;
        }
        
        public void SaveMoney(float amount)
        {
            if (!CanAfford(amount))
            {
                Debug.LogWarning("No hay suficiente dinero para ahorrar");
                return;
            }
            
            currentMoney -= amount;
            savings += amount;
            UpdateUI();
        }
        
        public void DailyIncomeEarned()
        {
            currentMoney += dailyIncome;
            
            // Apply interest to savings (simple interest)
            float interest = savings * 0.01f; // 1% daily interest
            savings += interest;
            
            UpdateUI();
        }
        
        public float CalculateSavingsRate()
        {
            if (dailyIncome <= 0) return 0f;
            return (dailySavingsRequired / dailyIncome) * 100f;
        }
        
        void UpdateUI()
        {
            if (moneyText) moneyText.text = $"${currentMoney:F2}";
            if (savingsText) savingsText.text = $"${savings:F2}";
            if (savingsRateText) savingsRateText.text = $"Ahorro: {CalculateSavingsRate():F1}%";
        }
        
        // Get expense breakdown for UI
        public (float food, float education, float transport, float sports, float social, float total) GetExpenseBreakdown()
        {
            return (foodCost, educationCost, transportCost, sportsCost, socialCost, totalExpenses);
        }
    }
}