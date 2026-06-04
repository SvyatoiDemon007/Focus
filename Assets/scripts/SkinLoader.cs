using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class SkinLoader : MonoBehaviour
{

    public Image skinImage; // UI Image, куда подставим спрайт

    public void LoadSkinSprite(string skinName)
    {
        Debug.Log($"[SkinLoader] Попытка загрузить скин: {skinName}");

        string[] characterNames = { "Рыцарь", "Зомби", "Болотник", "Гриб", "Разбойник", "Маг", "Ангел", "Демон" };
        string path;

        if (characterNames.Contains(skinName))
        {
            // Это базовый персонаж
            path = $"arts/Skins/персонажи/personashi/{skinName}/{skinName}";
            Debug.Log($"[SkinLoader] Определено как обычный персонаж. Путь: {path}");
        }
        else
        {
            // Это скин. Найдём путь.
            path = FindSkinPath(skinName);
            if (!string.IsNullOrEmpty(path))
            {
                Debug.Log($"[SkinLoader] Определено как скин. Путь: {path}");
            }
            else
            {
                Debug.LogWarning($"[SkinLoader] Не удалось определить путь для скина: {skinName}");
                return;
            }
        }

        Sprite sprite = Resources.Load<Sprite>(path);

        if (sprite != null)
        {
            skinImage.sprite = sprite;
            Debug.Log($"[SkinLoader] Скин успешно загружен и установлен: {skinName}");
        }
        else
        {
            Debug.LogError($"[SkinLoader] Спрайт не найден по пути: Resources/{path}. Убедись, что файл находится в папке Resources и путь указан без расширения.");
        }
    }

    private string FindSkinPath(string skinName)
    {
        Dictionary<string, List<string>> skins = new Dictionary<string, List<string>> {
            { "Рыцарь", new List<string>{ "Копьеносец", "Берсерк", "Паладин-мечник", "Паладин-копьеносец", "Паладин-берсерк" } },
            { "Зомби", new List<string>{ "Зомби-каратист", "Зомби-женщина", "Зомби-мафия" } },
            { "Болотник", new List<string>{ "Грязный болотник", "Болотник сантехник К", "Болотник сантехник З" } },
            { "Гриб", new List<string>{ "Мухомор" } },
            { "Разбойник", new List<string>{ "Фиолетовый разбойник", "Разбойник-денди", "Разбойник-денди 2" } },
            { "Маг", new List<string>{ "Алый маг", "Черный маг", "Белый маг", "Розовый маг" } }
        };

        foreach (var kvp in skins)
        {
            if (kvp.Value.Contains(skinName))
            {
                Debug.Log($"[SkinLoader] Скин \"{skinName}\" принадлежит персонажу \"{kvp.Key}\"");
                return $"arts/Skins/скины/personashi/{kvp.Key}/{skinName}";
            }
        }

        Debug.LogWarning($"[SkinLoader] Не удалось найти владельца для скина: {skinName}");
        return string.Empty;
    }
}