using System;
using System.Collections;
using UnityEngine;

namespace HorrorGame.Interaction
{
    public class SubInteractable : MonoBehaviour
    {
        [Header("Hinge Settings")]
        [Range(30f, 150f)] [SerializeField] private float _openAngle = 95f;
        [SerializeField] private float _openDirection = 1f;
        [SerializeField] private Vector3 _hingeAxis = Vector3.up;

        [Header("Animation Settings")]
        [Range(0.1f, 3f)] [SerializeField] private float _duration = 0.55f;
        [SerializeField] private AnimationCurve _curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Quaternion _closedRotation;
        private Quaternion _openedRotation;
        private Coroutine _animationCoroutine;

        public bool IsAnimating => _animationCoroutine != null;

        private void Awake()
        {
            _closedRotation = transform.localRotation;
            _openedRotation = _closedRotation * Quaternion.AngleAxis(_openAngle * _openDirection, _hingeAxis);
        }

        public void AnimateOpen(Action onComplete)
        {
            if (_animationCoroutine != null) StopCoroutine(_animationCoroutine);
            _animationCoroutine = StartCoroutine(AnimateRotation(_closedRotation, _openedRotation, onComplete));
        }

        public void AnimateClose(Action onComplete)
        {
            if (_animationCoroutine != null) StopCoroutine(_animationCoroutine);
            _animationCoroutine = StartCoroutine(AnimateRotation(_openedRotation, _closedRotation, onComplete));
        }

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