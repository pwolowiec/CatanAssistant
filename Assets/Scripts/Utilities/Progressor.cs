using System;
using UnityEngine;

namespace Utilities
{
    // has custom Editor
    public class Progressor : MonoBehaviour
    {
        public float ProgressTime;

        public event Action<float> ValueChanged;

        public bool IsActive { get; private set; }

        private float _theValue;

        public float TheValue
        {
            get { return _theValue; }
            set
            {
                _theValue = Mathf.Clamp01(value);
                if (1.0f - value < float.Epsilon)
                {
                    _theValue = 1.0f;
                    IsActive = false;
                }
                
                ValueChanged?.Invoke(_theValue);
            }
        }
        
        public void StartProgress()
        {
            if (IsActive) // TODO: maybe rework this
                throw new ProgressorIsAlreadyActiveException();
                
            TheValue = 0.0f;
            IsActive = true;
        }
        
        private void Update()
        {
            if(IsActive)
                TheValue += Time.deltaTime / ProgressTime;
        }
    }
}
