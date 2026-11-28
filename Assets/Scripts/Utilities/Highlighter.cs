using UnityEngine;
using UnityEngine.UI;

namespace Utilities
{
    public class Highlighter : MonoBehaviour // TODO: make abstract or something
    {
        public Image TheRenderer;
        public Color HighlightedColor;
        public Color NormalColor;
        public float HighlightTime;

        private float _startTime;
        private float CurrentShade => (Time.time - _startTime) / HighlightTime;

        protected void Start()
        {
            StopHighlighting();
        }

        private void Update()
        {
            TheRenderer.color = Color.Lerp(HighlightedColor, NormalColor, CurrentShade);
        }

        public void Highlight()
        {
            _startTime = Time.time;
        }

        public void StopHighlighting()
        {
            _startTime = Time.time - HighlightTime;
        }
    }
}
