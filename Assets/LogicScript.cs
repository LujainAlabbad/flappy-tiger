using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    [Header("Score")]
    public int playerScore;          // pipes passed
    public int coinScore;            // PHASE 2: coins collected
    public Text scoreText;
    public Text coinText;            // PHASE 2
    public Text timerText;           // PHASE 2: countdown shown at the top

    [Header("Power (Phase 2)")]
    public Image powerFill;          // UI Image, Image Type = Filled, Horizontal
    public float maxPower = 100f;
    public float powerLossPerHit = 5f;
    [HideInInspector] public float power;

    [Header("Shield Reward (Phase 2)")]
    public int coinsForShield = 10;
    public float shieldDuration = 5f;
    public GameObject shieldVisual;  // glow child on the tiger (starts disabled)
    public GameObject shieldIcon;    // optional HUD icon
    [HideInInspector] public bool shieldActive = false;

    [Header("Magnet Reward (Phase 2)")]
    public int pipesForMagnet = 10;
    public float magnetDuration = 10f;
    public float magnetRadius = 5f;
    public GameObject magnetIcon;    // optional HUD icon
    [HideInInspector] public bool magnetActive = false;

    [Header("Screens")]
    public GameObject gameOverScreen;
    public GameObject winScreen;
    public Text gameOverPipesText;   // PHASE 2: final scores on each end screen
    public Text gameOverCoinsText;
    public Text winPipesText;
    public Text winCoinsText;

    [Header("Audio")]
    public AudioManager audioManager;

    [Header("Win Condition (set to 0 to turn one off)")]
    public int winScore = 0;         // PHASE 2: off - the game now ends on time or power
    public float winTime = 60f;      // seconds (assignment: 1 minute or less)

    [Header("Scenes")]
    public string menuSceneName = "MainMenu";

    // True once the player has won or lost. Other scripts read this.
    public bool gameEnded = false;
    private float survivalTimer = 0f;
    private Coroutine shieldRoutine;
    private Coroutine magnetRoutine;

    void Start()
    {
        Time.timeScale = 1f;
        power = maxPower;

        gameOverScreen.SetActive(false);
        winScreen.SetActive(false);
        if (shieldVisual != null) shieldVisual.SetActive(false);
        if (shieldIcon != null) shieldIcon.SetActive(false);
        if (magnetIcon != null) magnetIcon.SetActive(false);

        updateUI();
        updatePowerBar();
    }

    void Update()
    {
        if (gameEnded) return;

        survivalTimer += Time.deltaTime;

        if (timerText != null)
        {
            float timeLeft = Mathf.Max(0f, winTime - survivalTimer);
            timerText.text = Mathf.CeilToInt(timeLeft).ToString();
        }

        if (winTime > 0 && survivalTimer >= winTime)
        {
            winGame();
        }
    }

    // ---------- Pipes ----------
    public void addScore(int scoreToAdd)
    {
        if (gameEnded) return;   // no points after dying or winning

        playerScore = playerScore + scoreToAdd;
        updateUI();

        // PHASE 2: magnet every X pipes
        if (pipesForMagnet > 0 && playerScore % pipesForMagnet == 0)
        {
            activateMagnet();
        }

        if (winScore > 0 && playerScore >= winScore)
        {
            winGame();
        }
    }

    // ---------- Coins (Phase 2) ----------
    public void addCoin(int amount)
    {
        if (gameEnded) return;

        coinScore += amount;
        updateUI();
        if (audioManager != null) audioManager.PlayCoin();

        // Shield every X coins
        if (coinsForShield > 0 && coinScore % coinsForShield == 0)
        {
            activateShield();
        }
    }

    // ---------- Power (Phase 2) ----------
    // Returns true if the hit actually cost power (false when shielded / game over)
    public bool takeHit()
    {
        if (gameEnded || shieldActive) return false;

        power = Mathf.Max(0f, power - powerLossPerHit);
        updatePowerBar();

        if (power <= 0f)
        {
            gameOver();
        }
        else if (audioManager != null)
        {
            audioManager.PlayHit();
        }
        return true;
    }

    void updatePowerBar()
    {
        if (powerFill == null) return;
        float percent = power / maxPower;
        powerFill.fillAmount = percent;
        powerFill.color = Color.Lerp(Color.red, Color.green, percent); // green -> red as it drains
    }

    // ---------- Rewards (Phase 2) ----------
    void activateShield()
    {
        if (shieldRoutine != null) StopCoroutine(shieldRoutine);   // collecting more restarts the timer
        shieldRoutine = StartCoroutine(ShieldTimer());
    }

    IEnumerator ShieldTimer()
    {
        shieldActive = true;
        if (shieldVisual != null) shieldVisual.SetActive(true);
        if (shieldIcon != null) shieldIcon.SetActive(true);
        if (audioManager != null) audioManager.PlayPowerUp();

        yield return new WaitForSeconds(shieldDuration);

        shieldActive = false;
        if (shieldVisual != null) shieldVisual.SetActive(false);
        if (shieldIcon != null) shieldIcon.SetActive(false);
    }

    void activateMagnet()
    {
        if (magnetRoutine != null) StopCoroutine(magnetRoutine);
        magnetRoutine = StartCoroutine(MagnetTimer());
    }

    IEnumerator MagnetTimer()
    {
        magnetActive = true;
        if (magnetIcon != null) magnetIcon.SetActive(true);
        if (audioManager != null) audioManager.PlayPowerUp();

        yield return new WaitForSeconds(magnetDuration);

        magnetActive = false;
        if (magnetIcon != null) magnetIcon.SetActive(false);
    }

    // ---------- UI ----------
    void updateUI()
    {
        scoreText.text = playerScore.ToString();
        if (coinText != null) coinText.text = coinScore.ToString();
    }

    void showFinalScores(Text pipesText, Text coinsText)
    {
        if (pipesText != null) pipesText.text = "Pipes: " + playerScore;
        if (coinsText != null) coinsText.text = "Coins: " + coinScore;
    }

    // ---------- End of game ----------
    [ContextMenu("Increase Score")]
    public void testAddScore()
    {
        addScore(1);
    }

    [ContextMenu("Add Coin")]
    public void testAddCoin()
    {
        addCoin(1);
    }

    public void gameOver()
    {
        if (gameEnded) return;   // only trigger once
        gameEnded = true;

        showFinalScores(gameOverPipesText, gameOverCoinsText);
        gameOverScreen.SetActive(true);
        audioManager.PlayCollisionThenGameOver();
        Time.timeScale = 0f;     // PHASE 2: freeze so the final scores stay readable
    }

    public void winGame()
    {
        if (gameEnded) return;
        gameEnded = true;

        showFinalScores(winPipesText, winCoinsText);
        winScreen.SetActive(true);
        audioManager.PlayWin();
        Time.timeScale = 0f;     // freeze the game on the win screen
    }

    public void restartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void goToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}