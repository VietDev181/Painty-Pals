using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private UIGame uiGame;
    private bool isGameEnded = false;

    public int rollsLeft = 0;
    private int leftoverRolls = 0;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        uiGame = FindObjectOfType<UIGame>();

        // Lấy maxRolls từ LevelManager
        int maxRolls = LevelManager.instance.GetCurrentLevelData().maxRolls;
        rollsLeft = maxRolls;

        if (uiGame != null)
            uiGame.UpdateRollsUI(rollsLeft);
    }

    public void UseRoll()
    {
        if (isGameEnded) return;

        rollsLeft--;
        if (uiGame != null) uiGame.UpdateRollsUI(rollsLeft);

        if (rollsLeft <= 0)
        {
            GameOver();
        }
    }

    public void WinGame()
    {
        if (isGameEnded) return;
        isGameEnded = true;

        // 👉 Lưu lại số lượt thừa
        leftoverRolls = rollsLeft;

        int currentLevel = LevelManager.instance.currentLevelIndex;
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (currentLevel + 1 >= unlockedLevel)
        {
            PlayerPrefs.SetInt("UnlockedLevel", currentLevel + 2);
            PlayerPrefs.Save();
        }

        if (uiGame != null)
        {
            uiGame.ShowWinGame();
        }
    }

    public void GameOver()
    {
        if (isGameEnded) return;
        isGameEnded = true;

        if (uiGame != null) uiGame.ShowGameOver();
    }

    public void ResetGame()
    {
        isGameEnded = false;

        LevelData data = LevelManager.instance.GetCurrentLevelData();
        if (data != null)
        {
            // Cộng lượt cơ bản + dư từ màn trước
            rollsLeft = data.maxRolls + leftoverRolls;
            leftoverRolls = 0; // reset sau khi đã cộng
        }

        if (uiGame != null)
        {
            uiGame.UpdateRollsUI(rollsLeft);
        }
    }
}
