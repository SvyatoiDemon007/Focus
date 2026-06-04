using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;  
using System.Collections;

public class GlavnayaSceneManager : MonoBehaviour
{
    public TMP_Text timerText;
    public Button exitButton;

    private int remainingMinutes;
    private StompClient stomp;

    private void Start()
    {
        stomp = new StompClient(WebSocketManager.Instance);

        remainingMinutes = RoomManager.Instance.lifetime;
        UpdateTimerUI();

        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitButtonClicked);

        StartCoroutine(TimerCoroutine());
    }

    private IEnumerator TimerCoroutine()
    {
        while (remainingMinutes > 0)
        {
            yield return new WaitForSeconds(60f);
            remainingMinutes--;
            UpdateTimerUI();
        }

        ExitToMenu();
    }

    private void UpdateTimerUI()
    {
        timerText.text = $"{remainingMinutes}";
    }

    private async void OnExitButtonClicked()
    {
        await stomp.TerminateGame();
        ExitToMenu();
    }

    private void ExitToMenu()
    {
        SceneManager.LoadScene("menu");
    }
}
