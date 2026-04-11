using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HouseEntrance : MonoBehaviour
{
    [Header("Transition Settings")]
    public CanvasGroup blackScreen;
    public AudioSource transitionAudio;
    public float timeInDarkness = 3.0f; // Время до начала появления картинки
    public float fadeInDuration = 3.0f; // Как долго картинка проявляется

    [Header("Player Controller")]
    public MonoBehaviour playerScript; // Сюда закиньте скрипт ходьбы, чтобы отключить его на время заставки

    void Start()
    {
        // Блокируем игрока
        if (playerScript != null) playerScript.enabled = false;
        
        StartCoroutine(StartLevelSequence());
    }

    IEnumerator StartLevelSequence()
    {
        // 1. Запускаем звук в полной темноте
        if (transitionAudio != null) transitionAudio.Play();

        // 2. Ждем в темноте (герой "слушает" дом)
        yield return new WaitForSeconds(timeInDarkness);

        // 3. Плавно проявляем сцену дома (как на вашем скриншоте)
        float elapsed = 0;
        while (elapsed < fadeInDuration)
        {
            blackScreen.alpha = Mathf.Lerp(1, 0, elapsed / fadeInDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        blackScreen.alpha = 0;

        // 4. Отдаем управление игроку
        if (playerScript != null) playerScript.enabled = true;
        
        // Отключаем экран, чтобы не блокировал клики мыши
        blackScreen.gameObject.SetActive(false); 
    }
}