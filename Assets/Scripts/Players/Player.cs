using UnityEngine;

namespace Players
{
    public class Player : MonoBehaviour
    {
        public Color TheColor;
        
        public string PlayerName => name.Substring(0, name.IndexOf(' '));
    }
}
