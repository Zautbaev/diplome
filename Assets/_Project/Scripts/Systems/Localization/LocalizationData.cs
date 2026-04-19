using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewLanguage", menuName = "Localization/Language Data")]
public class LocalizationData : ScriptableObject
{
    [Tooltip("Используем встроенный в Unity список языков")]
    public SystemLanguage language;

    [System.Serializable]
    public class LocalizationPair
    {
        public string key; // Теперь это строка! Например: "ui_button_start"
        [TextArea(1, 3)] public string value;
    }

    public List<LocalizationPair> pairs = new List<LocalizationPair>();

    // Скрытый словарь для мгновенного поиска (O(1)) текста по ключу
    private Dictionary<string, string> _cache;

    private static string NormalizeKey(string key)
    {
        return string.IsNullOrWhiteSpace(key) ? string.Empty : key.Trim();
    }

    public void InitializeCache()
    {
        _cache = new Dictionary<string, string>();
        foreach (var pair in pairs)
        {
            string normalizedKey = NormalizeKey(pair.key);
            if (string.IsNullOrEmpty(normalizedKey)) continue;

            if (!_cache.ContainsKey(normalizedKey))
                _cache.Add(normalizedKey, pair.value);
        }
    }

    public string GetText(string key)
    {
        if (_cache == null) InitializeCache();

        string normalizedKey = NormalizeKey(key);
        if (!string.IsNullOrEmpty(normalizedKey) && _cache.TryGetValue(normalizedKey, out string result))
            return result;

        return $"<{key}>"; // Если перевод забыли добавить, увидим <ui_button_start>
    }
}