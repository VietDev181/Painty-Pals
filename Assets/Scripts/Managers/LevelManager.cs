using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [Header("Level Settings")]
    public LevelData[] allLevels;
    public int currentLevelIndex = 0;

    private List<GameObject> spawnedObjects = new();

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        int saveIndex = PlayerPrefs.GetInt("SelectedLevel", 0);
        LoadLevel(saveIndex);
    }

    public void LoadLevel(int index)
    {
        ClearCurrentLevel();

        if (index < 0 || index >= allLevels.Length) return;

        currentLevelIndex = index;
        LevelData data = allLevels[index];

        // Spawn map prefab
        GameObject map = Instantiate(data.mapPrefab);
        spawnedObjects.Add(map);

        // Tìm TilemapComparer trong map
        TilemapComparer comparer = map.GetComponent<TilemapComparer>();
        if (comparer != null)
        {
            comparer.Init();
        }
        else
        {
            Debug.LogError("Map prefab không có TilemapComparer!");
        }

        GameManager.instance.ResetGame();
    }


    private void ClearCurrentLevel()
    {
        foreach (var obj in spawnedObjects)
        {
            if (obj != null) Destroy(obj);
        }
        spawnedObjects.Clear();
    }

    public LevelData GetCurrentLevelData()
    {
        if (currentLevelIndex < 0 || currentLevelIndex >= allLevels.Length)
            return null;
        return allLevels[currentLevelIndex];
    }
}
