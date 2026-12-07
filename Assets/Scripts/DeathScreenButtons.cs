using UnityEngine;

public class DeathScreenButtons : MonoBehaviour
{
    public void Retry()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RestartLevel();
    }

    public void MainMenu()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.ReturnToTitle();
    }
}