using System;
using System.Collections;
using HorrorGame.Inventory; // Подключаем инвентарь
using UnityEngine;

namespace HorrorGame.Interaction
{
    /// <summary>
    /// Базовый класс для объектов с состояниями "Открыто/Закрыто" и поддержкой замка.
    /// </summary>
    public abstract class AnimatedInteractable : InteractableBase
    {
        [Header("State")]
        [SerializeField] protected bool _isOpen;

        [Header("Lock Settings")]
        [SerializeField] protected bool _requiresKey;
        [SerializeField] protected ItemAsset _requiredKey; // Обрати внимание: используем новое имя ItemAsset
        [SerializeField] protected bool _consumeKey = true;

        [Header("Hints")]
        [SerializeField] protected string _hintOpen = "Закрыть";
        [SerializeField] protected string _hintClose = "Открыть";
        [SerializeField] protected string _hintLocked = "Заперто";

        [Header("Audio")]
        [SerializeField] protected AudioSource _audioSource;
        [SerializeField] protected AudioClip _openSound;
        [SerializeField] protected AudioClip _closeSound;
        [SerializeField] protected AudioClip _lockedSound;

        protected bool _wasUnlocked;
        protected Coroutine _animationCoroutine;

        public bool IsAnimating => _animationCoroutine != null;

        // Переопределяем подсказку в зависимости от состояния
        public override string HintText
        {
            get
            {
                if (IsAnimating) return string.Empty;
                if (_isOpen) return _hintOpen;
                if (IsLocked) return _hintLocked;
                return _hintClose;
            }
        }

        // Блокируем взаимодействие, пока идёт анимация
        public override bool CanInteract => base.CanInteract && !IsAnimating;

        protected bool IsLocked => _requiresKey && !_wasUnlocked && !InventoryManager.Instance.HasItem(_requiredKey);

        public override void Interact()
        {
            if (_isOpen)
            {
                Close();
                return;
            }

            if (IsLocked)
            {
                PlaySound(_lockedSound);
                return;
            }

            TryConsumeKey();
            Open();
        }

        protected void TryConsumeKey()
        {
            if (!_requiresKey || _wasUnlocked) return;
            if (_consumeKey) InventoryManager.Instance.RemoveItem(_requiredKey);
            _wasUnlocked = true;
        }

        public virtual void Open()
        {
            PlaySound(_openSound);
            AnimateOpen();
        }

        public virtual void Close()
        {
            PlaySound(_closeSound);
            AnimateClose();
        }

        // Абстрактные методы анимации — наследники решают, вращаться им или скользить
        protected abstract void AnimateOpen();
        protected abstract void AnimateClose();

        protected void PlaySound(AudioClip clip)
        {
            if (_audioSource != null && clip != null)
                _audioSource.PlayOneShot(clip);
        }

        // Удобный метод для запуска корутин анимации в наследниках
        protected void StartAnimationRoutine(IEnumerator routine)
        {
            if (_animationCoroutine != null) StopCoroutine(_animationCoroutine);
            _animationCoroutine = StartCoroutine(routine);
        }
    }
}