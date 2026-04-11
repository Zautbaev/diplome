using System;
using System.Collections;
using System.Collections.Generic;
using HorrorGame.Interaction;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace HorrorGame.WorldObjects
{
    public class DigipickService : MonoBehaviour
    {
        [Serializable]
        public struct SessionSettings
        {
            public bool AutoAssignDifficulty;
            public int DifficultyIndex;
            public int UndoCount;
            public bool DisableAuto;
        }

        [SerializeField] private string _digipickSceneName = "DigipickMainScene";
        [SerializeField] private bool _toggleCursor = true;

        public static DigipickService Instance { get; private set; }

        private Action<bool> _pendingCallback;
        private SessionSettings _pendingSettings;
        private bool _isRunning;
        private bool _isFinishing;
        private string _loadedSceneName;
        private readonly List<EventSystem> _disabledEventSystems = new List<EventSystem>();
        private readonly List<AudioListener> _disabledAudioListeners = new List<AudioListener>();
        private readonly List<Behaviour> _disabledPlayerBehaviours = new List<Behaviour>();

        public bool IsRunning => _isRunning;
        public bool IsConfigured => Application.CanStreamedLevelBeLoaded(_digipickSceneName);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public bool TryStart(SessionSettings settings, Action<bool> onFinished)
        {
            if (_isRunning)
            {
                return false;
            }

            if (!IsConfigured)
            {
                Debug.LogWarning($"Digipick scene '{_digipickSceneName}' is not loadable. Add it to Build Settings or fix the scene name.", this);
                return false;
            }

            _pendingSettings = settings;
            _pendingCallback = onFinished;
            _isFinishing = false;
            _loadedSceneName = _digipickSceneName;
            StartCoroutine(StartRoutine());
            return true;
        }

        private void OnEnable()
        {
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            if (_isRunning)
            {
                AbortAndRecover();
            }
        }

        private void OnDestroy()
        {
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            if (_isRunning)
            {
                AbortAndRecover();
            }
        }

        private void Update()
        {
            if (!_isRunning || _isFinishing)
            {
                return;
            }

            if (IsCancelPressed())
            {
                StartCoroutine(FinishAndUnloadRoutine(false));
            }
        }

        private bool IsCancelPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Escape);
#endif
        }

        private IEnumerator StartRoutine()
        {
            _isRunning = true;
            GameManager.PuzzleSolved += HandlePuzzleSolved;

            DisableGameplaySystemsForMinigame();
            DisablePlayerControlsForMinigame();

            if (_toggleCursor)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }

            var loadOp = SceneManager.LoadSceneAsync(_digipickSceneName, LoadSceneMode.Additive);
            if (loadOp == null)
            {
                Debug.LogError($"Digipick scene '{_digipickSceneName}' failed to load.", this);
                Finish(false);
                yield break;
            }

            while (!loadOp.isDone)
            {
                yield return null;
            }

            var loadedScene = SceneManager.GetSceneByName(_digipickSceneName);
            if (loadedScene.IsValid())
            {
                SceneManager.SetActiveScene(loadedScene);
            }

            yield return ApplySessionSettingsWhenReady();
            EnsureSingleActiveEventSystem();
            EnsureSingleActiveAudioListener();
        }

        private void HandlePuzzleSolved()
        {
            if (_isFinishing)
            {
                return;
            }

            StartCoroutine(FinishAndUnloadRoutine(true));
        }

        private IEnumerator FinishAndUnloadRoutine(bool success)
        {
            if (_isFinishing)
            {
                yield break;
            }

            _isFinishing = true;

            var scene = SceneManager.GetSceneByName(_loadedSceneName);
            if (scene.IsValid() && scene.isLoaded)
            {
                var unloadOp = SceneManager.UnloadSceneAsync(scene);
                while (unloadOp != null && !unloadOp.isDone)
                {
                    yield return null;
                }
            }

            Finish(success);
        }

        private void Finish(bool success)
        {
            GameManager.PuzzleSolved -= HandlePuzzleSolved;
            _isRunning = false;
            _isFinishing = false;
            RestoreGameplaySystemsAfterMinigame();
            RestorePlayerControlsAfterMinigame();

            if (_toggleCursor)
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }

            var callback = _pendingCallback;
            _pendingCallback = null;
            callback?.Invoke(success);
        }

        private void AbortAndRecover()
        {
            if (_isFinishing)
            {
                return;
            }

            _isFinishing = true;
            Finish(false);
        }

        private void OnSceneUnloaded(Scene scene)
        {
            if (!_isRunning)
            {
                return;
            }

            if (scene.name == _loadedSceneName)
            {
                AbortAndRecover();
            }
        }

        private void DisableGameplaySystemsForMinigame()
        {
            _disabledEventSystems.Clear();
            _disabledAudioListeners.Clear();

            var eventSystems = FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
            for (var i = 0; i < eventSystems.Length; i++)
            {
                var es = eventSystems[i];
                if (es == null || !es.enabled || !es.gameObject.activeInHierarchy)
                {
                    continue;
                }

                es.enabled = false;
                _disabledEventSystems.Add(es);
            }

            var listeners = FindObjectsByType<AudioListener>(FindObjectsSortMode.None);
            for (var i = 0; i < listeners.Length; i++)
            {
                var listener = listeners[i];
                if (listener == null || !listener.enabled || !listener.gameObject.activeInHierarchy)
                {
                    continue;
                }

                listener.enabled = false;
                _disabledAudioListeners.Add(listener);
            }
        }

        private void RestoreGameplaySystemsAfterMinigame()
        {
            for (var i = 0; i < _disabledEventSystems.Count; i++)
            {
                if (_disabledEventSystems[i] != null)
                {
                    _disabledEventSystems[i].enabled = true;
                }
            }

            for (var i = 0; i < _disabledAudioListeners.Count; i++)
            {
                if (_disabledAudioListeners[i] != null)
                {
                    _disabledAudioListeners[i].enabled = true;
                }
            }

            _disabledEventSystems.Clear();
            _disabledAudioListeners.Clear();
        }

        private void EnsureSingleActiveEventSystem()
        {
            var eventSystems = FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
            EventSystem active = null;

            for (var i = 0; i < eventSystems.Length; i++)
            {
                var es = eventSystems[i];
                if (es == null || !es.gameObject.activeInHierarchy || !es.enabled)
                {
                    continue;
                }

                if (active == null)
                {
                    active = es;
                    continue;
                }

                es.enabled = false;
            }

            if (active != null)
            {
                return;
            }

            for (var i = 0; i < eventSystems.Length; i++)
            {
                var es = eventSystems[i];
                if (es == null || !es.gameObject.activeInHierarchy)
                {
                    continue;
                }

                es.enabled = true;
                return;
            }
        }

        private void EnsureSingleActiveAudioListener()
        {
            var listeners = FindObjectsByType<AudioListener>(FindObjectsSortMode.None);
            AudioListener active = null;

            for (var i = 0; i < listeners.Length; i++)
            {
                var listener = listeners[i];
                if (listener == null || !listener.gameObject.activeInHierarchy || !listener.enabled)
                {
                    continue;
                }

                if (active == null)
                {
                    active = listener;
                    continue;
                }

                listener.enabled = false;
            }

            if (active != null)
            {
                return;
            }

            for (var i = 0; i < listeners.Length; i++)
            {
                var listener = listeners[i];
                if (listener == null || !listener.gameObject.activeInHierarchy)
                {
                    continue;
                }

                listener.enabled = true;
                return;
            }
        }

        private void DisablePlayerControlsForMinigame()
        {
            _disabledPlayerBehaviours.Clear();

            DisableBehavioursOfType<PlayerMovementController>();
            DisableBehavioursOfType<PlayerCameraController>();
            DisableBehavioursOfType<InteractionController>();
        }

        private void DisableBehavioursOfType<T>() where T : Behaviour
        {
            var behaviours = FindObjectsByType<T>(FindObjectsSortMode.None);
            for (var i = 0; i < behaviours.Length; i++)
            {
                var behaviour = behaviours[i];
                if (behaviour == null || !behaviour.enabled || !behaviour.gameObject.activeInHierarchy)
                {
                    continue;
                }

                behaviour.enabled = false;
                _disabledPlayerBehaviours.Add(behaviour);
            }
        }

        private void RestorePlayerControlsAfterMinigame()
        {
            for (var i = 0; i < _disabledPlayerBehaviours.Count; i++)
            {
                var behaviour = _disabledPlayerBehaviours[i];
                if (behaviour != null)
                {
                    behaviour.enabled = true;
                }
            }

            _disabledPlayerBehaviours.Clear();
        }

        private IEnumerator ApplySessionSettingsWhenReady()
        {
            const float timeout = 4f;
            float elapsed = 0f;
            GameManager gameManager = null;

            while (elapsed < timeout)
            {
                gameManager = FindFirstObjectByType<GameManager>();
                if (gameManager != null && gameManager.IsBootstrapped && gameManager.InputManager != null && gameManager.InputManager.EnsureUndoAutoUiReady())
                {
                    break;
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            if (gameManager == null)
            {
                yield break;
            }

            if (_pendingSettings.AutoAssignDifficulty)
            {
                var difficulty = Mathf.Clamp(_pendingSettings.DifficultyIndex, 0, 3);
                gameManager.DifficultySelection(difficulty);
            }

            if (gameManager.allUndoAutoAmounts != null && gameManager.allUndoAutoAmounts.Count >= 2)
            {
                gameManager.allUndoAutoAmounts[0] = Mathf.Max(0, _pendingSettings.UndoCount);
                gameManager.allUndoAutoFillAmounts[0] = 0f;

                if (_pendingSettings.DisableAuto)
                {
                    gameManager.allUndoAutoAmounts[1] = 0;
                    gameManager.allUndoAutoFillAmounts[1] = 0f;
                }

                gameManager.SetUndoAuto();
            }
        }
    }
}
