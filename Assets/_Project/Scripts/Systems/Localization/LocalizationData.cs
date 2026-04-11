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

    public void InitializeCache()
    {
        _cache = new Dictionary<string, string>();
        foreach (var pair in pairs)
        {
            if (!_cache.ContainsKey(pair.key))
            {
                _cache.Add(pair.key, pair.value);
            }
        }
    }

    public string GetText(string key)
    {
        if (_cache == null) InitializeCache();
        
        if (_cache.TryGetValue(key, out string result))
            return result;
            
        return $"<{key}>"; // Если перевод забыли добавить, увидим <ui_button_start>
    }
}