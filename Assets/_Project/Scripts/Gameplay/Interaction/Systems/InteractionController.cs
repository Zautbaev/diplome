using System.Collections;
using HorrorGame.Core;
using HorrorGame.Systems.Events;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HorrorGame.Interaction
{
    /// <summary>
    /// Главный контроллер взаимодействия. Испускает луч, определяет цель, 
    /// управляет UI и обрабатывает ввод игрока.
    /// </summary>
    [RequireComponent(typeof(PlayerInput))]
    public class InteractionController : MonoBehaviour
    {
        [Header("Raycast")]
        [SerializeField] private Camera _camera;
        [Range(0.5f, 6f)] [SerializeField] private float _defaultInteractDistance = 2.5f;
        [SerializeField] private LayerMask _interactableLayer;

        [Header("UI & Feedback")]
        [SerializeField] private InteractionUI _interactionUI;

        [Header("Focus System")]
        [Range(0f, 2f)] [SerializeField] private float _focusTimeRequired = 0.35f;
        [Range(0f, 0.5f)] [SerializeField] private float _lostTargetDelay = 0.1f;

        [Header("Interaction Delays")]
        [Range(0f, 1f)] [SerializeField] private float _normalInteractDelay = 0.12f;
        [Range(0f, 3f)] [SerializeField] private float _heavyInteractDelay = 0.65f;

        public bool HasTarget => _currentTarget != null && _currentTarget.CanInteract;

        private IInteractable _currentTarget;
        private IInteractable _previousTarget;
        private InteractionBlocker _currentBlocker;
        private Collider _lastHitCollider; // Кэш коллайдера для оптимизации

        private InputAction _interactAction;
        private RaycastHit _hit;

        private float _focusTimer;
        private float _lostTargetTimer;
        private bool _pendingTargetLoss;
        private bool _hintShown;
        private bool _isInteracting;
        private Coroutine _interactCoroutine;

        private static readonly Vector3 ScreenCenter = new(0.5f, 0.5f, 0f);

        private void Awake()
        {
            _interactAction = GetComponent<PlayerInput>().actions["Interact"];
            if (_camera == null) _camera = Camera.main;
        }

        private void OnEnable()
        {
            _interactAction.performed += OnInteractPerformed;
            _interactAction.canceled += OnInteractCancelled;
        }

        private void OnDisable()
        {
            _interactAction.performed -= OnInteractPerformed;
            _interactAction.canceled -= OnInteractCancelled;
            CancelInteraction();
            _previousTarget?.OnHoverExit();
            if (_interactionUI != null)
            {
                _interactionUI.HideHint();
            }
        }

        private void Update()
        {
            CastInteractionRay();
            ProcessTargetLossDelay();
            TickFocusTimer();
            SyncHoverState();
        }

        private void CastInteractionRay()
        {
            float distance = _currentTarget?.CustomInteractDistance > 0f 
                ? _currentTarget.CustomInteractDistance 
                : _defaultInteractDistance;

            if (Physics.Raycast(_camera.ViewportPointToRay(ScreenCenter), out _hit, distance, _interactableLayer))
            {
                // ОПТИМИЗАЦИЯ: запрашиваем компонент только если сменился коллайдер
                if (_lastHitCollider != _hit.collider || _currentTarget == null)
                {
                    _lastHitCollider = _hit.collider;

                    _currentTarget = _hit.collider.GetComponentInParent<IInteractable>();

                    if (_currentTarget is Component targetComponent)
                    {
                        _currentBlocker = targetComponent.GetComponentInParent<InteractionBlocker>();
                    }
                    else
                    {
                        _currentBlocker = _hit.collider.GetComponentInParent<InteractionBlocker>();
                    }
                }

                if (_currentTarget != null && (_currentTarget.CanInteract || IsTargetBlocked()))
                {
                    _pendingTargetLoss = false;
                    _lostTargetTimer = 0f;
                    return;
                }
            }

            // Если ничего не нашли или объект недоступен
            if (_currentTarget != null && !_pendingTargetLoss)
            {
                _pendingTargetLoss = true;
                _lostTargetTimer = 0f;
            }
        }

        private void ProcessTargetLossDelay()
        {
            if (!_pendingTargetLoss) return;

            _lostTargetTimer += Time.deltaTime;
            if (_lostTargetTimer >= _lostTargetDelay)
            {
                _currentTarget = null;
                _currentBlocker = null;
                _lastHitCollider = null; // Сбрасываем кэш
                _pendingTargetLoss = false;
                _lostTargetTimer = 0f;
            }
        }

        private void TickFocusTimer()
        {
            if (_currentTarget != null && (_currentTarget.CanInteract || IsTargetBlocked()))
            {
                _focusTimer += Time.deltaTime;
            }
            else
            {
                _focusTimer = 0f;
                _hintShown = false;
            }
        }

        private void SyncHoverState()
        {
            if (_currentTarget != _previousTarget)
            {
                if (_isInteracting) CancelInteraction();
                _previousTarget?.OnHoverExit();
                
                _hintShown = false;
                _focusTimer = 0f;

                if (_currentTarget != null)
                {
                    _currentTarget.OnHoverEnter();
                }
                else if (_interactionUI != null)
                {
                    _interactionUI.HideHint();
                }

                _previousTarget = _currentTarget;
            }

            if (_currentTarget != null && !_hintShown && _focusTimer >= _focusTimeRequired)
            {
                _hintShown = true;
                if (_interactionUI != null)
                {
                    _interactionUI.ShowHint(ResolveTargetHint(), ResolveHintStyle());
                }
            }
        }

        private string ResolveTargetHint()
        {
            if (_currentTarget == null)
            {
                return string.Empty;
            }

            var fallbackHint = _currentTarget.HintText;
            if (!IsTargetBlocked())
            {
                return fallbackHint;
            }

            return _currentBlocker.ResolveHint(fallbackHint);
        }

        private bool IsTargetBlocked()
        {
            return _currentBlocker != null && _currentBlocker.IsBlocked;
        }

        private InteractionUI.HintStyle ResolveHintStyle()
        {
            if (_currentTarget == null) return InteractionUI.HintStyle.Normal;
            if (_currentTarget.IsHeavyInteraction) return InteractionUI.HintStyle.Heavy;
            if (_hit.distance <= 0.9f) return InteractionUI.HintStyle.Close; // Можно вынести константы в настройки
            if (_hit.distance >= 2.0f) return InteractionUI.HintStyle.Distant;
            return InteractionUI.HintStyle.Normal;
        }

        private void OnInteractPerformed(InputAction.CallbackContext ctx)
        {
            if (_currentTarget == null || !_hintShown || _isInteracting || !_currentTarget.CanInteract || IsTargetBlocked()) return;
            _interactCoroutine = StartCoroutine(ExecuteInteraction(_currentTarget));
        }

        private void OnInteractCancelled(InputAction.CallbackContext ctx)
        {
            if (_isInteracting) CancelInteraction();
        }

        private IEnumerator ExecuteInteraction(IInteractable target)
        {
            _isInteracting = true;
            target.OnInteractStart();

            float delay = target.IsHeavyInteraction ? _heavyInteractDelay : _normalInteractDelay;
            float elapsed = 0f;

            while (elapsed < delay)
            {
                if (_currentTarget != target || !target.CanInteract || IsTargetBlocked())
                {
                    CancelInteraction(target);
                    yield break;
                }
                elapsed += Time.deltaTime;
                yield return null;
            }

            _isInteracting = false;
            target.Interact();
            TryPlayInteractionSound(target);

            var sender = target as Object;
            GlobalEventBus.Raise(GlobalEventBus.InteractionPerformed, sender);
        }

        private static void TryPlayInteractionSound(IInteractable target)
        {
            if (target is not Component component)
            {
                return;
            }

            var emitter = component.GetComponentInParent<InteractionSoundEmitter>();
            if (emitter != null)
            {
                emitter.Play();
            }
        }

        private void CancelInteraction(IInteractable target = null)
        {
            if (_interactCoroutine != null)
            {
                StopCoroutine(_interactCoroutine);
                _interactCoroutine = null;
            }
            (target ?? _currentTarget)?.OnInteractCancelled();
            _isInteracting = false;
        }
    }
}