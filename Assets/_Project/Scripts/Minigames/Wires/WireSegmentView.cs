using UnityEngine;

namespace HorrorGame.Minigames.Wires
{
    public class WireSegmentView : MonoBehaviour
    {
        [SerializeField] private RectTransform lineRect;
        [SerializeField] private float thickness = 8f;

        private void Awake()
        {
            if (lineRect == null)
            {
                lineRect = transform as RectTransform;
            }

            Hide();
        }

        public void SetFromScreenPoints(RectTransform canvasRect, Camera uiCamera, Vector2 startScreen, Vector2 endScreen)
        {
            if (lineRect == null || canvasRect == null)
            {
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, startScreen, uiCamera, out var localStart);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, endScreen, uiCamera, out var localEnd);

            var delta = localEnd - localStart;
            var distance = delta.magnitude;
            var angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;

            lineRect.gameObject.SetActive(true);
            lineRect.anchoredPosition = (localStart + localEnd) * 0.5f;
            lineRect.sizeDelta = new Vector2(distance, thickness);
            lineRect.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        public void Hide()
        {
            if (lineRect != null)
            {
                lineRect.gameObject.SetActive(false);
            }
        }
    }
}