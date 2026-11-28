using UnityEngine;
using UnityEngine.UI;

namespace Board
{
    public class HexTerrainRobberCamp : MonoBehaviour
    {
        private Image _theImage;

        private bool IsOccupied
        {
            get { return _theImage.enabled; }
            set { _theImage.enabled = value; }
        }

        public bool IsEmpty => !IsOccupied;

        public void Occupy()
        {
            IsOccupied = true;
        }

        public void Leave()
        {
            IsOccupied = false;
        }
        
        private void Awake()
        {
            _theImage = GetComponent<Image>();
        }
    }
}
