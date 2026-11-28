using UnityEngine;
using Utilities;

namespace Rolls
{
    public class RollStack : MonoBehaviour
    {
        public RollCoordinator TheRollCoordinator;
    
        public int Value { get; private set; }
    
        private void Start()
        {
            Value = GetComponent<NameValueFinder>().GetValue();
        }

        public void CreateNewRoll()
        {
            TheRollCoordinator.AddDiceRoll(Value);
        }
    }
}
