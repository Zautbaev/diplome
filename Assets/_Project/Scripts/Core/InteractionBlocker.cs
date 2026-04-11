using UnityEngine;
using UnityEngine.Events;

namespace HorrorGame.Core
{
    public class InteractionBlocker : MonoBehaviour
    {
        [SerializeField] private bool isBlocked = true;
        [SerializeField] private string blockedHint = "Нет питания";

        [Header("Optional Events")]
        [SerializeField] private UnityEvent onBlocked;
        [SerializeField] private UnityEvent onUnblocked;

        public bool IsBlocked => isBlocked;

        public string ResolveHint(string fallbackHint)
        {
            return isBlocked ? blockedHint : fallbackHint;
        }

        public void SetBlocked(bool blocked)
        {
            if (isBlocked == blocked)
            {
                return;
            }

            isBlocked = blocked;

            if (isBlocked)
            {
                onBlocked?.Invoke();
            }
            else
            {
                onUnblocked?.Invoke();
            }
        }

        public void Block()
        {
            SetBlocked(true);
        }

        public void Unblock()
        {
            SetBlocked(false);
        }
    }
}