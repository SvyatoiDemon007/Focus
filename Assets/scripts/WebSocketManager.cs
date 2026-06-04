using NativeWebSocket;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class WebSocketManager : MonoBehaviour
{
    public static WebSocketManager Instance { get; private set; }

    private WebSocket websocket;
    private string currentRoomId;

    // Событие для текстовых сообщений
    public event Action<string> OnTextMessage;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Подключение к WebSocket-серверу
    /// </summary>
    public async Task Connect(string roomId, string accessToken)
    {
        currentRoomId = roomId;

        string wsUrl = $"ws://10.3.39.166:8080/ws";

        var headers = new Dictionary<string, string>
        {
            { "Authorization", $"Bearer {accessToken}" }
        };

        websocket = new WebSocket(wsUrl, headers);

        websocket.OnOpen += async () =>
        {
            Debug.Log(" WebSocket connected.");

            // Здесь можно сразу отправить STOMP CONNECT
            string connectFrame =
                "CONNECT\n" +
                "accept-version:1.0,1.1,1.2\n" +
                "heart-beat:10000,10000\n" +
                $"login:{currentRoomId}\n\n" +
                "\0";

            await SendFrame(connectFrame);
        };

        websocket.OnError += (e) =>
        {
            Debug.LogError("❌ WebSocket Error: " + e);
        };

        websocket.OnClose += (e) =>
        {
            Debug.LogWarning(" WebSocket closed with code: " + e);
        };

        websocket.OnMessage += (bytes) =>
        {
            string message = Encoding.UTF8.GetString(bytes);
            Debug.Log(" WebSocket Message Received: " + message);

            OnTextMessage?.Invoke(message);
        };

        await websocket.Connect();
    }

    /// <summary>
    /// Отправка текстового STOMP-фрейма
    /// </summary>
    public async Task SendFrame(string frame)
    {
        if (websocket != null && websocket.State == WebSocketState.Open)
        {
            var bytes = Encoding.UTF8.GetBytes(frame);
            await websocket.Send(bytes);
            Debug.Log(" Sent frame:\n" + frame);
        }
        else
        {
            Debug.LogWarning(" WebSocket не открыт.");
        }
    }

    /// <summary>
    /// Универсальная отправка JSON сообщений (если нужно)
    /// </summary>
    public async Task SendJson(object obj)
    {
        string json = JsonUtility.ToJson(obj);
        await SendFrame(json + "\0"); // STOMP требует \0 в конце
    }

    private void Update()
    {
        websocket?.DispatchMessageQueue();
    }

    private async void OnApplicationQuit()
    {
        if (websocket != null)
        {
            await websocket.Close();
        }
    }
}
