using Gameplay;
using Players;
using UnityEngine;
using UnityEngine.UI;
using Utilities;

namespace CounterDisplayers
{
    public abstract class PlayerCounterDisplayer : MonoBehaviour
    {
        public Text TheText;
        public string TextFormat = "{0}";
        
        public PlayerInfo ThePlayerInfo;
        protected Player ThePlayer => ThePlayerInfo.ThePlayer;
    
        private void Start()
        {
            FindObjectOfType<GameplayStarter>().GameplayStarted += SetUpDisplayingValue;
        }

        private void SetUpDisplayingValue()
        {
            if(ThePlayer == null) return;

            var counter = GetCounter();
            
            counter.ValueChangedTo += DisplayTheValue;
            DisplayTheValue(counter.Value);
        }

        protected virtual void DisplayTheValue(int x)
        {
            TheText.text = string.Format(TextFormat, x);
        }

        protected abstract Counter GetCounter();
    }
}
