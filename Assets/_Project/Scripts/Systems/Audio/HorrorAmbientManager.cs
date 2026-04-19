using UnityEngine;
using UnityEngine.Audio;
using System.Collections;

public class HorrorAmbientManager : MonoBehaviour
{
    [Header("Base Ambient (Гул помещения)")]
    [SerializeField] private AudioSource baseAmbientSource;
    [SerializeField] private AudioClip baseAmbientClip;
    [Range(0f, 1f)] public float baseAmbientVolume = 0.5f;

    [Header("Random Spooky Sounds (Скрипы, шорохи)")]
    [SerializeField] private AudioClip[] randomScarySounds;
    [SerializeField] private AudioMixerGroup sfxMixerGroup; // Сюда кидаем группу SFX из твоего микшера
    
    [Header("Timing Settings")]
    [SerializeField] private float minTimeBetweenSounds = 5f;
    [SerializeField] private float maxTimeBetweenSounds = 15f;

    [Header("Spatial Settings (Для 3D звука)")]
    [SerializeField] private Transform playerTransform; // Кто слушает (игрок)
    [SerializeField] private float spawnRadius = 10f; // Как далеко от игрока может появиться звук

    private Coroutine _randomSoundCoroutine;

    private void Start()
    {
        PlayBaseAmbient();
        RestartRandomRoutineIfNeeded();
    }

    public void ChangeAmbient(AudioClip newBaseAmbient, AudioClip[] newScarySounds)
    {
        baseAmbientClip = newBaseAmbient;
        randomScarySounds = newScarySounds ?? System.Array.Empty<AudioClip>();

        PlayBaseAmbient();
        RestartRandomRoutineIfNeeded();
    }

    private void PlayBaseAmbient()
    {
        if (baseAmbientSource == null)
        {
            return;
        }

        if (baseAmbientClip == null)
        {
            baseAmbientSource.Stop();
            baseAmbientSource.clip = null;
            return;
        }

        baseAmbientSource.clip = baseAmbientClip;
        baseAmbientSource.loop = true;
        baseAmbientSource.volume = baseAmbientVolume;
        baseAmbientSource.Play();
    }

    private void RestartRandomRoutineIfNeeded()
    {
        if (_randomSoundCoroutine != null)
        {
            StopCoroutine(_randomSoundCoroutine);
            _randomSoundCoroutine = null;
        }

        if (randomScarySounds != null && randomScarySounds.Length > 0)
        {
            _randomSoundCoroutine = StartCoroutine(RandomSoundRoutine());
        }
    }

    private IEnumerator RandomSoundRoutine()
    {
        while (true)
        {
            // Ждем случайное время
            float waitTime = Random.Range(minTimeBetweenSounds, maxTimeBetweenSounds);
            yield return new WaitForSeconds(waitTime);

            // Играем звук
            PlayRandomScarySound();
        }
    }

    private void PlayRandomScarySound()
    {
        if (randomScarySounds == null || randomScarySounds.Length == 0 || playerTransform == null)
        {
            return;
        }

        // Выбираем случайный звук из массива
        AudioClip clipToPlay = randomScarySounds[Random.Range(0, randomScarySounds.Length)];
        if (clipToPlay == null)
        {
            return;
        }

        // Вычисляем случайную позицию вокруг игрока (сфера)
        Vector3 randomPos = playerTransform.position + Random.onUnitSphere * spawnRadius;
        
        // P.T. трюк: иногда звуки звучат прямо за спиной (убираем высоту, чтобы звук был на уровне ушей)
        randomPos.y = playerTransform.position.y;

        // Создаем временный объект для воспроизведения 3D-звука
        GameObject tempAudioObj = new GameObject("ScarySound_" + clipToPlay.name);
        tempAudioObj.transform.position = randomPos;
        
        AudioSource source = tempAudioObj.AddComponent<AudioSource>();
        source.clip = clipToPlay;
        source.outputAudioMixerGroup = sfxMixerGroup; // Подключаем к твоему микшеру!
        
        // Настройки 3D (чтобы звук имел позицию в пространстве)
        source.spatialBlend = 1f; // 1 = полностью 3D
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.minDistance = 1f;
        source.maxDistance = spawnRadius * 1.5f;

        // Немного меняем Pitch, чтобы один и тот же скрип звучал всегда по-разному (эффект паранойи)
        source.pitch = Random.Range(0.85f, 1.15f);
        source.volume = Random.Range(0.4f, 0.8f);

        source.Play();

        // Уничтожаем объект после окончания звука
        Destroy(tempAudioObj, clipToPlay.length / source.pitch);
    }
}