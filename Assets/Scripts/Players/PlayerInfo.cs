using UnityEngine;
using UnityEngine.UI;

namespace Players
{
    // has custom Editor
    public class PlayerInfo : MonoBehaviour
    {
        [SerializeField]
        private Player _player;
        public Player ThePlayer
        {
            get { return _player; }
            set
            {
                if (_player == value) return;
            
                _player = value;
                UpdateObjectName();
                UpdateImageColor();
            }
        }
    
        private void UpdateObjectName()
        { 
            var i = name.IndexOf('[');
            if(i != -1)
                name = name.Substring(0, i);
            name = name.Trim();

            if(ThePlayer != null)
                name = name + " [" + ThePlayer.PlayerName + "]";
        }
    
        private void UpdateImageColor()
        {
            var image = GetComponent<Image>();
            var color = ThePlayer != null ? ThePlayer.TheColor : Color.gray;
        
            if (image != null)
                image.color = color;
        }
    }
}
