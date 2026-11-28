using Players.Knights;
using Utilities;

namespace CounterDisplayers
{
    public class PlayerKnightsCounterDisplayer : PlayerCounterDisplayer
    {
        protected override Counter GetCounter()
        {
            return ThePlayer.GetComponent<PlayerKnightsCounter>().TheCounter;
        }
    }
}