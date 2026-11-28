using UnityEngine;
using UnityEngine.UI;

namespace Rolls
{
    public class RollHistoryEntry : MonoBehaviour 
    {
        public Text NumberText;
        public Image PlayerColorImage;
    
        public void SetNumber(int number)
        {
            NumberText.text = number.ToString();
        }

        public void SetPlayerColor(Color color)
        {
            PlayerColorImage.color = color;
        }
    }
}
