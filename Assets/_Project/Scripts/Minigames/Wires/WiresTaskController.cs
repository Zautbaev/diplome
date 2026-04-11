using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace HorrorGame.Minigames.Wires
{
    public class WiresTaskController : MonoBehaviour
    {
        [SerializeField] private List<WireEndpoint> leftEndpoints = new List<WireEndpoint>();
        [SerializeField] private List<WireEndpoint> rightEndpoints = new List<WireEndpoint>();

        [Header("Randomization")]
        [SerializeField] private bool randomizeOnStart = true;
        [SerializeField] private bool randomizeLeftEndpoints = true;
        [SerializeField] private bool randomizeRightEndpoints = true;

        [Header("Optional")]
        [SerializeField] private UnityEvent onCompleted;

        public static event Action TaskCompleted;

        private readonly Dictionary<int, WireEndpoint> _rightByChannel = new Dictionary<int, WireEndpoint>();
        private readonly HashSet<int> _solvedChannels = new HashSet<int>();

        private void Awake()
        {
            if (randomizeOnStart)
            {
                if (randomizeLeftEndpoints)
                {
                    RandomizeEndpointPositions(leftEndpoints);
                }

                if (randomizeRightEndpoints)
                {
                    RandomizeEndpointPositions(rightEndpoints);
                }
            }

            BuildLookup();
        }

        private void RandomizeEndpointPositions(List<WireEndpoint> endpoints)
        {
            var anchors = new List<RectTransform>(endpoints.Count);
            var slots = new List<RectSlotState>(endpoints.Count);

            for (var i = 0; i < endpoints.Count; i++)
            {
                var endpoint = endpoints[i];
                if (endpoint == null || endpoint.Anchor == null)
                {
                    continue;
                }

                anchors.Add(endpoint.Anchor);
                slots.Add(RectSlotState.From(endpoint.Anchor));
            }

            if (anchors.Count <= 1)
            {
                return;
            }

            for (var i = slots.Count - 1; i > 0; i--)
            {
                var swapIndex = UnityEngine.Random.Range(0, i + 1);
                (slots[i], slots[swapIndex]) = (slots[swapIndex], slots[i]);
            }

            for (var i = 0; i < anchors.Count; i++)
            {
                slots[i].ApplyTo(anchors[i]);
            }
        }

        private readonly struct RectSlotState
        {
            private readonly Vector2 _anchorMin;
            private readonly Vector2 _anchorMax;
            private readonly Vector2 _pivot;
            private readonly Vector2 _sizeDelta;
            private readonly Vector2 _anchoredPosition;

            private RectSlotState(Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 sizeDelta, Vector2 anchoredPosition)
            {
                _anchorMin = anchorMin;
                _anchorMax = anchorMax;
                _pivot = pivot;
                _sizeDelta = sizeDelta;
                _anchoredPosition = anchoredPosition;
            }

            public static RectSlotState From(RectTransform rect)
            {
                return new RectSlotState(rect.anchorMin, rect.anchorMax, rect.pivot, rect.sizeDelta, rect.anchoredPosition);
            }

            public void ApplyTo(RectTransform rect)
            {
                rect.anchorMin = _anchorMin;
                rect.anchorMax = _anchorMax;
                rect.pivot = _pivot;
                rect.sizeDelta = _sizeDelta;
                rect.anchoredPosition = _anchoredPosition;
            }
        }

        private void BuildLookup()
        {
            _rightByChannel.Clear();

            for (var i = 0; i < rightEndpoints.Count; i++)
            {
                var endpoint = rightEndpoints[i];
                if (endpoint == null)
                {
                    continue;
                }

                _rightByChannel[endpoint.ChannelId] = endpoint;
                endpoint.SetConnected(false);
            }

            for (var i = 0; i < leftEndpoints.Count; i++)
            {
                leftEndpoints[i]?.SetConnected(false);
            }

            _solvedChannels.Clear();
        }

        public bool TryResolveDrop(WireEndpoint leftEndpoint, PointerEventData eventData, out WireEndpoint resolvedTarget)
        {
            resolvedTarget = null;

            if (leftEndpoint == null || eventData == null)
            {
                return false;
            }

            if (leftEndpoint.Side != WireEndpoint.EndpointSide.Left)
            {
                return false;
            }

            if (_solvedChannels.Contains(leftEndpoint.ChannelId))
            {
                return false;
            }

            var dropObject = eventData.pointerCurrentRaycast.gameObject;
            if (dropObject == null)
            {
                return false;
            }

            var dropEndpoint = dropObject.GetComponentInParent<WireEndpoint>();
            if (dropEndpoint == null || dropEndpoint.Side != WireEndpoint.EndpointSide.Right)
            {
                return false;
            }

            if (dropEndpoint.ChannelId != leftEndpoint.ChannelId)
            {
                return false;
            }

            if (_solvedChannels.Contains(dropEndpoint.ChannelId))
            {
                return false;
            }

            if (!_rightByChannel.TryGetValue(leftEndpoint.ChannelId, out var rightEndpoint) || rightEndpoint == null)
            {
                return false;
            }

            _solvedChannels.Add(leftEndpoint.ChannelId);
            leftEndpoint.SetConnected(true);
            rightEndpoint.SetConnected(true);
            resolvedTarget = rightEndpoint;

            if (_solvedChannels.Count >= leftEndpoints.Count && leftEndpoints.Count > 0)
            {
                onCompleted?.Invoke();
                TaskCompleted?.Invoke();
            }

            return true;
        }
    }
}