using System;
using UnityEngine;

namespace HorrorGame.WorldObjects
{
    public class DigipickLock : MonoBehaviour
    {
        [SerializeField] private bool _startsLocked = true;
        [SerializeField] private string _lockedHint = "Взломать замок";
        [SerializeField] private string _busyHint = "Взлом в процессе...";
        [SerializeField] private DigipickService _digipickService;
        [SerializeField] private bool _autoUnlockIfMinigameUnavailable = true;

        [Header("Digipick Session")]
        [SerializeField] private bool _autoAssignDifficulty = true;
        [SerializeField] [Range(0, 3)] private int _difficultyIndex = 1;
        [SerializeField] [Min(0)] private int _undoCount = 3;
        [SerializeField] private bool _disableAuto = true;

        private bool _isUnlocked;
        private bool _isUnlockInProgress;

        public bool IsLocked => _startsLocked && !_isUnlocked;

        public string ResolveHint(string fallbackHint)
        {
            if (!IsLocked)
            {
                return fallbackHint;
            }

            return _isUnlockInProgress ? _busyHint : _lockedHint;
        }

        public bool TryBeginUnlock(Action onUnlocked)
        {
            if (!IsLocked)
            {
                return false;
            }

            if (_isUnlockInProgress)
            {
                return true;
            }

            _digipickService = ResolveDigipickService();

            if (_digipickService == null || !_digipickService.IsConfigured)
            {
                if (_autoUnlockIfMinigameUnavailable)
                {
                    Debug.LogWarning("Digipick minigame is unavailable, lock was auto-unlocked.", this);
                    _isUnlocked = true;
                    onUnlocked?.Invoke();
                }
                else
                {
                    Debug.LogWarning("DigipickService is missing or misconfigured, and auto-unlock is disabled.", this);
                }

                return true;
            }

            var settings = new DigipickService.SessionSettings
            {
                AutoAssignDifficulty = _autoAssignDifficulty,
                DifficultyIndex = _difficultyIndex,
                UndoCount = _undoCount,
                DisableAuto = _disableAuto
            };

            if (!_digipickService.TryStart(settings, success =>
                {
                    _isUnlockInProgress = false;
                    if (!success)
                    {
                        return;
                    }

                    _isUnlocked = true;
                    onUnlocked?.Invoke();
                }))
            {
                return true;
            }

            _isUnlockInProgress = true;
            return true;
        }

        private DigipickService ResolveDigipickService()
        {
            if (_digipickService != null)
            {
                return _digipickService;
            }

            _digipickService = DigipickService.Instance;
            if (_digipickService != null)
            {
                return _digipickService;
            }

            _digipickService = FindFirstObjectByType<DigipickService>();
            return _digipickService;
        }

        public void ForceUnlock()
        {
            _isUnlocked = true;
            _isUnlockInProgress = false;
        }
    }
}
