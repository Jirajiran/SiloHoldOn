using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HubPlayerUi : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private StageUnit playerUnit;

    [Header("HP Bar")]
    [SerializeField] private Slider hpSlider;

    [Header("Timer / Wave")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text waveText;

    [Header("Weapon")]
    [SerializeField] private Image weaponSpriteImage;

    [Header("Pause Panel")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button exitButton;

    [Header("Match End Panel")]
    [SerializeField] private GameObject matchEndPanel;
    [SerializeField] private TMP_Text matchResultText;

    private bool isPaused;

    private void Awake()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<GameManager>();
        if (playerUnit == null)
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerUnit = playerObj.GetComponent<StageUnit>();
        }
    }

    private void OnEnable()
    {
        Subscribe(gameManager, playerUnit);
        if (hpSlider != null && playerUnit != null)
        {
            hpSlider.maxValue = playerUnit.MaxHP;
            hpSlider.value = playerUnit.CurrentHP;
        }
    }

    private void OnDisable()
    {
        Unsubscribe(gameManager, playerUnit);
    }

    private void Subscribe(GameManager gm, StageUnit unit)
    {
        if (gm != null)
        {
            gm.OnTimeChanged += OnTimeChanged;
            gm.OnWaveChanged += OnWaveChanged;
            gm.OnScoreChanged += OnScoreChanged;
            gm.OnMatchEnded += OnMatchEnded;
            gm.OnStateChanged += OnStateChanged;
        }

        if (unit != null)
        {
            unit.OnDamageTaken += OnDamageTaken;
        }

        if (resumeButton != null) resumeButton.onClick.AddListener(OnResumeClicked);
        if (restartButton != null) restartButton.onClick.AddListener(OnRestartClicked);
        if (exitButton != null) exitButton.onClick.AddListener(OnExitClicked);
    }

    private void Unsubscribe(GameManager gm, StageUnit unit)
    {
        if (gm != null)
        {
            gm.OnTimeChanged -= OnTimeChanged;
            gm.OnWaveChanged -= OnWaveChanged;
            gm.OnScoreChanged -= OnScoreChanged;
            gm.OnMatchEnded -= OnMatchEnded;
            gm.OnStateChanged -= OnStateChanged;
        }

        if (unit != null)
        {
            unit.OnDamageTaken -= OnDamageTaken;
        }

        if (resumeButton != null) resumeButton.onClick.RemoveListener(OnResumeClicked);
        if (restartButton != null) restartButton.onClick.RemoveListener(OnRestartClicked);
        if (exitButton != null) exitButton.onClick.RemoveListener(OnExitClicked);
    }

    private void OnTimeChanged(float time)
    {
        if (timerText == null) return;
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        timerText.text = $"{minutes:D2}:{seconds:D2}";
    }

    private void OnWaveChanged(int wave, float time)
    {
        if (waveText == null) return;
        waveText.text = $"Wave {wave}";
    }

    private void OnScoreChanged(int score)
    {
        // Score is surfaced via the match-end summary; kept for future HUD use.
    }

    private void OnDamageTaken(StageUnit unit, float damage)
    {
        UpdateHpBar();
    }

    private void UpdateHpBar()
    {
        if (hpSlider == null || playerUnit == null) return;
        hpSlider.maxValue = playerUnit.MaxHP > 0f ? playerUnit.MaxHP : 1f;
        hpSlider.value = Mathf.Clamp(playerUnit.CurrentHP, 0f, playerUnit.MaxHP);
    }

    private void OnMatchEnded(MatchResultRecord record)
    {
        if (matchEndPanel == null) return;
        matchEndPanel.SetActive(true);
        if (matchResultText != null)
        {
            matchResultText.text = record.won
                ? $"VICTORY\nWave {record.waveReached}\nTime {record.timeElapsed:F2}s\nScore {record.totalScore}"
                : $"DEFEAT\nWave {record.waveReached}\nTime {record.timeElapsed:F2}s\nScore {record.totalScore}";
        }
    }

    private void OnStateChanged(MatchState state)
    {
        SetPaused(state == MatchState.GameOver, force: true);
    }

    public void TogglePause()
    {
        SetPaused(!isPaused, force: false);
    }

    private void SetPaused(bool paused, bool force)
    {
        if (!force && matchEndPanel != null && matchEndPanel.activeSelf) return;
        isPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        if (pausePanel != null) pausePanel.SetActive(paused);
    }

    private void OnResumeClicked()
    {
        SetPaused(false, force: false);
    }

    private void OnRestartClicked()
    {
        SetPaused(false, force: false);
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    private void OnExitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void SetWeaponSprite(Sprite sprite)
    {
        if (weaponSpriteImage != null && sprite != null) weaponSpriteImage.sprite = sprite;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && matchEndPanel == null)
        {
            TogglePause();
        }
    }
}
