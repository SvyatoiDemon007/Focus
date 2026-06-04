using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CounterManager : MonoBehaviour
{
    public Text counterText;
    public GameObject counterCanvas;
    public GameObject menuCanvas;
    public TMP_Text penaltyText;

    private int count = 0;
    private int targetTime;
    private bool isCounting = true;

    void Start()
    {
        targetTime = PlayerPrefs.GetInt("TargetTime", 0);
        counterCanvas.SetActive(true);
        menuCanvas.SetActive(false);

        UpdateCounterText();
        StartCoroutine(IncrementCounter());
    }

    private IEnumerator IncrementCounter()
    {
        while (isCounting)
        {
            yield return new WaitForSeconds(60f); // 1 минута
            count++;
            UpdateCounterText();

            if (count >= targetTime)
            {
                isCounting = false;
                ShowMenuWithPenalty();
            }
        }
    }

    private void UpdateCounterText()
    {
        counterText.text = "" + count;
    }

    public void ShowMenuWithPenalty()
    {
        counterCanvas.SetActive(false);
        menuCanvas.SetActive(true);

        int penalty = Mathf.Max(0, targetTime - count);
        penaltyText.text = "Штрафное время: " + penalty + " мин.";
    }

    public void OnReturnToCounter()
    {
        menuCanvas.SetActive(false);
        counterCanvas.SetActive(true);
    }

    public void OnExit()
    {
        SceneManager.LoadScene("menu");
    }
}