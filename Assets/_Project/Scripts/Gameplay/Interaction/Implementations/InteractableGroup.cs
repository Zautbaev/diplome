using UnityEngine;
using UnityEngine.Events;
using HorrorGame.WorldObjects;

namespace HorrorGame.Interaction
{
    public class InteractableGroup : AnimatedInteractable
    {
        [Header("Sub Objects (Doors, Drawers)")]
        [SerializeField] private SubInteractable[] _subParts;

        [Header("Optional Digipick Lock")]
        [SerializeField] private DigipickLock _digipickLock;

        [Header("Events")]
        public UnityEvent OnOpened;
        public UnityEvent OnClosed;

        public bool IsOpen => _isOpen;
        public override string HintText => _digipickLock != null ? _digipickLock.ResolveHint(base.HintText) : base.HintText;

        // Переопределяем CanInteract: группа недоступна, если хоть одна часть анимируется
        public override bool CanInteract 
        {
            get 
            {
                foreach (var part in _subParts)
                    if (part != null && part.IsAnimating) return false;
                
                return base.CanInteract;
            }
        }

        public override void Interact()
        {
            if (_digipickLock != null && _digipickLock.TryBeginUnlock(() => base.Interact()))
            {
                return;
            }

            base.Interact();
        }

        protected override void AnimateOpen()
        {
            _isOpen = true;

            foreach (var part in _subParts)
                if (part != null) part.AnimateOpen(null);
            
            OnOpened?.Invoke();
        }

        protected override void AnimateClose()
        {
            _isOpen = false;

            foreach (var part in _subParts)
                if (part != null) part.AnimateClose(null);
            
            OnClosed?.Invoke();
        }
    }
}