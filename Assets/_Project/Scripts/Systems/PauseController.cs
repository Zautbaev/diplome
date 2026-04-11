using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Управляет состоянием паузы, заморозкой времени и меню.
/// </summary>
public class PauseController : MonoBehaviour
{
    [Header("Панели UI")]
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private GameObject settingsMenuUI;

    public static bool IsPaused { get; private set; }
    public static event Action<bool> OnPauseToggled;

    private void Start()
    {
        IsPaused = false;
        pauseMenuUI.SetActive(false);
        if (settingsMenuUI) settingsMenuUI.SetActive(false);

        Time.timeScale = 1f;
    }

    // Если объект будет уничтожен во время паузы (например, при загрузке сцены),
    // гарантируем размораживание времени — иначе следующая сцена зависнет
    private void OnDestroy()
    {
        if (IsPaused)
        {
            Time.timeScale = 1f;
            IsPaused = false;
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (settingsMenuUI != null && settingsMenuUI.activeSelf)
            {
                BackToPauseMenu();
                return;
            }

            if (IsPaused) Resume();
            else Pause();
        }
    }

    // ─── ЛОГИКА ПАУЗЫ ─────────────────────────────────────────────────────────

    public void Pause()
    {
        if (IsPaused) return;

        IsPaused = true;
        pauseMenuUI.SetActive(true);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        OnPauseToggled?.Invoke(true);
    }

    public void Resume()
    {
        if (!IsPaused) return;

        IsPaused = false;
        pauseMenuUI.SetActive(false);
        if (settingsMenuUI) settingsMenuUI.SetActive(false);

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        OnPauseToggled?.Invoke(false);
    }

    // ─── НАВИГАЦИЯ В ПАУЗЕ ────────────────────────────────────────────────────

    public void OpenSettings()
    {
        pauseMenuUI.SetActive(false);
        if (settingsMenuUI) settingsMenuUI.SetActive(true);
    }

    public void BackToPauseMenu()
    {
        if (settingsMenuUI) settingsMenuUI.SetActive(false);
        pauseMenuUI.SetActive(true);
    }

    public void LoadMainMenu()
    {
        // Размораживаем время перед выходом, иначе главное меню зависнет
        Time.timeScale = 1f;
        IsPaused = false;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}