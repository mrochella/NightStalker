using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Panels")]
    public GameObject startPanel;
    public GameObject gameOverPanel;
    public TMP_Text scoreText;

    [Header("Vampire UI")]
    public Slider vampireEnergyBar; 

    [Header("Score & State")]
    public int score = 0;
    private bool isGameStarted = false;
    private bool isCurrentlyVampire = false; 

    [Header("Vampire Mode Settings")]
    public int scoreRequiredForVampire = 20; 
    private int currentVampireProgress = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        ShowStartMenu();
        
        if (vampireEnergyBar != null)
        {
            vampireEnergyBar.maxValue = scoreRequiredForVampire;
            vampireEnergyBar.value = 0;
            vampireEnergyBar.gameObject.SetActive(true);
        }

        UpdateScoreUI();
    }

    public void ShowStartMenu()
    {
        startPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        Time.timeScale = 0f;
        isGameStarted = false;
        isCurrentlyVampire = false;
    }

    public void StartGame()
    {
        startPanel.SetActive(false); 
        Time.timeScale = 1f; 
        isGameStarted = true;
    }

    public void AddScore(int points)
    {
        if (!isGameStarted) return;

        score += points;

        if (!isCurrentlyVampire)
        {
            currentVampireProgress += points;

            if (currentVampireProgress >= scoreRequiredForVampire)
            {
                TriggerVampireMode();
            }
        }

        UpdateScoreUI();
    }

    private void TriggerVampireMode()
    {
        HumanController player = FindObjectOfType<HumanController>();
        if (player != null)
        {
            isCurrentlyVampire = true; 
            currentVampireProgress = 0;
            player.TransformToVampire(10f);
            
            if (vampireEnergyBar != null) 
            {
                vampireEnergyBar.value = 0;
                vampireEnergyBar.gameObject.SetActive(false);
            }
        }
    }

    public void EndVampireMode()
    {
        isCurrentlyVampire = false;
        if (vampireEnergyBar != null)
        {
            vampireEnergyBar.gameObject.SetActive(true);
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (vampireEnergyBar != null && !isCurrentlyVampire)
        {
            vampireEnergyBar.value = currentVampireProgress;
        }
    }

    public void TriggerGameOver()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        isGameStarted = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}