using UnityEngine;
using UnityEngine.UI;

namespace Rolls
{
    public class RollStackTile : MonoBehaviour 
    {
        public Image PlayerColorImage;
    
        public CanvasRenderer MainRenderer;
        public Color NewTileColor;
        public Color OldTileColor;
        public int NoOfShades;
    
        private int _currentShadeNo;

        private float CurrentShade => (float) _currentShadeNo / NoOfShades;

        private void Start()
        {
            MakeOlder();
        }

        public void MakeOlder()
        {
            MainRenderer.SetColor(Color.Lerp(NewTileColor, OldTileColor, CurrentShade));
            _currentShadeNo++;
        }

        public void SetPlayerColor(Color color)
        {
            PlayerColorImage.color = color;
        }
    }
}
