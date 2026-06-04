using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomCreator : MonoBehaviour
{
    public TMP_InputField durationInput;

    private static readonly HttpClient client = new HttpClient();

    public void OnCreateRoomButtonClicked()
    {
        if (int.TryParse(durationInput.text, out int duration))
        {
            _ = SendCreateRoomRequest(duration);
        }
        else
        {
            Debug.LogError(" Неверное значение времени.");
        }
    }

    private async Task SendCreateRoomRequest(int duration)
    {
        string url = $"http://10.3.39.166:8080/room/add?lifetime={duration}";
        var content = new StringContent("{}", Encoding.UTF8, "application/json");

        try
        {
            if (UserManager.Instance == null)
            {
                Debug.LogError(" UserManager.Instance is null — возможно, сцена была запущена напрямую без входа.");
                return;
            }

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", UserManager.Instance.AccessToken);

            HttpResponseMessage response = await client.PostAsync(url, content);
            string responseBody = await response.Content.ReadAsStringAsync();

            Debug.Log(" JSON от сервера: " + responseBody);

            if (response.IsSuccessStatusCode)
            {
                RoomCreateResponse roomData = JsonUtility.FromJson<RoomCreateResponse>(responseBody);
                Debug.Log(" Комната создана:");
                Debug.Log("roomId: " + roomData?.roomId);
                Debug.Log("lifetime: " + roomData?.lifetime);
                Debug.Log("players count: " + (roomData?.players?.Length ?? 0));

                // сохраняем данные комнаты
                RoomManager.Instance.InitRoom(roomData.roomId, roomData.lifetime, roomData.players);

                // запускаем подключение, но НЕ ждём его
                _ = WebSocketManager.Instance.Connect(roomData.roomId, UserManager.Instance.AccessToken);

                // сразу грузим сцену
                Debug.Log("➡️ Загружаю сцену komnata...");
                SceneManager.LoadScene("komnata");
            }
            else
            {
                Debug.LogError("❌ Ошибка при создании комнаты: " + response.StatusCode);
                Debug.LogError("Ответ: " + responseBody);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("❌ Ошибка подключения: " + ex.Message);
        }
    }
}
