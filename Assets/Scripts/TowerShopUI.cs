using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Builds shop buttons from the available tower list.
/// </summary>
public class TowerShopUI : MonoBehaviour
{
    public TowerPlacementManager placementManager;
    public GameObject towerButtonPrefab;
    public Transform buttonContainer;

    void Start()
    {
        if (placementManager == null)
            placementManager = FindObjectOfType<TowerPlacementManager>();

        PopulateShop();
    }

    void PopulateShop()
    {
        if (placementManager == null || buttonContainer == null) return;

        foreach (var tower in placementManager.availableTowers)
        {
            GameObject btnObj = Instantiate(towerButtonPrefab, buttonContainer);
            Button btn = btnObj.GetComponent<Button>();
            TMP_Text label = btnObj.GetComponentInChildren<TMP_Text>();

            if (label != null)
                label.text = $"{tower.towerName}\n{tower.cost} CR";

            btn.onClick.AddListener(() => placementManager.SelectTower(tower));
        }
    }
}