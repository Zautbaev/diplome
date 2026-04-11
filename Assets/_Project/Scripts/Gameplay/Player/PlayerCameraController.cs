using UnityEngine;

[RequireComponent(typeof(Camera))]
public class PlayerCameraController : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private PlayerMovementController movementController;
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private Transform playerBody;

    [Header("Настройки")]
    public float mouseSensitivity = 60f;
    public float focusTargetFOV = 35f;
    public float focusTransitionSpeed = 5f;

    [Header("Покачивание (Head Bob)")]
    public float swayLateralAmplitude = 0.025f;
    public float swayVerticalAmplitude = 0.035f;
    public float swayFrequency = 1.2f;

    public bool CanRotate { get; set; } = true;

    private Camera _mainCamera;
    private float _defaultFOV;
    private float _currentFocusWeight;
    
    private float _targetPitch;
    private float _swayTimer;
    private Vector3 _swayOffset;

    private void Awake()
    {
        _mainCamera = GetComponent<Camera>();
        _defaultFOV = _mainCamera.fieldOfView;
        
        Vector3 rot = cameraHolder.localEulerAngles;
        _targetPitch = rot.x > 180f ? rot.x - 360f : rot.x;
    }

    private void LateUpdate()
    {
        UpdateFocus();
        UpdateRotation();
        UpdateCameraSway();
    }

    private void UpdateFocus()
    {
        float targetWeight = inputHandler.IsFocusing ? 1f : 0f;
        _currentFocusWeight = Mathf.MoveTowards(_currentFocusWeight, targetWeight, focusTransitionSpeed * Time.deltaTime);

        _mainCamera.fieldOfView = Mathf.Lerp(_defaultFOV, focusTargetFOV, _currentFocusWeight);
        // Здесь же можно интерполировать настройки твоего Post-Processing (Depth of Field)
    }

    private void UpdateRotation()
    {
        if (!CanRotate) return;

        // Чувствительность падает, если мы в фокусе
        float currentSensitivity = Mathf.Lerp(mouseSensitivity, mouseSensitivity * 0.4f, _currentFocusWeight);
        
        Vector2 input = inputHandler.LookInput * (currentSensitivity * Time.deltaTime);

        // Поворот тела (Влево/Вправо)
        playerBody.Rotate(Vector3.up * input.x);

        // Наклон головы (Вверх/Вниз) с ограничением
        _targetPitch = Mathf.Clamp(_targetPitch - input.y, -65f, 70f);
        cameraHolder.localRotation = Quaternion.Euler(_targetPitch, 0f, 0f);
    }

    private void UpdateCameraSway()
    {
        if (movementController == null || !movementController.IsMoving) 
        {
            _swayOffset = Vector3.Lerp(_swayOffset, Vector3.zero, 5f * Time.deltaTime);
        }
        else
        {
            // Фигура-8 (Лиссажу) на основе текущей скорости
            _swayTimer += Time.deltaTime * swayFrequency * (0.8f + movementController.CurrentNormalizedSpeed * 0.2f);
            
            float phase = _swayTimer * Mathf.PI * 2f;
            float lateral = Mathf.Sin(phase) * swayLateralAmplitude;
            float vertical = -Mathf.Abs(Mathf.Cos(phase)) * swayVerticalAmplitude;

            // Если игрок вглядывается (Focus), покачивание уменьшается
            float swayDamp = Mathf.Lerp(1f, 0.3f, _currentFocusWeight);
            _swayOffset = new Vector3(lateral, vertical, 0f) * swayDamp * movementController.CurrentNormalizedSpeed;
        }

        transform.localPosition = _swayOffset;
    }
}