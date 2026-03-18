using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIGame : MonoBehaviour
{
    public Button homeButton;
    public Button pauseButton;
    public Button settingButton;
    public Button resumeButton;
    public Button resumeSettingButton;
    public Button replayButton;
    public Button replayGameOverButton;
    public Button levelButton;
    public Button nextLevelButton;

    [Header("UITexts")]
    public TextMeshProUGUI rollsText;

    [Header("UI Panel")]
    public GameObject pausePanel;
    public GameObject setttingPanel;
    public GameObject gameOverPanel;
    public GameObject winGamePanel;


    private void Start()
    {
        AudioManager.instance.PlayGameBGM();
        
        homeButton.onClick.AddListener(OnHomeGame);
        pauseButton.onClick.AddListener(OnPauseGame);
        settingButton.onClick.AddListener(OnSettingGame);
        resumeButton.onClick.AddListener(OnResumeGame);
        resumeSettingButton.onClick.AddListener(OnResumeGame);
        replayButton.onClick.AddListener(OnReplayGame);
        replayGameOverButton.onClick.AddListener(OnReplayGame);
        levelButton.onClick.AddListener(OnLevelGame);
        nextLevelButton.onClick.AddListener(OnNextLevelGame);

        pausePanel.SetActive(false);
        setttingPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        winGamePanel.SetActive(false);
    }

    private void OnHomeGame()
    {
        AudioManager.instance.PlayClickSFX();
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartScene");
    }

    private void OnPauseGame()
    {
        AudioManager.instance.PlayClickSFX();
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    private void OnSettingGame()
    {
        AudioManager.instance.PlayClickSFX();
        Time.timeScale = 0f;
        setttingPanel.SetActive(true);
    }

    private void OnResumeGame()
    {
        AudioManager.instance.PlayClickSFX();
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        setttingPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        winGamePanel.SetActive(false);
    }

    private void OnReplayGame()
    {
        Time.timeScale = 1f;
        AudioManager.instance.PlayClickSFX();
        AudioManager.instance.PlayGameBGM();
        // Gọi lại level hiện tại từ LevelManager
        if (LevelManager.instance != null)
        {
            LevelManager.instance.LoadLevel(LevelManager.instance.currentLevelIndex);
        }

        // Tắt panel UI (nếu có)
        pausePanel.SetActive(false);
        winGamePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        setttingPanel.SetActive(false);
    }

    private void OnLevelGame()
    {
        AudioManager.instance.PlayClickSFX();
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        SceneManager.LoadScene("StartScene");
    }

    private void OnNextLevelGame()
    {
        AudioManager.instance.PlayClickSFX();
        AudioManager.instance.PlayGameBGM();
        Time.timeScale = 1f;
        if (LevelManager.instance != null)
        {
            int nextIndex = LevelManager.instance.currentLevelIndex + 1;

            if (nextIndex < LevelManager.instance.allLevels.Length)
            {
                LevelManager.instance.LoadLevel(nextIndex);
                winGamePanel.SetActive(false);
            }
            else
            {
                Debug.Log("Đã hoàn thành tất cả màn chơi!");
                // Tuỳ bạn: Load lại UI chọn level hoặc cảnh MainMenu
                SceneManager.LoadScene("StartScene");
            }
        }
    }

    public void UpdateRollsUI(int rollsLeft)
    {
        rollsText.text = rollsLeft.ToString();
    }

    public void ShowGameOver()
    {
        AudioManager.instance.PlayGameOverBGM();
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
    }

    public void ShowWinGame()
    {
        AudioManager.instance.PlayWinBGM();
        Time.timeScale = 0f;
        winGamePanel.SetActive(true);
    }
}
