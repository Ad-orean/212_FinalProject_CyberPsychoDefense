using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Data container for one level (money, lives, and waves).
/// </summary>
[CreateAssetMenu(fileName = "NewLevel", menuName = "TowerDefense/Level Data")]
public class LevelData : ScriptableObject
{
    public string levelName = "Level 1";
    public int startingMoney = 650;
    public int startingLives = 40;

    [System.Serializable]
    public class Wave
    {
        public int bloonCount = 20;
        public float spawnInterval = 0.5f;
        public float bloonSpeed = 2f;
        public int reward = 100;
    }

    public List<Wave> waves = new List<Wave>();
}