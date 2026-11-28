using Players.LongestRoad;
using Utilities;

namespace CounterDisplayers
{
    public class PlayerLongestRoadCounterDisplayer : PlayerCounterDisplayer
    {
        protected override Counter GetCounter()
        {
            return ThePlayer.GetComponent<PlayerLongestRoadCounter>().TheCounter;
        }
    }
}