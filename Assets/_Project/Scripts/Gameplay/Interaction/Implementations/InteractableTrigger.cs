using UnityEngine;
using UnityEngine.Events;

namespace HorrorGame.Interaction
{
    /// <summary>
    /// Универсальный интерактивный триггер для запуска UnityEvents.
    /// Идеально для сюжетных событий, рубильников или кнопок.
    /// </summary>
    public class InteractableTrigger : InteractableBase
    {
        [Header("Trigger Settings")]
        [Tooltip("Сработает только один раз, после чего отключится.")]
        [SerializeField] private bool _oneShot = true;

        [Header("Events")]
        public UnityEvent OnInteracted;
        public UnityEvent OnInteractStarted;
        public UnityEvent OnInteractCancellation;

        private bool _used;

        // Переопределяем параметры: если одноразовый и уже использован - скрываем подсказку и блокируем
        public override string HintText => (_oneShot && _used) ? string.Empty : _hintText;
        public override bool CanInteract => base.CanInteract && !(_oneShot && _used);

        public override void Interact()
        {
            if (_oneShot && _used) return;
            
            _used = true;
            OnInteracted?.Invoke();
        }

        public override void OnInteractStart() => OnInteractStarted?.Invoke();
        public override void OnInteractCancelled() => OnInteractCancellation?.Invoke();
    }
}