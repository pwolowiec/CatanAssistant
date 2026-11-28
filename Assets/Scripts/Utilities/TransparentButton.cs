using UnityEngine;
using UnityEngine.UI;

namespace Utilities
{
    public class TransparentButton : MonoBehaviour
    {
        // attach this to button's Image
        // set sprite -> Advanced -> Read/Write Enabled to true
        
        private void Start()
        {
            GetComponent<Image>().alphaHitTestMinimumThreshold = 0.1f;
        }
    }
}
