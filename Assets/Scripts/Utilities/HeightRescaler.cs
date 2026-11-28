using System;
using UnityEngine;

namespace Utilities
{
    public class HeightRescaler : MonoBehaviour
    {
        public int MaxHeight;
        public int InitialHeight;
    
        private RectTransform _rectTransform;

        private int _currentHeight;

        private void Start()
        {
            _rectTransform = GetComponent<RectTransform>();
            RescaleToHeight(InitialHeight);
        }

        public void RescaleToInclude(int height)
        {
            height++;
            if (_currentHeight < height)
                RescaleToHeight(height);
        }
    
        private void RescaleToHeight(int height)
        {
            if (height > MaxHeight)
                throw new InvalidHeightException();
            _currentHeight = height;
            _rectTransform.anchorMax = new Vector2(1.0f, (float) MaxHeight / height);
        }
    
        private class InvalidHeightException : Exception {}
    }
}
