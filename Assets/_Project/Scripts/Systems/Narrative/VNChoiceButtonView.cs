using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HorrorGame.Narrative
{
    public class VNChoiceButtonView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TextMeshProUGUI label;

        public void Setup(string text, Action onClick)
        {
            if (label != null)
            {
                label.text = text;
            }

            if (button == null)
            {
                return;
            }

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick?.Invoke());
        }
    }
}
