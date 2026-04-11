using UnityEngine;

[CreateAssetMenu(fileName = "PT_MovementSettings", menuName = "HorrorGame/Movement Settings")]
public class MovementSettings : ScriptableObject
{
    [Header("Скорость")]
    public float walkSpeed = 1.35f;
    public float accelerationRate = 1.8f;
    public float decelerationRate = 10f;
    [Range(0.01f, 1f)] public float inputSmoothing = 0.3f;

    [Header("Гравитация")]
    public float gravityStrength = -18f;
    public float groundAnchorForce = -2f;
    public float terminalFallSpeed = -20f;
    public float landingDampFactor = 0.85f;

    [Header("Шаги")]
    public float stepDistance = 1.2f; // Расстояние, через которое засчитывается шаг
}