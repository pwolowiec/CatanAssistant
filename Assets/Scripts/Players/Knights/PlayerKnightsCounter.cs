using UnityEngine;
using Utilities;

namespace Players.Knights
{
    public class PlayerKnightsCounter : MonoBehaviour
    {
        public Counter TheCounter { get; private set; } = new Counter();
        
        private KnightCoordinator _coordinator;
        private Player _player;
        private PlayerVictoryPointsCounter _victoryPointsCounter;

        private void Awake()
        {
            _coordinator = FindObjectOfType<KnightCoordinator>();
            _player = GetComponent<Player>();
            _victoryPointsCounter = GetComponent<PlayerVictoryPointsCounter>();
        }

        private void Start()
        {
            _coordinator.KnightAddedByPlayer[_player] += AddKnight;
        }

        private void AddKnight()
        {
            TheCounter++;

            if (_coordinator.LargestArmySize < TheCounter.Value)
                UpdateLargestArmy();
        }

        private void UpdateLargestArmy()
        {
            _coordinator.LargestArmySize = TheCounter.Value;
            GainLargestArmyToken();
        }

        private void GainLargestArmyToken()
        {
            _victoryPointsCounter.TheCounter += KnightCoordinator.LargestArmyPointValue; // TODO: remove
            _coordinator.LargestArmySizeChanged += LoseLargestArmyToken;
        }

        private void LoseLargestArmyToken()
        {
            _victoryPointsCounter.TheCounter -= KnightCoordinator.LargestArmyPointValue; // TODO: remove
            _coordinator.LargestArmySizeChanged -= LoseLargestArmyToken;
        }
    }
}
