using UnityEngine;

namespace Logger
{
    public class TurnCoordinatorLogger : MonoBehaviour
    {
        private void Start()
        {
            var nts = FindObjectOfType<TurnCoordinator>();
            
            nts.NewTurnStarted += () =>
                Debug.LogFormat("Turn {0} started", nts.TurnNumber);
        }
    }
}