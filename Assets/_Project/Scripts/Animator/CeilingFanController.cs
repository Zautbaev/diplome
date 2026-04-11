using UnityEngine;

public class CeilingFanController : MonoBehaviour
{
    [Header("Лопасти — ПЕРЕТАЩИ ВРУЧНУЮ")]
    [SerializeField] private Transform bladesTransform;

    [Header("Скорость (градусов/сек)")]
    [SerializeField] private float speed = 200f;

    private bool _isReady;

    private void Start()
    {
        _isReady = bladesTransform != null;

        if (!_isReady)
            Debug.LogError("[FAN] bladesTransform не назначен в Inspector.", this);
    }

    private void Update()
    {
        if (!_isReady) return;

        bladesTransform.Rotate(Vector3.up, speed * Time.deltaTime, Space.Self);
    }
}