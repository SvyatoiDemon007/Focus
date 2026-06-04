using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class LoginRequest
{
    public string nickname;
    public string password;

    public LoginRequest(string nickname, string password)
    {
        this.nickname = nickname;
        this.password = password;
    }
}

public class Login : MonoBehaviour
{
    public TMP_InputField nicknameInput;
    public TMP_InputField passwordInput;

    private static readonly HttpClient client = new HttpClient();

    public void OnLoginButtonClicked()
    {
        string nickname = nicknameInput.text;
        string password = passwordInput.text;

        _ = SendLoginRequest(nickname, password);
    }

    private async Task SendLoginRequest(string nickname, string password)
    {
        string url = "http://10.3.39.166:8080/auth/signin";

        var json = JsonUtility.ToJson(new LoginRequest(nickname, password));

        try
        {
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PostAsync(url, content);

            string responseBody = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                Debug.Log("Login Success: " + responseBody);

                LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(responseBody);
                UserManager.Instance.SetUser(loginResponse.user, loginResponse.accessToken, loginResponse.refreshToken);

                SceneManager.LoadScene("Menu");
            }
            else
            {
                Debug.LogError("Login Failed: " + response.StatusCode);
                Debug.LogError("Response: " + responseBody);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Exception: " + ex.Message);
        }
    }
}