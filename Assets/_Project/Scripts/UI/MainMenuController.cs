using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Сцены")]
    [SerializeField] private string newGameSceneName = "Prologue_VN";

    [Header("Панели UI")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Кнопки")]
    [SerializeField] private Button continueButton;

    [Header("Контроллер настроек")]
    [SerializeField] private SettingsUIController settingsUIController;

    private void Start()
    {
        GameProgressManager.Load();
        RefreshContinueButton();

        // Инициализируем настройки сразу — до открытия панели
        settingsUIController.Init();

        BackToMainMenu();
    }

    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        creditsPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void OpenCredits()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        settingsPanel.SetActive(false);
        creditsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void OnClickNewGame()
    {
        GameProgressManager.Reset();
        SceneManager.LoadScene(newGameSceneName);
    }

    public void OnClickContinue()
    {
        string sceneToLoad = GameProgressManager.Data.savedSceneName;
        if (!string.IsNullOrEmpty(sceneToLoad))
            SceneManager.LoadScene(sceneToLoad);
    }

    public void OnClickExit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void RefreshContinueButton()
    {
        if (continueButton != null)
            continueButton.interactable = !string.IsNullOrEmpty(GameProgressManager.Data.savedSceneName);
    }
}