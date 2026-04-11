using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovementController : MonoBehaviour
{
    [SerializeField] private MovementSettings settings;
    [SerializeField] private PlayerInputHandler inputHandler;

    public event Action OnStepTaken;

    public bool CanMove { get; set; } = true;
    public float CurrentNormalizedSpeed { get; private set; }

    // Проверяем скорость напрямую — velocity обнуляется через Lerp с задержкой,
    // поэтому _horizontalVelocity.sqrMagnitude дольше остаётся > 0 после остановки
    public bool IsMoving => _currentSpeed > 0.05f;

    private CharacterController _characterController;
    private Transform _transform;

    private Vector2 _smoothedInput;
    private Vector3 _horizontalVelocity;
    private float _verticalVelocityY;
    private float _currentSpeed;
    private bool _wasGrounded;
    private float _stepDistanceCounter;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _transform = transform;
    }

    private void Update()
    {
        UpdateHorizontalMovement();
        UpdateVerticalMovement();

        _characterController.Move((_horizontalVelocity + Vector3.up * _verticalVelocityY) * Time.deltaTime);

        CalculateSteps();
    }

    private void UpdateHorizontalMovement()
    {
        float dt = Time.deltaTime;

        Vector2 targetInput = CanMove ? inputHandler.MoveInput : Vector2.zero;

        _smoothedInput = Vector2.Lerp(_smoothedInput, targetInput, settings.inputSmoothing * 10f * dt);

        bool hasInput = _smoothedInput.sqrMagnitude > 0.0025f;

        float targetSpeed = hasInput ? settings.walkSpeed : 0f;
        float accelRate = hasInput ? settings.accelerationRate : settings.decelerationRate;

        _currentSpeed = Mathf.Lerp(_currentSpeed, targetSpeed, accelRate * dt);
        CurrentNormalizedSpeed = Mathf.Clamp01(_currentSpeed / settings.walkSpeed);

        Vector3 targetDirection = Vector3.zero;
        if (hasInput)
        {
            targetDirection = (_transform.right * _smoothedInput.x + _transform.forward * _smoothedInput.y).normalized;
        }

        _horizontalVelocity = Vector3.Lerp(_horizontalVelocity, targetDirection * _currentSpeed, accelRate * dt);
    }

    private void UpdateVerticalMovement()
    {
        bool isGrounded = _characterController.isGrounded;
        if (isGrounded)
        {
            if (!_wasGrounded && _verticalVelocityY < 0f) _verticalVelocityY *= settings.landingDampFactor;
            _verticalVelocityY = settings.groundAnchorForce;
        }
        else
        {
            _verticalVelocityY = Mathf.Max(_verticalVelocityY + settings.gravityStrength * Time.deltaTime, settings.terminalFallSpeed);
        }
        _wasGrounded = isGrounded;
    }

    private void CalculateSteps()
    {
        if (_characterController.isGrounded && IsMoving)
        {
            _stepDistanceCounter += _horizontalVelocity.magnitude * Time.deltaTime;

            if (_stepDistanceCounter >= settings.stepDistance)
            {
                _stepDistanceCounter = 0f;
                OnStepTaken?.Invoke();
            }
        }
        else
        {
            _stepDistanceCounter = 0f;
        }
    }
}