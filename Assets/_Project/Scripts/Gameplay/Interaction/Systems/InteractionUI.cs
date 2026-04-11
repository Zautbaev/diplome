using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace HorrorGame.Interaction // Обновили namespace, чтобы они с контроллером "видели" друг друга
{
    /// <summary>
    /// Отображение игровых подсказок с поддержкой стилей и плавного Fade.
    /// Видимость управляется через CanvasGroup.
    /// </summary>
    public class InteractionUI : MonoBehaviour // Переименовали класс
    {
        public enum HintStyle { Distant, Normal, Close, Heavy }
        private enum HintState { Hidden, FadingIn, Visible, FadingOut }

        [Header("Ссылки")]
        [SerializeField] private TextMeshProUGUI _hintText;
        [Tooltip("Если не задана — ищется на этом объекте.")]
        [SerializeField] private CanvasGroup _canvasGroup;

        [Header("Параметры Fade")]
        [Range(0.5f, 10f)] [SerializeField] private float _fadeInSpeed = 2.5f;
        [Range(0.5f, 10f)] [SerializeField] private float _fadeOutSpeed = 4f;

        [Header("Прозрачность по стилю")]
        [Range(0f, 1f)] [SerializeField] private float _distantAlphaTarget = 0.3f;
        [Range(0f, 1f)] [SerializeField] private float _normalAlphaTarget = 0.85f;
        [Range(0f, 1f)] [SerializeField] private float _closeAlphaTarget = 1f;

        [Header("Цвета стилей")]
        [SerializeField] private Color _normalColor = new(1f, 1f, 1f, 1f);
        [SerializeField] private Color _heavyColor = new(0.9f, 0.75f, 0.55f, 1f);
        [SerializeField] private Color _distantColor = new(0.65f, 0.65f, 0.65f, 1f);

        private HintState _state = HintState.Hidden;
        private HintStyle _currentStyle;
        private string _currentHint = string.Empty;
        private Coroutine _fadeCoroutine;

        private void Awake()
        {
            if (_canvasGroup == null)
                _canvasGroup = GetComponent<CanvasGroup>();

            if (_canvasGroup != null) _canvasGroup.alpha = 0f;
        }

        private void OnDisable()
        {
            if (_fadeCoroutine != null)
            {
                StopCoroutine(_fadeCoroutine);
                _fadeCoroutine = null;
            }
        }

        public void ShowHint(string text, HintStyle style = HintStyle.Normal)
        {
            if (_hintText == null || _canvasGroup == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(text))
            {
                HideHint();
                return;
            }

            if (_state == HintState.Visible && _currentHint == text && _currentStyle == style)
                return;

            _currentHint = text;
            _currentStyle = style;
            _hintText.text = text;

            ApplyStyle(style);

            _state = HintState.FadingIn;
            StartFade(GetTargetAlpha(style), _fadeInSpeed, () =>
            {
                if (_state == HintState.FadingIn) _state = HintState.Visible;
            });
        }

        public void HideHint()
        {
            if (_canvasGroup == null)
            {
                return;
            }

            if (_state is HintState.Hidden or HintState.FadingOut) return;

            _state = HintState.FadingOut;
            _currentHint = string.Empty;

            StartFade(0f, _fadeOutSpeed, () =>
            {
                if (_state == HintState.FadingOut) _state = HintState.Hidden;
            });
        }

        private void ApplyStyle(HintStyle style)
        {
            if (_hintText == null)
            {
                return;
            }

            (_hintText.color, _hintText.fontStyle) = style switch
            {
                HintStyle.Distant => (_distantColor, FontStyles.Normal),
                HintStyle.Close => (_normalColor, FontStyles.Bold),
                HintStyle.Heavy => (_heavyColor, FontStyles.Italic),
                _ => (_normalColor, FontStyles.Normal)
            };
        }

        private float GetTargetAlpha(HintStyle style) => style switch
        {
            HintStyle.Distant => _distantAlphaTarget,
            HintStyle.Close => _closeAlphaTarget,
            _ => _normalAlphaTarget
        };

        private void StartFade(float targetAlpha, float speed, Action onComplete = null)
        {
            if (_canvasGroup == null)
            {
                onComplete?.Invoke();
                return;
            }

            if (!isActiveAndEnabled)
            {
                _canvasGroup.alpha = targetAlpha;
                onComplete?.Invoke();
                return;
            }

            if (_fadeCoroutine != null)
                StopCoroutine(_fadeCoroutine);

            _fadeCoroutine = StartCoroutine(FadeRoutine(targetAlpha, speed, onComplete));
        }

        private IEnumerator FadeRoutine(float targetAlpha, float speed, Action onComplete)
        {
            if (_canvasGroup == null) yield break;

            while (!Mathf.Approximately(_canvasGroup.alpha, targetAlpha))
            {
                _canvasGroup.alpha = Mathf.MoveTowards(_canvasGroup.alpha, targetAlpha, speed * Time.deltaTime);
                yield return null;
            }

            _canvasGroup.alpha = targetAlpha;
            _fadeCoroutine = null;

            onComplete?.Invoke();
        }
    }
}