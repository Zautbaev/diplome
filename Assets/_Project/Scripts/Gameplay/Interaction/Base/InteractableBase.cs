using UnityEngine;

namespace HorrorGame.Interaction
{
    /// <summary>
    /// Базовый класс для всех интерактивных объектов.
    /// Обрабатывает стандартные параметры взаимодействия.
    /// </summary>
    public abstract class InteractableBase : MonoBehaviour, IInteractable
    {
        [Header("Base Settings")]
        [SerializeField] protected string _hintText = "Взаимодействовать";
        [SerializeField] protected bool _isHeavyInteraction = false;
        [SerializeField] protected float _customInteractDistance = -1f;
        [SerializeField] protected bool _canInteract = true;

        public virtual string HintText => _hintText;
        public virtual bool IsHeavyInteraction => _isHeavyInteraction;
        public virtual float CustomInteractDistance => _customInteractDistance;
        public virtual bool CanInteract => _canInteract;

        // Этот метод обязателен для реализации в наследниках
        public abstract void Interact();

        // Пустые виртуальные методы: наследник переопределит их только если нужно
        public virtual void OnHoverEnter() { }
        public virtual void OnHoverExit() { }
        public virtual void OnInteractStart() { }
        public virtual void OnInteractCancelled() { }
    }
}