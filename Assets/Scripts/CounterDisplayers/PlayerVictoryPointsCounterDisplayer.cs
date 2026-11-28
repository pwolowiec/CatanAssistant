using Players;
using Utilities;

namespace CounterDisplayers
{
    public class PlayerVictoryPointsCounterDisplayer : PlayerCounterDisplayer
    {
        protected override Counter GetCounter()
        {
            return ThePlayer.GetComponent<PlayerVictoryPointsCounter>().TheCounter;
        }
    }
}