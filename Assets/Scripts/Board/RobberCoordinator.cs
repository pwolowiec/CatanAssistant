using System;
using Players.Knights;
using UnityEngine;

namespace Board
{
    public class RobberCoordinator : MonoBehaviour
    {
        public event Action RobberActivated;
        public event Action RobberLeftCamp;

        private void Start()
        {
            GetComponent<KnightCoordinator>().KnightAdded += ActivateRobber;
            GetComponent<RollCoordinator>().DiceRolledWithValue[7] += ActivateRobber;
        }

        private void ActivateRobber()
        {
            RobberActivated?.Invoke();
        }

        public void LeaveCurrentCamp()
        {
            RobberLeftCamp?.Invoke();
        }
    }
}
