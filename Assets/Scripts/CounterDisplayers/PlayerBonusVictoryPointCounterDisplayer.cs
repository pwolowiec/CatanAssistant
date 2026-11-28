using Players.BonusVictoryPoints;
using Utilities;

namespace CounterDisplayers
{
    public class PlayerBonusVictoryPointCounterDisplayer : PlayerCounterDisplayer
    {
        protected override Counter GetCounter()
        {
            return ThePlayer.GetComponent<PlayerBonusVictoryPointsCounter>().TheCounter;
        }
    }
}
