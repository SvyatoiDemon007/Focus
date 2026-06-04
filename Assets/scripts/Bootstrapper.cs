using UnityEngine;

public class Bootstrapper : MonoBehaviour
{
    [Header("Prefabs to Auto-Spawn")]
    public GameObject userManagerPrefab;
    public GameObject webSocketManagerPrefab;

    private void Awake()
    {
        // Создаём UserManager, если его нет
        if (UserManager.Instance == null && userManagerPrefab != null)
        {
            Instantiate(userManagerPrefab);
        }

        // Создаём WebSocketManager, если его нет
        if (WebSocketManager.Instance == null && webSocketManagerPrefab != null)
        {
            Instantiate(webSocketManagerPrefab);
        }
    }
}
