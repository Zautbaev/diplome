using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalizationManager : MonoBehaviour
{
    public static event Action OnLanguageChanged;

    [Header("Добавь сюда файлы языков (English, Russian и т.д.)")]
    [SerializeField] private LocalizationData[] availableLanguages;

    private static LocalizationManager _instance;
    private static LocalizationData _currentData;
    private bool _initialized;

    private static string NormalizeKey(string key)
    {
        return string.IsNullOrWhiteSpace(key) ? string.Empty : key.Trim();
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Debug.LogWarning("[LocalizationManager] В сцене найдено несколько LocalizationManager. Используется первый экземпляр.");
            return;
        }

        _instance = this;
        EnsureInitialized();
    }

    private void OnDestroy()
    {
        if (_instance == this)
            _instance = null;
    }

    private void EnsureInitialized()
    {
        if (_initialized) return;
        if (availableLanguages == null || availableLanguages.Length == 0) return;

        for (int i = 0; i < availableLanguages.Length; i++)
        {
            if (availableLanguages[i] != null)
                availableLanguages[i].InitializeCache();
        }

        int safeIndex = Mathf.Clamp(AppSettings.LanguageIndex, 0, availableLanguages.Length - 1);
        _currentData = availableLanguages[safeIndex];
        AppSettings.LanguageIndex = safeIndex;

        _initialized = true;
        StartCoroutine(NotifyNextFrame());
    }

    public static string GetString(string key)
    {
        key = NormalizeKey(key);
        if (string.IsNullOrEmpty(key)) return "<missing_key>";

        if (_currentData == null && _instance != null)
            _instance.EnsureInitialized();

        if (_currentData != null)
            return _currentData.GetText(key);

        return $"<{key}>";
    }

    public void SetLanguageByIndex(int index)
    {
        EnsureInitialized();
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