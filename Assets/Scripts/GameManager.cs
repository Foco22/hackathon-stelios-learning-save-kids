using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Game Configuration")]
    public bool isPaused = false;
    public bool isGameOver = false;
    
    [Header("Game Systems")]
    public Player.PlayerStats playerStats;
    public Economy.EconomicSystem economicSystem;
    public UI.HUDManager hudManager;
    
    // Singleton pattern
    public static GameManager instance { get; private set; }
    
    void Awake()
    {
        // Singleton setup
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        InitializeGame();
    }
    
    void InitializeGame()
    {
        // Find or create game systems
        FindGameSystems();
        
        // Subscribe to events
        SubscribeToEvents();
        
        Debug.Log("GameManager inicializado");
    }
    
    void FindGameSystems()
    {
        if (playerStats == null) playerStats = FindObjectOfType<Player.PlayerStats>();
        if (economicSystem == null) economicSystem = FindObjectOfType<Economy.EconomicSystem>();
        if (hudManager == null) hudManager = FindObjectOfType<UI.HUDManager>();
        
        // Validate systems
        if (playerStats == null) Debug.LogWarning("PlayerStats no encontrado");
        if (economicSystem == null) Debug.LogWarning("EconomicSystem no encontrado");
        if (hudManager == null) Debug.LogWarning("HUDManager no encontrado");
    }
    
    void SubscribeToEvents()
    {
        if (playerStats != null)
        {
            playerStats.OnGameOver += HandleGameOver;
            playerStats.OnDayComplete += HandleDayComplete;
            playerStats.OnEnergyDepleted += HandleEnergyDepleted;
        }
    }
    
    void Update()
    {
        if (isGameOver) return;
        
        HandleInput();
    }
    
    void HandleInput()
    {
        // Pause game
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
        
        // Debug keys (remove in production)
        if (Input.GetKeyDown(KeyCode.G))
        {
            GainMoney();
        }
        
        if (Input.GetKeyDown(KeyCode.L))
        {
            LoseLife();
        }
    }
    
    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        
        Debug.Log(isPaused ? "Juego pausado" : "Juego reanudado");
        
        if (hudManager != null)
        {
            // You would show/hide pause menu here
            hudManager.ShowNotification(isPaused ? "Juego Pausado" : "Juego Reanudado");
        }
    }
    
    public void LoseLife()
    {
        if (playerStats != null)
        {
            playerStats.LoseLife();
        }
    }
    
    public void GainLife()
    {
        if (playerStats != null)
        {
            playerStats.GainLife();
        }
    }
    
    public void GainMoney(float amount = 100f)
    {
        if (economicSystem != null)
        {
            economicSystem.currentMoney += amount;
            if (hudManager != null)
            {
                hudManager.OnEconomyTransaction("Dinero ganado", amount);
            }
        }
    }
    
    public void SpendMoney(float amount, string reason)
    {
        if (economicSystem != null)
        {
            if (economicSystem.SpendMoney(amount, reason))
            {
                if (hudManager != null)
                {
                    hudManager.OnEconomyTransaction(reason, amount);
                }
            }
        }
    }
    
    public void SaveMoney(float amount)
    {
        if (economicSystem != null)
        {
            economicSystem.SaveMoney(amount);
            if (hudManager != null)
            {
                hudManager.OnEconomyTransaction("Dinero ahorrado", amount);
            }
        }
    }
    
    public void CompleteActivity(string activityType, float energyCost = 10f)
    {
        if (playerStats == null) return;
        
        switch (activityType.ToLower())
        {
            case "comida":
                playerStats.EatMeal(30f, "comida");
                SpendMoney(15f, "Comida");
                break;
            case "estudio":
                playerStats.Study(energyCost);
                SpendMoney(10f, "Educación");
                break;
            case "ejercicio":
                playerStats.Exercise(energyCost);
                SpendMoney(8f, "Deporte");
                break;
            case "social":
                playerStats.Socialize(energyCost);
                SpendMoney(8f, "Socialización");
                break;
            case "dormir":
                playerStats.Sleep();
                break;
        }
        
        if (hudManager != null)
        {
            hudManager.OnActivityCompleted(activityType);
        }
    }
    
    // Event Handlers
    void HandleGameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        
        Debug.Log("Game Over - Game Manager");
        
        // You would show game over screen here
        if (hudManager != null)
        {
            hudManager.ShowNotification("¡Game Over! Reiniciando en 3 segundos...");
        }
        
        // Restart game after delay
        Invoke("RestartGame", 3f);
    }
    
    void HandleDayComplete()
    {
        // Give daily income
        if (economicSystem != null)
        {
            economicSystem.DailyIncomeEarned();
        }
        
        Debug.Log("Día completado - Game Manager");
    }
    
    void HandleEnergyDepleted()
    {
        Debug.Log("Energía agotada - Game Manager");
        
        if (hudManager != null)
        {
            hudManager.ShowNotification("¡Sin energía! Encuentra una cama para dormir");
        }
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    
    // Get game statistics
    public string GetGameStatistics()
    {
        if (playerStats == null || economicSystem == null) return "Estadísticas no disponibles";
        
        return $"Día: {playerStats.currentDay}\n" +
               $"Vidas: {playerStats.currentLives}/{playerStats.maxLives}\n" +
               $"Dinero: ${economicSystem.currentMoney:F2}\n" +
               $"Ahorros: ${economicSystem.savings:F2}\n" +
               $"Actividades completadas: {playerStats.GetCompletedActivities()}/7";
    }
}