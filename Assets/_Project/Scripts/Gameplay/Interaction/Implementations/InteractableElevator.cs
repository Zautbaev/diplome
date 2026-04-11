using UnityEngine;
using UnityEngine.Events;

namespace HorrorGame.Interaction
{
    /// <summary>
    /// Контроллер лифта. Управляет группой раздвижных дверей и обрабатывает замки.
    /// </summary>
    public class InteractableElevator : AnimatedInteractable
    {
        [Header("Elevator Doors")]
        [Tooltip("Подчиненные секции лифта.")]
        [SerializeField] private InteractableSlide[] _doors;

        [Header("Elevator Specific Audio")]
        [Tooltip("Звук нажатия кнопки вызова.")]
        [SerializeField] private AudioClip _buttonSound;

        [Header("Events")]
        public UnityEvent OnOpened;
        public UnityEvent OnClosed;

        // Блокируем взаимодействие, пока двери едут
        public override bool CanInteract
        {
            get
            {
                foreach (var door in _doors)
                    if (door != null && door.IsAnimating) return false;
                
                return base.CanInteract;
            }
        }

        // Немедленный отклик: звук нажатия кнопки при клике
        public override void OnInteractStart()
        {
            if (_buttonSound != null && _audioSource != null && CanInteract && !IsLocked)
                _audioSource.PlayOneShot(_buttonSound);
        }

        protected override void AnimateOpen()
        {
            foreach (var door in _doors)
            {
                if (door != null) door.Open();
            }
            
            _isOpen = true;
            OnOpened?.Invoke();
        }

        protected override void AnimateClose()
        {
            foreach (var door in _doors)
            {
                if (door != null) door.Close();
            }
            
            _isOpen = false;
            OnClosed?.Invoke();
        }
    }
}