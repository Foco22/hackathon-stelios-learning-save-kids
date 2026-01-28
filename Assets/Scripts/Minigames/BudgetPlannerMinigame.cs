using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Minigames
{
    public class BudgetPlannerMinigame : MonoBehaviour
    {
        [Header("Budget Categories")]
        public Slider foodSlider;
        public Slider educationSlider;
        public Slider transportSlider;
        public Slider sportsSlider;
        public Slider socialSlider;
        public Slider savingsSlider;
        
        [Header("UI Elements")]
        public TextMeshProUGUI totalBudgetText;
        public TextMeshProUGUI remainingBudgetText;
        public TextMeshProUGUI savingsRateText;
        public Button submitButton;
        public Button resetButton;
        public GameObject resultPanel;
        public TextMeshProUGUI resultText;
        
        [Header("Budget Settings")]
        public float totalBudget = 100f;
        public float minimumSavingsRate = 20f;
        
        private float totalExpenses = 0f;
        private float remainingBudget = 0f;
        
        void Start()
        {
            InitializeMinigame();
        }
        
        void InitializeMinigame()
        {
            // Set slider values
            if (foodSlider) foodSlider.value = 20f;
            if (educationSlider) educationSlider.value = 15f;
            if (transportSlider) transportSlider.value = 8f;
            if (sportsSlider) sportsSlider.value = 8f;
            if (socialSlider) socialSlider.value = 8f;
            if (savingsSlider) savingsSlider.value = 20f;
            
            // Add listeners
            if (foodSlider) foodSlider.onValueChanged.AddListener(OnSliderChanged);
            if (educationSlider) educationSlider.onValueChanged.AddListener(OnSliderChanged);
            if (transportSlider) transportSlider.onValueChanged.AddListener(OnSliderChanged);
            if (sportsSlider) sportsSlider.onValueChanged.AddListener(OnSliderChanged);
            if (socialSlider) socialSlider.onValueChanged.AddListener(OnSliderChanged);
            if (savingsSlider) savingsSlider.onValueChanged.AddListener(OnSliderChanged);
            
            if (submitButton) submitButton.onClick.AddListener(SubmitBudget);
            if (resetButton) resetButton.onClick.AddListener(ResetBudget);
            
            UpdateBudget();
        }
        
        void OnSliderChanged(float value)
        {
            UpdateBudget();
        }
        
        void UpdateBudget()
        {
            // Calculate total expenses
            totalExpenses = 0f;
            if (foodSlider) totalExpenses += foodSlider.value;
            if (educationSlider) totalExpenses += educationSlider.value;
            if (transportSlider) totalExpenses += transportSlider.value;
            if (sportsSlider) totalExpenses += sportsSlider.value;
            if (socialSlider) totalExpenses += socialSlider.value;
            if (savingsSlider) totalExpenses += savingsSlider.value;
            
            remainingBudget = totalBudget - totalExpenses;
            
            // Update UI
            if (totalBudgetText) totalBudgetText.text = $"Presupuesto Total: ${totalBudget:F2}";
            if (remainingBudgetText) 
            {
                remainingBudgetText.text = $"Restante: ${remainingBudget:F2}";
                remainingBudgetText.color = remainingBudget >= 0 ? Color.green : Color.red;
            }
            
            // Calculate savings rate
            float savingsRate = 0f;
            if (savingsSlider && totalBudget > 0)
            {
                savingsRate = (savingsSlider.value / totalBudget) * 100f;
            }
            
            if (savingsRateText)
            {
                savingsRateText.text = $"Tasa de Ahorro: {savingsRate:F1}%";
                savingsRateText.color = savingsRate >= minimumSavingsRate ? Color.green : Color.red;
            }
            
            // Enable/disable submit button
            if (submitButton)
            {
                submitButton.interactable = remainingBudget >= 0 && savingsRate >= minimumSavingsRate;
            }
        }
        
        public void SubmitBudget()
        {
            if (remainingBudget < 0)
            {
                ShowResult("❌ Presupuesto inválido. Estás gastando más de lo que tienes.", false);
                return;
            }
            
            float savingsRate = 0f;
            if (savingsSlider && totalBudget > 0)
            {
                savingsRate = (savingsSlider.value / totalBudget) * 100f;
            }
            
            if (savingsRate < minimumSavingsRate)
            {
                ShowResult($"❌ Debes ahorrar al menos el {minimumSavingsRate}% del presupuesto. Actual: {savingsRate:F1}%", false);
                return;
            }
            
            // Success!
            ShowResult($"✅ ¡Excelente! Presupuesto balanceado con {savingsRate:F1}% de ahorro. ¡Ganaste 50 monedas!", true);
            
            // Reward player
            GameManager.instance.GainMoney(50f);
            
            // Close minigame after delay
            Invoke("CloseMinigame", 3f);
        }
        
        public void ResetBudget()
        {
            if (foodSlider) foodSlider.value = 20f;
            if (educationSlider) educationSlider.value = 15f;
            if (transportSlider) transportSlider.value = 8f;
            if (sportsSlider) sportsSlider.value = 8f;
            if (socialSlider) socialSlider.value = 8f;
            if (savingsSlider) savingsSlider.value = 20f;
            
            UpdateBudget();
        }
        
        void ShowResult(string message, bool success)
        {
            if (resultPanel && resultText)
            {
                resultText.text = message;
                resultPanel.SetActive(true);
                resultText.color = success ? Color.green : Color.red;
            }
        }
        
        void CloseMinigame()
        {
            gameObject.SetActive(false);
        }
        
        void OnDestroy()
        {
            // Remove listeners
            if (foodSlider) foodSlider.onValueChanged.RemoveListener(OnSliderChanged);
            if (educationSlider) educationSlider.onValueChanged.RemoveListener(OnSliderChanged);
            if (transportSlider) transportSlider.onValueChanged.RemoveListener(OnSliderChanged);
            if (sportsSlider) sportsSlider.onValueChanged.RemoveListener(OnSliderChanged);
            if (socialSlider) socialSlider.onValueChanged.RemoveListener(OnSliderChanged);
            if (savingsSlider) savingsSlider.onValueChanged.RemoveListener(OnSliderChanged);
            
            if (submitButton) submitButton.onClick.RemoveListener(SubmitBudget);
            if (resetButton) resetButton.onClick.RemoveListener(ResetBudget);
        }
    }
}