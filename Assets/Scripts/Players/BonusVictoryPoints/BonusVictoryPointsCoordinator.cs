using UnityEngine;
using Utilities;

namespace Players.BonusVictoryPoints
{
    public class BonusVictoryPointsCoordinator : MonoBehaviour
    {
        private PlayerCoordinator _playerCoordinator;

        public EventDictionary<Player> BonusVictoryPointAdded = new EventDictionary<Player>();

        private void Start()
        {
            _playerCoordinator = GetComponent<PlayerCoordinator>();
        }
        
        public void AddBonusVictoryPoint()
        {
            BonusVictoryPointAdded[_playerCoordinator.CurrentPlayer]?.Invoke();
        }
    }
}
