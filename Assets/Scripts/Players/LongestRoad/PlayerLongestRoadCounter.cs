using UnityEngine;
using Utilities;

namespace Players.LongestRoad
{
    // TODO: rework all of this
    public class PlayerLongestRoadCounter : MonoBehaviour
    {
        public Counter TheCounter { get; private set; } = new Counter();
        
        private LongestRoadCoordinator _coordinator;
        private Player _player;
        private PlayerVictoryPointsCounter _victoryPointsCounter;
        
        private bool _isHoldingAnAward;
        
        private void Awake()
        {
            _coordinator = FindObjectOfType<LongestRoadCoordinator>();
            _player = GetComponent<Player>();
            _victoryPointsCounter = GetComponent<PlayerVictoryPointsCounter>();
        }
        
        private void Start()
        {
            _coordinator.LongestRoadCalculated[_player] += SetValue;
            _coordinator.LongestRoadAwarded += TryToClaimAward;
        }
        
        private void SetValue(int x)
        {
            TheCounter.Reset();
            TheCounter += x;
        }

        private void TryToClaimAward(Player player)
        {
            if (_isHoldingAnAward)
                _victoryPointsCounter.TheCounter -= LongestRoadCoordinator.LongestRoadPointValue;

            _isHoldingAnAward = false;
            
            if (player != _player) return;
            
            _isHoldingAnAward = true;
            _victoryPointsCounter.TheCounter += LongestRoadCoordinator.LongestRoadPointValue;
        }
    }
}
