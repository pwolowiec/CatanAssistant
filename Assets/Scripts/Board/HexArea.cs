using System;
using UnityEngine;

namespace Board
{
    [Serializable]
    public class HexArea : MonoBehaviour
    {
        public event Action Activated;
        
        public void Activate() { Activated?.Invoke(); }
    }
}
