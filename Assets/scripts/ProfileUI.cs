using TMPro;
using UnityEngine;

public class ProfileUI : MonoBehaviour
{
    public TMP_Text[] nicknameTexts;
    public TMP_Text[] pointsTexts;
    public TMP_Text[] maxPointsTexts;
    public TMP_Text[] hoursTexts;
    public TMP_Text[] spentPointsTexts;

    void Start()
    {
        if (UserManager.Instance != null && UserManager.Instance.CurrentUser != null)
        {
            var user = UserManager.Instance.CurrentUser;

            string nickname = user.nickname;
            string points = $" {user.score.points}";
            string maxPoints = $" {user.score.maxPoints}";
            double hours = Mathf.Round((user.score.maxPoints / 60f) * 10f) / 10f;
            string hoursStr = $" {hours}";
            int spent = user.score.maxPoints - user.score.points;
            string spentStr = $" {spent}";

            SetTexts(nicknameTexts, nickname);
            SetTexts(pointsTexts, points);
            SetTexts(maxPointsTexts, maxPoints);
            SetTexts(hoursTexts, hoursStr);
            SetTexts(spentPointsTexts, spentStr);
        }
        else
        {
            Debug.LogError("Нет данных пользователя");
        }
    }

    private void SetTexts(TMP_Text[] texts, string value)
    {
        foreach (var text in texts)
        {
            if (text != null)
                text.text = value;
        }
    }
}