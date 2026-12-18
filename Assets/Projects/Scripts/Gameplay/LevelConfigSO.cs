using System;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelConfig_", menuName = "Game/LevelConfig")]
public class LevelConfigSO : ScriptableObject
{
    [Serializable]
    public class Level
    {
        public string levelName;
        public int levelIndex;
        public GameObject levelPrefab;
        [Range(10, 180)]
        public float countdownTime = 30f;
    }

    public Level[] levels;

    public GameObject GetLevel(int index)
    {

        foreach (var level in levels)
        {
            if (level.levelIndex == index)
            {
                return level.levelPrefab;
            }
        }

        Debug.LogError($"There is no level {index}");
        return null;
    }
}