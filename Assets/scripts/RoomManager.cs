using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public static RoomManager Instance;

    public string roomId { get; private set; }
    public int lifetime { get; private set; }
    public RoomUser[] players { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    public void InitRoom(string roomId, int lifetime, RoomUser[] players)
    {
        this.roomId = roomId;
        this.lifetime = lifetime;
        this.players = players;

        Debug.Log("Комната инициализирована!");

        if (RoomUIManager.Instance != null)
        {
            RoomUIManager.Instance.SetRoomCode(roomId);
            RoomUIManager.Instance.UpdatePlayersList(players);
        }
    }

    public void UpdatePlayers(RoomUser[] players)
    {
        this.players = players;

        if (RoomUIManager.Instance != null)
            RoomUIManager.Instance.UpdatePlayersList(players);
    }
}