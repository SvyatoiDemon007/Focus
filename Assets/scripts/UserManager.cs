using UnityEngine;

/// <summary>
///  ласс дл€ хранени€ информации о текущем пользователе и токенах авторизации.
/// —делан синглтоном и сохран€етс€ между сценами.
/// </summary>
public class UserManager : MonoBehaviour
{
    public static UserManager Instance;

    public User CurrentUser;
    public string AccessToken;
    public string RefreshToken;

    /// <summary>
    /// ”добное свойство, чтобы быстро получить ник текущего пользовател€.
    /// </summary>
    public string Nickname => CurrentUser != null ? CurrentUser.nickname : string.Empty;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("UserManager: дубликат уничтожен");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("UserManager: установлен и сохранЄн");
    }

    public void SetUser(User user, string accessToken, string refreshToken)
    {
        CurrentUser = user;
        AccessToken = accessToken;
        RefreshToken = refreshToken;

        Debug.Log($"UserManager: пользователь установлен Ч {user.nickname}");
    }
}
