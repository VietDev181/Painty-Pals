using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UILevel : MonoBehaviour
{
    public GameObject levelButtonPrefab;
    public Transform buttonContainer;
    public int totalLevels = 15;
    public Button homeButton;
    public Button resetButton;
    public Button settingButton;
    public Button resumeButton;
    public Button yesButton;
    public Button noButton;

    [Header("UI Panel")]
    public GameObject settingPanel;
    public GameObject resetPanel;

    private void Start()
    {
        AudioManager.instance.PlayLevelBGM();
        homeButton.onClick.AddListener(OnHomeGame);
        settingButton.onClick.AddListener(OnSettingGame);
        resetButton.onClick.AddListener(OnResetGame);
        resumeButton.onClick.AddListener(OnResumeGame);
        yesButton.onClick.AddListener(ResetProgress);
        noButton.onClick.AddListener(OnResumeGame);

        EnsureDefaultUnlockedLevel();
        GenerateLevelButtons();

        settingPanel.SetActive(false);
        resetPanel.SetActive(false);
    }

    void EnsureDefaultUnlockedLevel()
    {
        if (!PlayerPrefs.HasKey("UnlockedLevel"))
        {
            PlayerPrefs.SetInt("UnlockedLevel", 1);
            PlayerPrefs.Save();
        }
    }

    void GenerateLevelButtons()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        for (int i = 1; i <= totalLevels; i++)
        {
            GameObject btnObj = Instantiate(levelButtonPrefab, buttonContainer);

            Button btn = btnObj.GetComponent<Button>();
            TextMeshProUGUI label = btnObj.GetComponentInChildren<TextMeshProUGUI>();
            Image lockIcon = btnObj.transform.Find("LockIcon")?.GetComponent<Image>();

            if (label != null)
                label.text = i.ToString();

            if (i <= unlockedLevel)
            {
                btn.interactable = true;
                if (lockIcon != null)
                    lockIcon.gameObject.SetActive(false);

                int levelIndex = i - 1; // vì mảng allLevels[] bắt đầu từ 0
                btn.onClick.AddListener(() => LoadLevel(levelIndex));
            }
            else
            {
                btn.interactable = false;
                if (lockIcon != null)
                    lockIcon.gameObject.SetActive(true);
            }
        }
    }

    private void LoadLevel(int levelIndex)
    {
        Time.timeScale = 1f;
        // Lưu chỉ số level đã chọn để GameScene sử dụng
        PlayerPrefs.SetInt("SelectedLevel", levelIndex);
        PlayerPrefs.Save();

        // Load GameScene duy nhất
        SceneManager.LoadScene("GameScene");
    }

    private void OnHomeGame()
    {
        AudioManager.instance.PlayClickSFX();
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartScene");
    }

    private void OnSettingGame()
    {
        AudioManager.instance.PlayClickSFX();
        Time.timeScale = 0f;
        settingPanel.SetActive(true);
    }

    private void OnResumeGame()
    {
        AudioManager.instance.PlayClickSFX();
        Time.timeScale = 1f;
        settingPanel.SetActive(false);
        resetPanel.SetActive(false);
    }

    private void OnResetGame()
    {
        AudioManager.instance.PlayClickSFX();
        Time.timeScale = 0f;
        resetPanel.SetActive(true);
    }

    private void ResetProgress()
    {
        Time.timeScale = 1f;
        AudioManager.instance.PlayClickSFX();
        PlayerPrefs.DeleteKey("UnlockedLevel");
        PlayerPrefs.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
