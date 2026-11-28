using UnityEngine;
using Utilities;

namespace Board
{
    public class HexNumber : MonoBehaviour
    {
        public int Value;

        private HexArea _hexArea;

        private void Awake()
        {
            Util.DisableUntilGameplay(this);
        }
        
        private void Start()
        {
            _hexArea = GetComponentInParent<HexArea>();
            FindObjectOfType<RollCoordinator>().DiceRolledWithValue[Value] += ActivateArea;
        }

        private void ActivateArea()
        {
            _hexArea.Activate();
        }
    }
}
