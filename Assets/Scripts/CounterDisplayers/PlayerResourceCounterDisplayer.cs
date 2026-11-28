using Players.Resources;
using Utilities;

namespace CounterDisplayers
{
    public class PlayerResourceCounterDisplayer : PlayerCounterDisplayer
    {      
        public Resource TheResource;

        protected override void DisplayTheValue(int x)
        {
            TheText.text = x == 0 ? "" : x.ToString();
        }
        
        protected override Counter GetCounter()
        {
            return ThePlayer.GetComponent<PlayerResourceMultiCounter>().TheCounters[TheResource];
        }
    }
}
