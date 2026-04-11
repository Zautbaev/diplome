using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PrologueManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Image backgroundDisplay;
    public TextMeshProUGUI prologueText;
    public CanvasGroup fadeGroup;

    [System.Serializable]
    public struct Slide 
    {
        public Sprite image;
        [TextArea(2, 5)] public string text;
    }

    [Header("Slides")]
    public Slide[] slides;
    public float typeSpeed = 0.05f;
    
    private int currentIndex = 0;

    void Start()
    {
        StartCoroutine(PlaySlide());
    }

    IEnumerator PlaySlide()
    {
        // 1. Устанавливаем картинку и плавно убираем черноту
        backgroundDisplay.sprite = slides[currentIndex].image;
        yield return StartCoroutine(Fade(1, 0, 1.5f));

        // 2. Печатаем текст
        prologueText.text = "";
        foreach (char c in slides[currentIndex].text)
        {
            prologueText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }

        // 3. Ждем клика игрока
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0));

        // 4. Уходим в темноту
        yield return StartCoroutine(Fade(0, 1, 1.0f));
        prologueText.text = ""; // Очищаем текст в темноте
        
        // 5. Переход дальше или загрузка игры
        currentIndex++;
        if (currentIndex < slides.Length) 
        {
            StartCoroutine(PlaySlide());
        }
        else 
        {
            // ЗАМЕНИТЕ "Level_1" на точное название вашей игровой сцены из скриншота
            SceneManager.LoadScene("Level_1"); 
        }
    }

    IEnumerator Fade(float start, float end, float duration)
    {
        float elapsed = 0;
        while (elapsed < duration)
        {
            fadeGroup.alpha = Mathf.Lerp(start, end, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        fadeGroup.alpha = end;
    }
}