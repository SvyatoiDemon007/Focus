using UnityEngine;
using System.Threading.Tasks;

public class RoomConnector : MonoBehaviour
{
    private async void Start()
    {
        if (RoomManager.Instance == null)
        {
            Debug.LogError("RoomManager.Instance is null — комната не инициализирована.");
            return;
        }

        Debug.Log("Подключаюсь к WebSocket в комнате: " + RoomManager.Instance.roomId);
        await WebSocketManager.Instance.Connect(RoomManager.Instance.roomId, UserManager.Instance.AccessToken);
    }
}