using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class TowerPlacementManager : MonoBehaviour
{
    [Header("Placement Settings")]
    public LayerMask groundLayer;
    public LayerMask pathLayer;
    public float minDistanceToPath = 1.5f;
    public float minDistanceBetweenTowers = 1.2f;

    [Header("Towers")]
    public List<TowerType> availableTowers = new List<TowerType>();

    [Header("Preview")]
    public GameObject previewPrefab;
    private GameObject currentPreview;
    private TowerType selectedTower;
    private bool isPlacing = false;

    private Camera mainCam;
    private GameManager gameManager;

    void Start()
    {
        mainCam = Camera.main;
        gameManager = FindObjectOfType<GameManager>();
        if (gameManager == null)
            Debug.LogError("GameManager not found in scene!");
    }

    void Update()
    {
        if (isPlacing && selectedTower != null)
        {
            UpdatePreview();
            if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
            {
                TryPlaceTower();
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CancelPlacement();
            }
        }
    }

    public void SelectTower(TowerType tower)
    {
        if (gameManager == null || gameManager.money < tower.cost)
        {
            Debug.Log("Not enough credits!");
            return;
        }

        selectedTower = tower;
        isPlacing = true;

        if (previewPrefab != null)
        {
            if (currentPreview != null) Destroy(currentPreview);
            currentPreview = Instantiate(previewPrefab);
        }
    }

    void UpdatePreview()
    {
        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        if (currentPreview != null)
        {
            currentPreview.transform.position = mousePos;
            bool valid = IsValidPlacement(mousePos);
            SpriteRenderer sr = currentPreview.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
            {
                Color c = valid ? new Color(0, 1, 1, 0.5f) : new Color(1, 0, 0.2f, 0.5f);
                sr.color = c;
            }
        }
    }

    bool IsValidPlacement(Vector3 position)
    {
        Collider2D[] pathHits = Physics2D.OverlapCircleAll(position, minDistanceToPath, pathLayer);
        if (pathHits.Length > 0) return false;

        Collider2D[] towerHits = Physics2D.OverlapCircleAll(position, minDistanceBetweenTowers);
        foreach (var hit in towerHits)
        {
            if (hit.CompareTag("Tower")) return false;
        }

        return true;
    }

    void TryPlaceTower()
    {
        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        if (IsValidPlacement(mousePos) && gameManager.SpendMoney(selectedTower.cost))
        {
            GameObject newTower = Instantiate(selectedTower.prefab, mousePos, Quaternion.identity);
            newTower.tag = "Tower";

            Tower towerComp = newTower.GetComponent<Tower>();
            if (towerComp == null)
                towerComp = newTower.AddComponent<Tower>();
            towerComp.Initialize(selectedTower);

            Debug.Log($"Placed {selectedTower.towerName} at {mousePos}");
            CancelPlacement();
        }
        else
        {
            Debug.Log("Invalid placement or insufficient funds");
        }
    }

    public void CancelPlacement()
    {
        isPlacing = false;
        selectedTower = null;
        if (currentPreview != null)
        {
            Destroy(currentPreview);
            currentPreview = null;
        }
    }
}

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
