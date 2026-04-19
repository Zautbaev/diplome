using UnityEngine;

/// <summary>
/// Управляет только системными настройками (звук, графика, язык).
/// </summary>
public static class AppSettings
{
    private const string KeyLang     = "App_Lang";
    private const string KeyLangSet  = "App_LangSelected";
    private const string KeyGenVol   = "App_GenVol";
    private const string KeyBgVol    = "App_BgVol";
    private const string KeyResIdx   = "App_ResIdx";
    private const string KeyQuality  = "App_Quality";
    private const string KeyGender   = "App_PlayerGender";

    // ─── Язык ─────────────────────────────────────────────────────────────────

    public static int LanguageIndex
    {
        get => PlayerPrefs.GetInt(KeyLang, 0);
        set
        {
            PlayerPrefs.SetInt(KeyLang, value);
            PlayerPrefs.SetInt(KeyLangSet, 1);
            PlayerPrefs.Save();
        }
    }

    public static bool IsLanguageSelected => PlayerPrefs.GetInt(KeyLangSet, 0) == 1;

    // ─── Аудио ────────────────────────────────────────────────────────────────

    public static float GeneralVolume
    {
        get => PlayerPrefs.GetFloat(KeyGenVol, 0.75f);
        set { PlayerPrefs.SetFloat(KeyGenVol, value); PlayerPrefs.Save(); }
    }

    public static float BackgroundVolume
    {
        get => PlayerPrefs.GetFloat(KeyBgVol, 0.5f);
        set { PlayerPrefs.SetFloat(KeyBgVol, value); PlayerPrefs.Save(); }
    }

    // ─── Графика ──────────────────────────────────────────────────────────────

    public static int ResolutionIndex
    {
        get => PlayerPrefs.GetInt(KeyResIdx, -1);
        set { PlayerPrefs.SetInt(KeyResIdx, value); PlayerPrefs.Save(); }
    }

    public static int QualityLevel
    {
        get => PlayerPrefs.GetInt(KeyQuality, QualitySettings.GetQualityLevel());
        set { PlayerPrefs.SetInt(KeyQuality, value); PlayerPrefs.Save(); }
    }

    public static PlayerGender PlayerGender
    {
        get => (PlayerGender)PlayerPrefs.GetInt(KeyGender, (int)PlayerGender.Unspecified);
        set { PlayerPrefs.SetInt(KeyGender, (int)value); PlayerPrefs.Save(); }
    }
}