using System.Collections;
using HorrorGame.Systems.Events;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AdaptiveMusicController : MonoBehaviour
{
    [System.Serializable]
    private class LocationMusicEntry
    {
        public string locationId;
        public AudioClip clip;
        public bool loop = true;
    }

    [System.Serializable]
    private class EventMusicEntry
    {
        public string eventId;
        public AudioClip clip;
        public bool loop;
    }

    [System.Serializable]
    private class InteractionMusicEntry
    {
        public MonoBehaviour interactionSource;
        public AudioClip clip;
        public bool loop;
    }

    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;

    [Header("Default")]
    [SerializeField] private AudioClip defaultMusic;
    [SerializeField] private bool defaultLoop = true;
    [SerializeField] private bool useSceneNameAsLocation = true;

    [Header("Transitions")]
    [SerializeField] private float transitionFadeDuration = 0.6f;

    [Header("Location Music")]
    [SerializeField] private LocationMusicEntry[] locationMusic;

    [Header("Event Music")]
    [SerializeField] private EventMusicEntry[] eventMusic;

    [Header("Interaction Music")]
    [SerializeField] private InteractionMusicEntry[] interactionMusic;

    private Coroutine _transitionCoroutine;
    private Coroutine _returnToLocationCoroutine;
    private string _currentLocationId = string.Empty;

    private void Awake()
    {
        if (musicSource == null)
        {
            musicSource = GetComponent<AudioSource>();
        }
    }

    private void OnEnable()
    {
        GlobalEventBus.EventRaised += HandleGlobalEvent;
    }

    private void OnDisable()
    {
        GlobalEventBus.EventRaised -= HandleGlobalEvent;
    }

    private void Start()
    {
        if (useSceneNameAsLocation)
        {
            OnLocationEntered(SceneManager.GetActiveScene().name);
            return;
        }

        PlayTrack(defaultMusic, defaultLoop, false);
    }

    public void OnLocationEntered(string locationId)
    {
        _currentLocationId = string.IsNullOrWhiteSpace(locationId) ? SceneManager.GetActiveScene().name : locationId;
        GameProgressManager.Data.currentLocationId = _currentLocationId;

        if (_returnToLocationCoroutine != null)
        {
            StopCoroutine(_returnToLocationCoroutine);
            _returnToLocationCoroutine = null;
        }

        var entry = FindLocationEntry(_currentLocationId);
        if (entry != null)
        {
            PlayTrack(entry.clip, entry.loop, true);
            return;
        }

        PlayTrack(defaultMusic, defaultLoop, true);
    }

    private void HandleGlobalEvent(string eventId, Object sender)
    {
        var interactionEntry = FindInteractionEntry(sender);
        if (interactionEntry != null)
        {
            PlayEventTrack(interactionEntry.clip, interactionEntry.loop);
            return;
        }

        var eventEntry = FindEventEntry(eventId);
        if (eventEntry != null)
        {
            PlayEventTrack(eventEntry.clip, eventEntry.loop);
        }
    }

    private void PlayEventTrack(AudioClip clip, bool loop)
    {
        if (clip == null)
        {
            return;
        }

        PlayTrack(clip, loop, true);

        if (!loop)
        {
            if (_returnToLocationCoroutine != null)
            {
                StopCoroutine(_returnToLocationCoroutine);
            }

            _returnToLocationCoroutine = StartCoroutine(ReturnToLocationAfter(clip.length));
        }
    }

    private IEnumerator ReturnToLocationAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        _returnToLocationCoroutine = null;
        OnLocationEntered(_currentLocationId);
    }

    private void PlayTrack(AudioClip clip, bool loop, bool withFade)
    {
        if (musicSource == null || clip == null)
        {
            return;
        }

        if (!withFade || transitionFadeDuration <= 0f)
        {
            musicSource.clip = clip;
            musicSource.loop = loop;
            musicSource.Play();
            return;
        }

        if (_transitionCoroutine != null)
        {
            StopCoroutine(_transitionCoroutine);
        }

        _transitionCoroutine = StartCoroutine(FadeToTrack(clip, loop));
    }

    private IEnumerator FadeToTrack(AudioClip clip, bool loop)
    {
        float originalVolume = musicSource.volume;
        float timer = 0f;

        while (timer < transitionFadeDuration)
        {
            timer += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(originalVolume, 0f, timer / transitionFadeDuration);
            yield return null;
        }

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();

        timer = 0f;
        while (timer < transitionFadeDuration)
        {
            timer += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(0f, originalVolume, timer / transitionFadeDuration);
            yield return null;
        }

        musicSource.volume = originalVolume;
        _transitionCoroutine = null;
    }

    private LocationMusicEntry FindLocationEntry(string locationId)
    {
        if (locationMusic == null)
        {
            return null;
        }

        for (int i = 0; i < locationMusic.Length; i++)
        {
            var entry = locationMusic[i];
            if (entry != null && !string.IsNullOrWhiteSpace(entry.locationId) && entry.locationId == locationId)
            {
                return entry;
            }
        }

        return null;
    }

    private EventMusicEntry FindEventEntry(string eventId)
    {
        if (eventMusic == null || string.IsNullOrWhiteSpace(eventId))
        {
            return null;
        }

        for (int i = 0; i < eventMusic.Length; i++)
        {
            var entry = eventMusic[i];
            if (entry != null && !string.IsNullOrWhiteSpace(entry.eventId) && entry.eventId == eventId)
            {
                return entry;
            }
        }

        return null;
    }

    private InteractionMusicEntry FindInteractionEntry(Object sender)
    {
        if (interactionMusic == null || sender == null)
        {
            return null;
        }

        for (int i = 0; i < interactionMusic.Length; i++)
        {
            var entry = interactionMusic[i];
            if (entry != null && entry.interactionSource == sender)
            {
                return entry;
            }
        }

        return null;
    }
}
