using UnityEngine;
using Utilities;

namespace Players.BonusVictoryPoints
{
    public class PlayerBonusVictoryPointsCounter : MonoBehaviour
    {
        public Counter TheCounter { get; private set; } = new Counter();
        
        private BonusVictoryPointsCoordinator _coordinator;
        private Player _player;
        private PlayerVictoryPointsCounter _victoryPointsCounter;

        private void Awake()
        {
            _coordinator = FindObjectOfType<BonusVictoryPointsCoordinator>();
            _player = GetComponent<Player>();
            _victoryPointsCounter = GetComponent<PlayerVictoryPointsCounter>();
        }

        private void Start()
        {
            _coordinator.BonusVictoryPointAdded[_player] += AddBonusVictoryPoint;
        }

        private void AddBonusVictoryPoint()
        {
            TheCounter++;
            _victoryPointsCounter.TheCounter++;
        }
    }
}
