using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Управляет только звуковым микшером. Не зависит от UI.
/// </summary>
public class AudioController : MonoBehaviour
{
    [SerializeField] private AudioMixer mainMixer;

    private void Start()
    {
        ApplyGeneralVolume(AppSettings.GeneralVolume);
        ApplyBackgroundVolume(AppSettings.BackgroundVolume);
    }

    public void ApplyGeneralVolume(float linearVolume)
    {
        if (mainMixer != null)
            mainMixer.SetFloat("MasterVolume", LinearToDecibel(linearVolume));
    }

    public void ApplyBackgroundVolume(float linearVolume)
    {
        if (mainMixer != null)
            mainMixer.SetFloat("MusicVolume", LinearToDecibel(linearVolume));
    }

    private float LinearToDecibel(float linear)
    {
        // При linear = 0 возвращаем -144 дБ (полная тишина в AudioMixer).
        // Значение -80 дБ может быть всё ещё слышно на некоторых устройствах.
        return linear <= 0.0001f ? -144f : Mathf.Log10(linear) * 20f;
    }
}