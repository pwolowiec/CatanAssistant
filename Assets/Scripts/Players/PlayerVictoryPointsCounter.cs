using Players.Structures;
using Structures;
using UnityEngine;
using Utilities;

namespace Players
{
    public class PlayerVictoryPointsCounter : MonoBehaviour
    {
        public Counter TheCounter { get; set; } = new Counter();

        // TODO
        private void Start()
        {
            var structureMultiCounter = GetComponent<PlayerStructureMultiCounter>();
            structureMultiCounter[typeof(Settlement)].ValueChangedFromTo += UpdatePoints;
            structureMultiCounter[typeof(City)].ValueChangedFromTo += UpdatePoints;
            structureMultiCounter[typeof(City)].ValueChangedFromTo += UpdatePoints;
        }

        private void UpdatePoints(int oldValue, int newValue)
        {
            TheCounter += newValue - oldValue;
        }
    }
}
