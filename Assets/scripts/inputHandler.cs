using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StartTimer : MonoBehaviour
{
    public TMP_InputField timeInput;
    public TMP_Text errorText;

    public void OnStartButtonClicked()
    {
        string input = timeInput.text;

        if (string.IsNullOrWhiteSpace(input))
        {
            errorText.text = "¬ведите число!";
            return;
        }

        if (!int.TryParse(input, out int minutes) || minutes <= 0)
        {
            errorText.text = "¬ведите положительное число!";
            return;
        }

        PlayerPrefs.SetInt("TargetTime", minutes);
        PlayerPrefs.Save();

        SceneManager.LoadScene("komnata");
    }
}