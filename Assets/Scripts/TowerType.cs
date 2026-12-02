using UnityEngine;

[System.Serializable]
public class TowerType
{
    public string towerName = "Dart Drone";
    public int cost = 250;
    public GameObject prefab;
    public float range = 5f;
    public float fireRate = 1f;
    public int damage = 1;
}
