using UnityEngine;

namespace Setup.Players
{
    public class ChildrenSwitcher : MonoBehaviour
    {
        public void SwitchOnChildren()
        {
            foreach (var child in gameObject.GetComponentsInChildren<ISwitchable>())
                child.SwitchOn();
        }
        
        public void SwitchOffChildren()
        {
            foreach (var child in gameObject.GetComponentsInChildren<ISwitchable>())
                child.SwitchOff();
        }
    }
}
