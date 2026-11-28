using System;
using UnityEngine;
using Utilities;

namespace Players.Knights
{
    public class KnightCoordinator : MonoBehaviour
    {
        public const int LargestArmyPointValue = 2;
        private const int MinLargestArmySize = 3;

        public event Action KnightAdded;
        public EventDictionary<Player> KnightAddedByPlayer = new EventDictionary<Player>();
        public event Action LargestArmySizeChanged;
        
        private PlayerCoordinator _playerCoordinator;

        private int _largestArmySize;
        public int LargestArmySize
        {
            get { return _largestArmySize; }
            set
            {
                _largestArmySize = value; 
                LargestArmySizeChanged?.Invoke();
            }
        }
        
        public void AddKnight()
        {
            KnightAdded?.Invoke();
            KnightAddedByPlayer[_playerCoordinator.CurrentPlayer]?.Invoke();
        }

        private void Start()
        {
            _playerCoordinator = FindObjectOfType<PlayerCoordinator>();
            LargestArmySize = MinLargestArmySize - 1;
        }
    }
}
