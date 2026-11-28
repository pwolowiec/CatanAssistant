using UnityEngine;

namespace Rolls
{
    public class DiceRoller : MonoBehaviour
    {
        public int Min, Max, DiceCount;
        
        private RollCoordinator _rollCoordinator;

        private void Start()
        {
            _rollCoordinator = FindObjectOfType<RollCoordinator>();
        }
        
        public void RollDice()
        {
            var value = 0;
            for (var i = 0; i < DiceCount; i++)
                value += RollADie();
            _rollCoordinator.AddDiceRoll(value);
        }
        
        private int RollADie()
        {
            return Random.Range(Min, Max + 1);
        }
    }
}
