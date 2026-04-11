using System;
using System.Collections;
using UnityEngine;

namespace HorrorGame.Interaction
{
    public class InteractableHinge : AnimatedInteractable
    {
        [Header("Hinge Animation")]
        [SerializeField] private Vector3 _hingeAxis = Vector3.up;
        [SerializeField] private float _openDirection = 1f;
        [Range(30f, 180f)] [SerializeField] private float _openAngle = 90f;
        
        [Range(0.1f, 3f)] [SerializeField] private float _duration = 0.6f;
        [SerializeField] private AnimationCurve _curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Quaternion _closedRotation;
        private Quaternion _openedRotation;

        private void Awake()
        {
            _closedRotation = transform.localRotation;
            _openedRotation = _closedRotation * Quaternion.AngleAxis(_openAngle * _openDirection, _hingeAxis);
            
            if (_isOpen) transform.localRotation = _openedRotation;
        }

        protected override void AnimateOpen() => 
            StartAnimationRoutine(AnimateRotation(_closedRotation, _openedRotation, () => _isOpen = true));

        protected override void AnimateClose() => 
            StartAnimationRoutine(AnimateRotation(_openedRotation, _closedRotation, () => _isOpen = false));

        private IEnumerator AnimateRotation(Quaternion from, Quaternion to, Action onComplete)
        {
            float elapsed = 0f;
            while (elapsed < _duration)
            {
                elapsed += Time.deltaTime;
                transform.localRotation = Quaternion.Slerp(from, to, _curve.Evaluate(Mathf.Clamp01(elapsed / _duration)));
                yield return null;
            }
            transform.localRotation = to;
            _animationCoroutine = null;
            onComplete?.Invoke();
        }
    }
}