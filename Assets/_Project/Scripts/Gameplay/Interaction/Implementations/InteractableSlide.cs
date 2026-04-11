using System;
using System.Collections;
using UnityEngine;

namespace HorrorGame.Interaction
{
    public class InteractableSlide : AnimatedInteractable
    {
        [Header("Slide Animation")]
        [SerializeField] private Vector3 _slideAxis = Vector3.right;
        [SerializeField] private float _slideDistance = 1.2f;
        [SerializeField] private float _slideDirection = 1f;
        
        [Range(0.1f, 3f)] [SerializeField] private float _duration = 0.7f;
        [SerializeField] private AnimationCurve _curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Vector3 _closedPosition;
        private Vector3 _openedPosition;

        private void Awake()
        {
            _closedPosition = transform.localPosition;
            _openedPosition = _closedPosition + _slideAxis.normalized * (_slideDistance * _slideDirection);
            
            if (_isOpen) transform.localPosition = _openedPosition;
        }

        protected override void AnimateOpen() => 
            StartAnimationRoutine(AnimatePosition(_closedPosition, _openedPosition, () => _isOpen = true));

        protected override void AnimateClose() => 
            StartAnimationRoutine(AnimatePosition(_openedPosition, _closedPosition, () => _isOpen = false));

        private IEnumerator AnimatePosition(Vector3 from, Vector3 to, Action onComplete)
        {
            float elapsed = 0f;
            while (elapsed < _duration)
            {
                elapsed += Time.deltaTime;
                transform.localPosition = Vector3.Lerp(from, to, _curve.Evaluate(Mathf.Clamp01(elapsed / _duration)));
                yield return null;
            }
            transform.localPosition = to;
            _animationCoroutine = null;
            onComplete?.Invoke();
        }
    }
}