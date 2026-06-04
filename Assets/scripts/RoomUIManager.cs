using UnityEngine;
using TMPro;

public class RoomUIManager : MonoBehaviour
{
    public static RoomUIManager Instance;

    [Header("UI Elements")]
    public TMP_Text roomCodeText;
    public TMP_Text playersListText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (RoomManager.Instance != null && !string.IsNullOrEmpty(RoomManager.Instance.roomId))
        {
            Debug.Log("UI обновляется при запуске сцены!");
            SetRoomCode(RoomManager.Instance.roomId);
            UpdatePlayersList(RoomManager.Instance.players);
        }
    }

    public void SetRoomCode(string roomId)
    {
        if (roomCodeText != null)
        {
            roomCodeText.text = $"{roomId}";
            Debug.Log($"Код комнаты установлен: {roomId}");
        }
        else
        {
            Debug.LogWarning("roomCodeText равен null! Проверьте Inspector.");
        }
    }

    public void UpdatePlayersList(RoomUser[] players)
    {
        if (playersListText == null)
        {
            Debug.LogWarning("playersListText равен null! Проверьте Inspector.");
            return;
        }

        playersListText.text = ""; 
        if (players != null && players.Length > 0)
        {
            foreach (var player in players)
            {
                playersListText.text += player.nickname + "\n";
            }
            Debug.Log($"Список игроков обновлён: {players.Length} игроков");
        }
        else
        {
            playersListText.text = "Нет игроков";
            Debug.Log("Список игроков пустой.");
        }
    }
}
