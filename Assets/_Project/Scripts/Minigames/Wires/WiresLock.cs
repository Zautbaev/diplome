using System;
using HorrorGame.Core;
using HorrorGame.Minigames.Wires;
using UnityEngine;

namespace HorrorGame.WorldObjects
{
    public class WiresLock : MonoBehaviour
    {
        [SerializeField] private string lockedHint = "Починить проводку";
        [SerializeField] private bool startUnlocked;
        [SerializeField] private WiresService wiresService;
        [SerializeField] private GameObject wiresTaskRoot;
        [SerializeField] private WiresTaskController wiresTaskController;
        [SerializeField] private InteractionBlocker linkedBlocker;

        private bool _isUnlocked;
        private bool _awaitingTask;
        private Action _pendingUnlockCallback;

        public bool IsUnlocked => _isUnlocked;

        private void Awake()
        {
            _isUnlocked = startUnlocked;
            if (_isUnlocked)
            {
                linkedBlocker?.Unblock();
            }
        }

        private void OnDisable()
        {
            if (_awaitingTask)
            {
                WiresTaskController.TaskCompleted -= HandleTaskCompleted;
                _awaitingTask = false;
            }
        }

        public string ResolveHint(string fallbackHint)
        {
            if (!_isUnlocked)
            {
                return lockedHint;
            }

            if (linkedBlocker != null && linkedBlocker.IsBlocked)
            {
                return linkedBlocker.ResolveHint(lockedHint);
            }

            return fallbackHint;
        }

        public bool TryBeginUnlock(Action onUnlocked)
        {
            if (_isUnlocked)
            {
                return false;
            }

            if (_awaitingTask)
            {
                return true;
            }

            wiresService = ResolveWiresService();
            if (wiresService != null && wiresService.IsConfigured)
            {
                _pendingUnlockCallback = onUnlocked;
                _awaitingTask = true;

                if (!wiresService.TryStart(success =>
                    {
                        _awaitingTask = false;
                        if (!success)
                        {
                            _pendingUnlockCallback = null;
                            return;
                        }

                        CompleteUnlock(_pendingUnlockCallback);
                    }))
                {
                    return true;
                }

                return true;
            }

            if (wiresService != null && !wiresService.IsConfigured)
            {
                Debug.LogWarning("WiresService scene is not loadable, falling back to local wires task controller.", this);
            }

            if (wiresTaskController == null)
            {
                Debug.LogWarning("WiresService/WiresTaskController is missing. Unable to start wires minigame.", this);
                return true;
            }

            _pendingUnlockCallback = onUnlocked;
            _awaitingTask = true;
            WiresTaskController.TaskCompleted += HandleTaskCompleted;

            if (wiresTaskRoot != null)
            {
                wiresTaskRoot.SetActive(true);
            }

            return true;
        }

        private WiresService ResolveWiresService()
        {
            if (wiresService != null)
            {
                return wiresService;
            }

            wiresService = WiresService.Instance;
            if (wiresService != null)
            {
                return wiresService;
            }

            wiresService = FindFirstObjectByType<WiresService>();
            return wiresService;
        }

        public void ForceUnlock()
        {
            if (_isUnlocked)
            {
                return;
            }

            CompleteUnlock(null);
        }

        private void HandleTaskCompleted()
        {
            if (!_awaitingTask)
            {
                return;
            }

            CompleteUnlock(_pendingUnlockCallback);
        }

        private void CompleteUnlock(Action callback)
        {
            _isUnlocked = true;

            if (_awaitingTask)
            {
                WiresTaskController.TaskCompleted -= HandleTaskCompleted;
                _awaitingTask = false;
            }

            if (wiresTaskRoot != null)
            {
                wiresTaskRoot.SetActive(false);
            }

            linkedBlocker?.Unblock();

            _pendingUnlockCallback = null;
            callback?.Invoke();
        }
    }
}
