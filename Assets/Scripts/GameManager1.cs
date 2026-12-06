using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager1 : MonoBehaviour
{
    public HUD hud;
    public static GameManager1 instance;

    // Pontos consolidados das fases já concluídas
    public static int totalScore = 0;

    // Pontos feitos apenas na fase atual
    private int currentLevelScore = 0;

    public GameObject gameOverPanel;
    [SerializeField] private string mainMenuSceneName = "TelaInicial";

    [Header("Passagem de Fase")]
    [SerializeField] private GameObject exitObject;
    [SerializeField] private string enemyTag = "Enemy";

    private int remainingEnemies;
    private bool isGameOver = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        currentLevelScore = 0;
        isGameOver = false;

        if (hud == null)
        {
            hud = HUD.instance;
        }

        if (hud != null)
        {
            hud.SetScore(totalScore);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (exitObject != null)
        {
            exitObject.SetActive(false);
        }

        remainingEnemies = GameObject.FindGameObjectsWithTag(enemyTag).Length;

        if (remainingEnemies <= 0)
        {
            ShowExitObject();
        }
    }

    void OnDisable()
    {
        // Ao parar o Play Mode ou trocar/descarregar a cena do GameManager,
        // limpa os pontos residuais para não vazar para a próxima sessão no Editor.
        if (instance == this)
        {
            currentLevelScore = 0;
            if (!isLoadingNextLevel)
            {
                totalScore = 0;
            }
            instance = null;
        }
    }

    private bool isLoadingNextLevel = false;

    public void AddScore(int points)
    {
        if (isGameOver) return;

        currentLevelScore += points;

        if (hud == null)
        {
            hud = HUD.instance;
        }

        if (hud != null)
        {
            hud.SetScore(totalScore + currentLevelScore);
        }
    }

    public void CompleteLevel(string nextSceneName)
    {
        totalScore += currentLevelScore;
        currentLevelScore = 0;
        isLoadingNextLevel = true;

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    public static void ResetAllScores()
    {
        totalScore = 0;
        if (instance != null)
        {
            instance.currentLevelScore = 0;
        }
    }

    public void OnEnemyDefeated()
    {
        if (isGameOver) return;

        remainingEnemies = Mathf.Max(0, remainingEnemies - 1);

        if (remainingEnemies == 0)
        {
            ShowExitObject();
        }
    }

    private void ShowExitObject()
    {
        if (exitObject != null)
        {
            exitObject.SetActive(true);
        }
    }

    public void UpdateHealth(int currentHealth)
    {
        if (hud == null)
        {
            hud = HUD.instance;
        }

        if (hud != null)
        {
            hud.UpdateHearts(currentHealth);
        }

        if (currentHealth <= 0)
        {
            ShowGameOver();
        }
    }

    public void ShowGameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        currentLevelScore = 0;

        if (hud != null)
        {
            hud.SetScore(totalScore);
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerObj.SetActive(false);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void RestartLevel()
    {
        currentLevelScore = 0;
        isLoadingNextLevel = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        currentLevelScore = 0;
        totalScore = 0;
        isLoadingNextLevel = false;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}