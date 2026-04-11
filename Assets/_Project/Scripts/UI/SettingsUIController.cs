using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using System.Collections.Generic;

public class SettingsUIController : MonoBehaviour
{
    [Header("Звук")]
    [SerializeField] private Slider generalVolSlider;
    [SerializeField] private Slider backgroundVolSlider;
    [SerializeField] private AudioController audioController;

    [Header("Графика")]
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown qualityDropdown;

    [Header("Локализация")]
    [SerializeField] private TMP_Dropdown languageDropdown;
    [SerializeField] private LocalizationManager localizationManager;

    private Resolution[] _resolutions;

    public void Init()
    {
        InitAudioUI();
        InitGraphicsUI();
        InitLanguageUI();
    }

    private void InitLanguageUI()
    {
        if (languageDropdown == null || localizationManager == null)
        {
            Debug.LogWarning("[SettingsUIController] Dropdown языка или LocalizationManager не назначены!");
            return;
        }

        languageDropdown.ClearOptions();
        languageDropdown.AddOptions(localizationManager.GetLanguageNames());
        languageDropdown.value = AppSettings.LanguageIndex;
        languageDropdown.RefreshShownValue();

        languageDropdown.onValueChanged.RemoveAllListeners();
        languageDropdown.onValueChanged.AddListener(index =>
        {
            localizationManager.SetLanguageByIndex(index);
        });
    }

    private void InitAudioUI()
    {
        if (generalVolSlider != null)
        {
            generalVolSlider.value = AppSettings.GeneralVolume;
            generalVolSlider.onValueChanged.RemoveAllListeners();
            generalVolSlider.onValueChanged.AddListener(val =>
            {
                AppSettings.GeneralVolume = val;
                if (audioController != null) audioController.ApplyGeneralVolume(val);
            });
        }

        if (backgroundVolSlider != null)
        {
            backgroundVolSlider.value = AppSettings.BackgroundVolume;
            backgroundVolSlider.onValueChanged.RemoveAllListeners();
            backgroundVolSlider.onValueChanged.AddListener(val =>
            {
                AppSettings.BackgroundVolume = val;
                if (audioController != null) audioController.ApplyBackgroundVolume(val);
            });
        }
    }

    private void InitGraphicsUI()
    {
        if (qualityDropdown != null)
        {
            qualityDropdown.value = AppSettings.QualityLevel;
            qualityDropdown.RefreshShownValue();
            qualityDropdown.onValueChanged.RemoveAllListeners();
            qualityDropdown.onValueChanged.AddListener(val =>
            {
                AppSettings.QualityLevel = val;
                QualitySettings.SetQualityLevel(val);
            });
        }

        if (resolutionDropdown != null)
        {
            // Resolution не реализует IEquatable, поэтому Distinct() не работает корректно.
            // Фильтруем вручную через HashSet по строке "ширина x высота".
            var seen = new HashSet<string>();
            var unique = new List<Resolution>();
            foreach (var r in Screen.resolutions)
            {
                string key = $"{r.width}x{r.height}";
                if (seen.Add(key))
                    unique.Add(new Resolution { width = r.width, height = r.height });
            }
            _resolutions = unique.ToArray();

            resolutionDropdown.ClearOptions();
            resolutionDropdown.AddOptions(_resolutions.Select(r => $"{r.width}×{r.height}").ToList());

            int savedRes = AppSettings.ResolutionIndex;
            resolutionDropdown.value = savedRes >= 0 ? savedRes : _resolutions.Length - 1;
            resolutionDropdown.RefreshShownValue();

            resolutionDropdown.onValueChanged.RemoveAllListeners();
            resolutionDropdown.onValueChanged.AddListener(index =>
            {
                Resolution res = _resolutions[index];
                Screen.SetResolution(res.width, res.height, Screen.fullScreen);
                AppSettings.ResolutionIndex = index;
            });
        }
    }
}