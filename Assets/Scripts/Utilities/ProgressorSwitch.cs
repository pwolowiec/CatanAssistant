using UnityEngine;

namespace Utilities
{
    public class ProgressorSwitch : MonoBehaviour
    {
        public Progressor UpProgressor;
        public Progressor DownProgressor;

        public bool StartsAtUpPosition;
        
        private bool _isGoingUp;
        private bool AnyProgressorIsActive => UpProgressor.IsActive || DownProgressor.IsActive;

        public void SwitchOn()
        {
            Switch(true);
        }

        public void SwitchOff()
        {
            Switch(false);
        }
        
        public void Toggle()
        {
            Switch(!_isGoingUp);
        }

        private void Switch(bool shouldGoUp)
        {
            if (AnyProgressorIsActive) throw new ProgressorIsActiveException();

            if (_isGoingUp == shouldGoUp) return;
            
            _isGoingUp = shouldGoUp;
            
            if(_isGoingUp)
                UpProgressor.StartProgress();
            else
                DownProgressor.StartProgress();
        }

        private void Start()
        {
            _isGoingUp = StartsAtUpPosition;
        }
    }
}
