using System;
using UnityEngine;
using Utilities;

namespace Gameplay
{
    public class GameplayStarter : MonoBehaviour
    {
        public event Action GameplayStarted;
        
        public Progressor TheProgressor;

        public void StartGameplay()
        {
            TheProgressor.StartProgress();
            
            GameplayStarted?.Invoke();
        }
    }
}
