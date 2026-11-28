using UnityEngine;
using UnityEngine.UI;

namespace Setup.Players
{
    public class SwitchableButton : MonoBehaviour, ISwitchable
    {
        private Button _button;

        private void Start()
        {
            _button = GetComponent<Button>();
        }
        
        public void SwitchOn()
        {
            _button.interactable = true;
        }
        
        public void SwitchOff()
        {
            _button.interactable = false;
        }
    }
}
