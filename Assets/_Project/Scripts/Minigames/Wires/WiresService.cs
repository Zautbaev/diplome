using System;
using System.Collections;
using System.Collections.Generic;
using HorrorGame.Interaction;
using HorrorGame.Minigames.Wires;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace HorrorGame.WorldObjects
{
    public class WiresService : MonoBehaviour
    {
        [SerializeField] private string _wiresSceneName = "WiresMinigameScene";
        [SerializeField] private bool _toggleCursor = true;

        public static WiresService Instance { get; private set; }

        private Action<bool> _pendingCallback;
        private bool _isRunning;
        private bool _isFinishing;
        private readonly List<EventSystem> _disabledEventSystems = new List<EventSystem>();
        private readonly List<AudioListener> _disabledAudioListeners = new List<AudioListener>();
        private readonly List<Behaviour> _disabledPlayerBehaviours = new List<Behaviour>();

        public bool IsRunning => _isRunning;
        public bool IsConfigured => Application.CanStreamedLevelBeLoaded(_wiresSceneName);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnEnable()
        {
            SceneManager.sceneUnloaded += OnSceneUnloaded;
            WiresTaskController.TaskCompleted += HandleTaskCompleted;
        }

        private void OnDisable()
        {
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            WiresTaskController.TaskCompleted -= HandleTaskCompleted;

            if (_isRunning)
            {
                AbortAndRecover();
            }
        }

        private void OnDestroy()
        {
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            WiresTaskController.TaskCompleted -= HandleTaskCompleted;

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

        public bool TryStart(Action<bool> onFinished)
        {
            if (_isRunning)
            {
                return false;
            }

            if (!IsConfigured)
            {
                Debug.LogWarning($"Wires scene '{_wiresSceneName}' is not loadable. Add it to Build Settings or fix the scene name.", this);
                return false;
            }

            _pendingCallback = onFinished;
            _isFinishing = false;
            StartCoroutine(StartRoutine());
            return true;
        }

        private IEnumerator StartRoutine()
        {
            _isRunning = true;

            DisableGameplaySystemsForMinigame();
            DisablePlayerControlsForMinigame();

            if (_toggleCursor)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }

            var loadOp = SceneManager.LoadSceneAsync(_wiresSceneName, LoadSceneMode.Additive);
            if (loadOp == null)
            {
                Debug.LogError($"Wires scene '{_wiresSceneName}' failed to load.", this);
                Finish(false);
                yield break;
            }

            while (!loadOp.isDone)
            {
                yield return null;
            }

            var loadedScene = SceneManager.GetSceneByName(_wiresSceneName);
            if (loadedScene.IsValid())
            {
                SceneManager.SetActiveScene(loadedScene);
            }

            EnsureSingleActiveEventSystem();
            EnsureSingleActiveAudioListener();
        }

        private bool IsCancelPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Escape);
#endif
        }

        private void HandleTaskCompleted()
        {
            if (_isFinishing || !_isRunning)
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

            var scene = SceneManager.GetSceneByName(_wiresSceneName);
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

            if (scene.name == _wiresSceneName)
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
    }
}