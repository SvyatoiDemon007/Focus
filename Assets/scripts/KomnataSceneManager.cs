using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // нужно для Button

public class KomnataSceneManager : MonoBehaviour
{
    public Button startButton;
    public Button exitButton;

    private StompClient stomp;

    private async void Start()
    {
        stomp = new StompClient(WebSocketManager.Instance);

        stomp.OnConnected += () =>
        {
            Debug.Log("STOMP подключен, подписываюсь...");
            _ = stomp.Subscribe(RoomManager.Instance.roomId);
        };

        stomp.OnMessageReceived += (msg) =>
        {
            Debug.Log("Сообщение от сервера: " + msg);
        };

        await stomp.Connect(RoomManager.Instance.roomId, UserManager.Instance.CurrentUser.nickname);

        if (startButton != null)
            startButton.onClick.AddListener(OnStartButtonClicked);

        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitButtonClicked);
    }

    private async void OnStartButtonClicked()
    {
        await stomp.StartGame();
        SceneManager.LoadScene("Glavnaya");
    }

    private async void OnExitButtonClicked()
    {
        await stomp.TerminateGame();
        SceneManager.LoadScene("menu");
    }
}
