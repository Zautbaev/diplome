using TMPro;
using UnityEngine;

public class UITextLocalizer : MonoBehaviour
{
    [Tooltip("Строковый ключ для перевода (например: ui_button_start)")]
    [SerializeField] private string key;

    private TextMeshProUGUI _label;

    private static string NormalizeKey(string rawKey)
    {
        return string.IsNullOrWhiteSpace(rawKey) ? string.Empty : rawKey.Trim();
    }

    public string GetKey() => key;

    private void Awake()
    {
        _label = GetComponent<TextMeshProUGUI>();
        if (_label == null)
            _label = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        LocalizationManager.OnLanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        LocalizationManager.OnLanguageChanged -= Refresh;
    }

    private void Refresh()
    {
        if (_label == null) _label = GetComponent<TextMeshProUGUI>();
        if (_label == null) _label = GetComponentInChildren<TextMeshProUGUI>();

        string normalizedKey = NormalizeKey(key);
        if (_label != null && !string.IsNullOrEmpty(normalizedKey))
            _label.text = LocalizationManager.GetString(normalizedKey);
    }
}