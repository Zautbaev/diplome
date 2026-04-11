using UnityEngine;

namespace HorrorGame.WorldObjects
{
    public class OutlineHighlighter : MonoBehaviour
    {
        [SerializeField] private GameObject[] highlightObjects;

        public void SetHighlight(bool enabled)
        {
            if (highlightObjects == null)
            {
                return;
            }

            for (var i = 0; i < highlightObjects.Length; i++)
            {
                if (highlightObjects[i] != null)
                {
                    highlightObjects[i].SetActive(enabled);
                }
            }
        }
    }
}
