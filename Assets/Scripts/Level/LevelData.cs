using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Level", menuName = "Data/LevelData")]
public class LevelData : ScriptableObject
{
    public GameObject mapPrefab;

    [Header("Gameplay Settings")]
    public int maxRolls = 3; // số lượt lăn brush cho map này
}
