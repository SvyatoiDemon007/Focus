using System;
using System.Threading.Tasks;
using UnityEngine;

public class StompClient
{
    private WebSocketManager ws;

    public event Action OnConnected;
    public event Action<string> OnMessageReceived;
    public event Action<string> OnErrorReceived;

    public StompClient(WebSocketManager wsManager)
    {
        ws = wsManager;
        ws.OnTextMessage += HandleMessage;
    }

    public async Task Connect(string roomId, string nickname)
    {
        // STOMP CONNECT frame
        string connectFrame =
            $"CONNECT\n" +
            $"accept-version:1.0,1.1,1.2\n" +
            $"heart-beat:10000,10000\n" +
            $"login:{roomId}\n" +
            $"user-name:{nickname}\n\n" +
            "\0";

        await ws.SendFrame(connectFrame);
        Debug.Log("➡️ Отправлен CONNECT");
    }

    private async void HandleMessage(string message)
    {
        Debug.Log("⬅️ Получено сообщение:\n" + message);

        if (message.StartsWith("CONNECTED"))
        {
            OnConnected?.Invoke();
        }
        else if (message.StartsWith("MESSAGE"))
        {
            int jsonStart = message.IndexOf('{');
            if (jsonStart >= 0)
            {
                string json = message.Substring(jsonStart).TrimEnd('\0');
                OnMessageReceived?.Invoke(json);
            }
        }
        else if (message.StartsWith("ERROR"))
        {
            OnErrorReceived?.Invoke(message);
        }
    }

    public async Task Subscribe(string roomId)
    {
        string subRoom =
            $"SUBSCRIBE\n" +
            $"id:sub-0\n" +
            $"destination:/queue/{roomId}\n\n" +
            "\0";

        string subUser =
            $"SUBSCRIBE\n" +
            $"id:sub-1\n" +
            $"destination:/user/queue/{roomId}\n\n" +
            "\0";

        await ws.SendFrame(subRoom);
        await ws.SendFrame(subUser);

        Debug.Log("➡️ Подписка на очереди");
    }

    public async Task StartGame()
    {
        string startFrame =
            $"SEND\n" +
            $"destination:/app/rooms.start\n" +
            $"content-length:0\n\n" +
            "\0";

        await ws.SendFrame(startFrame);
        Debug.Log("➡️ Запуск игры");
    }

    public async Task TerminateGame()
    {
        string terminateFrame =
            $"SEND\n" +
            $"destination:/app/rooms.terminate\n" +
            $"content-length:0\n\n" +
            "\0";

        await ws.SendFrame(terminateFrame);
        Debug.Log("➡️ Досрочное завершение игры");
    }
}
