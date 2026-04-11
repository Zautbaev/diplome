using UnityEngine;
using UnityEngine.EventSystems;

namespace HorrorGame.Minigames.Wires
{
    public class WireDragHandle : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private WiresTaskController taskController;
        [SerializeField] private WireEndpoint sourceEndpoint;
        [SerializeField] private WireSegmentView segmentView;
        [SerializeField] private RectTransform canvasRect;
        [SerializeField] private Camera uiCamera;

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!IsConfigured())
            {
                return;
            }

            DrawToPointer(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!IsConfigured())
            {
                return;
            }

            DrawToPointer(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!IsConfigured())
            {
                return;
            }

            if (taskController.TryResolveDrop(sourceEndpoint, eventData, out var targetEndpoint))
            {
                var startScreen = RectTransformUtility.WorldToScreenPoint(uiCamera, sourceEndpoint.Anchor.position);
                var endScreen = RectTransformUtility.WorldToScreenPoint(uiCamera, targetEndpoint.Anchor.position);
                segmentView.SetFromScreenPoints(canvasRect, uiCamera, startScreen, endScreen);
                return;
            }

            segmentView.Hide();
        }

        private bool IsConfigured()
        {
            return taskController != null && sourceEndpoint != null && segmentView != null && canvasRect != null;
        }

        private void DrawToPointer(PointerEventData eventData)
        {
            var startScreen = RectTransformUtility.WorldToScreenPoint(uiCamera, sourceEndpoint.Anchor.position);
            segmentView.SetFromScreenPoints(canvasRect, uiCamera, startScreen, eventData.position);
        }
    }
}