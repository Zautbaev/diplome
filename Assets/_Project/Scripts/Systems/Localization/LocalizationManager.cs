using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalizationManager : MonoBehaviour
{
    public static event Action OnLanguageChanged;

    [Header("Добавь сюда файлы языков (English, Russian и т.д.)")]
    [SerializeField] private LocalizationData[] availableLanguages;

    private static LocalizationData _currentData;

    private void Awake()
    {
        if (availableLanguages == null || availableLanguages.Length == 0) return;

        int safeIndex = Mathf.Clamp(AppSettings.LanguageIndex, 0, availableLanguages.Length - 1);
        _currentData = availableLanguages[safeIndex];
        AppSettings.LanguageIndex = safeIndex;
    }

    public static string GetString(string key)
    {
        if (_currentData != null)
            return _currentData.GetText(key);

        return $"<{key}>";
    }

    public void SetLanguageByIndex(int index)
    {
        if (availableLanguages == null || availableLanguages.Length == 0) return;

        int safeIndex = Mathf.Clamp(index, 0, availableLanguages.Length - 1);
        _currentData = availableLanguages[safeIndex];
        AppSettings.LanguageIndex = safeIndex;

        StartCoroutine(NotifyNextFrame());
    }

    private IEnumerator NotifyNextFrame()
    {
        yield return null;
        OnLanguageChanged?.Invoke();
    }

    public List<string> GetLanguageNames()
    {
        List<string> names = new List<string>();
        if (availableLanguages != null)
        {
            foreach (var langData in availableLanguages)
                names.Add(langData.language.ToString());
        }
        return names;
    }
}