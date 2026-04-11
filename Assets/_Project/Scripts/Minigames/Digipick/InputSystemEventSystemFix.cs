using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public static class InputSystemEventSystemFix
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneHooks()
    {
#if ENABLE_INPUT_SYSTEM
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        EnsureEventSystemsUseInputSystemModule();
#endif
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
#if ENABLE_INPUT_SYSTEM
        EnsureEventSystemsUseInputSystemModule();
#endif
    }

    private static void EnsureEventSystemsUseInputSystemModule()
    {
#if ENABLE_INPUT_SYSTEM
        var allEventSystems = Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
        for (var i = 0; i < allEventSystems.Length; i++)
        {
            var eventSystem = allEventSystems[i];
            if (eventSystem == null)
            {
                continue;
            }

            var modules = eventSystem.GetComponents<BaseInputModule>();
            for (var j = 0; j < modules.Length; j++)
            {
                var module = modules[j];
                if (module == null)
                {
                    continue;
                }

                if (module is InputSystemUIInputModule)
                {
                    module.enabled = true;
                    continue;
                }

                module.enabled = false;
            }

            if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
            {
                eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
            }
        }

        if (EventSystem.current == null)
        {
            var fallback = Object.FindFirstObjectByType<EventSystem>();
            if (fallback != null)
            {
                fallback.enabled = true;
            }
        }
#endif
    }
}
