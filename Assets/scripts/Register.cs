using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;

public class RegisterManager : MonoBehaviour
{
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public TMP_InputField confirmPasswordInput;
    public Button registerButton;

    private static readonly HttpClient client = new HttpClient();

    [System.Serializable]
    public class RegisterData
    {
        public string nickname;
        public string password;
    }

    [System.Serializable]
    public class Score
    {
        public int points;
        public int maxPoints;
    }

    [System.Serializable]
    public class Skin
    {
        public string skinName;
        public int price;
    }

    [System.Serializable]
    public class User
    {
        public string nickname;
        public Score score;
        public Skin skin;
        public Skin[] skins;
    }

    [System.Serializable]
    public class RegisterResponse
    {
        public User user;
        public string accessToken;
        public string refreshToken;
    }

    void Start()
    {
        registerButton.onClick.AddListener(OnRegisterClicked);
    }

    void OnRegisterClicked()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;
        string confirmPassword = confirmPasswordInput.text;

        if (password != confirmPassword)
        {
            Debug.LogError("Пароли не совпадают!");
            return;
        }

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            Debug.LogError("Поля не должны быть пустыми!");
            return;
        }

        SendRegisterRequest(username, password);
    }

    async void SendRegisterRequest(string username, string password)
    {
        string url = "http://10.3.39.166:8080/auth/signup";

        RegisterData data = new RegisterData
        {
            nickname = username,
            password = password
        };

        string json = JsonUtility.ToJson(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            HttpResponseMessage response = await client.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                string responseBody = await response.Content.ReadAsStringAsync();
                Debug.Log("Регистрация успешна! Ответ: " + responseBody);

                // Парсим ответ
                RegisterResponse registerResponse = JsonUtility.FromJson<RegisterResponse>(responseBody);

                // Сохраняем токены в PlayerPrefs (или в ScriptableObject/файле, если нужно безопаснее)
                PlayerPrefs.SetString("accessToken", registerResponse.accessToken);
                PlayerPrefs.SetString("refreshToken", registerResponse.refreshToken);
                PlayerPrefs.Save();

                // Загружаем сцену меню
                SceneManager.LoadScene("Menu");
            }
            else
            {
                Debug.LogError("Ошибка регистрации: " + response.StatusCode);
            }
        }
        catch (HttpRequestException e)
        {
            Debug.LogError("Ошибка при запросе: " + e.Message);
        }
    }
}