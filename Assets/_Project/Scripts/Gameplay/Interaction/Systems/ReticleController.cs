using UnityEngine;

namespace HorrorGame.Interaction
{
    /// <summary>
    /// Управляет видимостью прицела.
    /// Показывает индикатор только тогда, когда в фокусе контроллера есть активная цель.
    /// </summary>
    public sealed class ReticleController : MonoBehaviour
    {
        [Header("Elements")]
        [SerializeField] private GameObject _interactIndicator;

        [Header("References")]
        [SerializeField] private InteractionController _interactionController;

        private void Awake()
        {
            if (_interactionController == null)
                _interactionController = GetComponentInParent<InteractionController>();
                
            SetIndicator(false);
        }

        private void Update()
        {
            if (_interactionController == null) return;
            
            // Используем новое чистое свойство HasTarget
            SetIndicator(_interactionController.HasTarget);
        }

        private void SetIndicator(bool visible)
        {
            if (_interactIndicator != null && _interactIndicator.activeSelf != visible)
            {
                _interactIndicator.SetActive(visible);
            }
        }
    }
}