using UnityEngine;
using UnityEngine.UI;

namespace HorrorGame.Minigames.Wires
{
    public class WireEndpoint : MonoBehaviour
    {
        public enum EndpointSide
        {
            Left,
            Right
        }

        [SerializeField] private EndpointSide side;
        [SerializeField] [Min(0)] private int channelId;
        [SerializeField] private RectTransform anchor;
        [SerializeField] private Image stateImage;
        [SerializeField] private Color idleColor = Color.white;
        [SerializeField] private Color connectedColor = new Color(0.7f, 1f, 0.7f, 1f);

        public EndpointSide Side => side;
        public int ChannelId => channelId;
        public RectTransform Anchor => anchor != null ? anchor : transform as RectTransform;
        public bool IsConnected { get; private set; }

        private void Awake()
        {
            if (anchor == null)
            {
                anchor = transform as RectTransform;
            }

            SetConnected(false);
        }

        public void SetConnected(bool value)
        {
            IsConnected = value;

            if (stateImage == null)
            {
                return;
            }

            stateImage.color = value ? connectedColor : idleColor;
        }
    }
}