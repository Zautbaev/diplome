using HorrorGame.Interaction;
using UnityEngine;

namespace HorrorGame.WorldObjects
{
    public class SlidingDoor : InteractableSlide
    {
        [Header("Optional Digipick Lock")]
        [SerializeField] private DigipickLock _digipickLock;

        public override string HintText => _digipickLock != null ? _digipickLock.ResolveHint(base.HintText) : base.HintText;

        public override void Interact()
        {
            if (_digipickLock != null && _digipickLock.TryBeginUnlock(() => base.Interact()))
            {
                return;
            }

            base.Interact();
        }

        public bool IsOpen => _isOpen;

        public void OpenDoor()
        {
            Open();
        }

        public void CloseDoor()
        {
            Close();
        }
    }
}
