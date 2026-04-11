using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Управляет переходами между уровнями и сохраняет текущий прогресс при старте.
/// </summary>
public class LevelManager : MonoBehaviour
{
    [Header("Настройки уровня")]
    [Tooltip("Точное имя сцены, которая должна загрузиться после завершения текущей.")]
    [SerializeField] private string nextSceneName;

    private void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        // Сохраняем прогресс только если сцена изменилась.
        // Без этой проверки ReloadCurrentLevel() перезапишет сохранение той же сценой,
        // что не является ошибкой, но лишняя запись на диск не нужна.
        // Важно: если ты добавишь чекпоинты внутри уровня — пересмотри эту логику.
        if (GameProgressManager.Data.savedSceneName != currentScene)
        {
            GameProgressManager.Data.savedSceneName = currentScene;
            GameProgressManager.Save();
            Debug.Log($"[LevelManager] Прогресс сохранен. Текущая сцена: {currentScene}");
        }
    }

    /// <summary>Загружает сцену, указанную в nextSceneName.</summary>
    public void LoadNextLevel()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            LoadLevel(nextSceneName);
        }
        else
        {
            Debug.LogError("[LevelManager] Имя следующей сцены не задано в инспекторе!");
        }
    }

    /// <summary>Позволяет загрузить любую конкретную сцену (например, хаб или секретный уровень).</summary>
    public void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>Перезагружает текущую сцену (например, при смерти игрока).</summary>
    public void ReloadCurrentLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>Возвращает игрока в главное меню.</summary>
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}