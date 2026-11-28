using UnityEngine;
using Utilities;

namespace Players.Resources
{
    public class PlayerResourceMultiCounter : MonoBehaviour
    {
        public CounterDictionary<Resource> TheCounters { get; } = new CounterDictionary<Resource>();
        
        private void Start()
        {
            var player = GetComponentInParent<Player>();
            var coordinator = FindObjectOfType<ResourceCounterCoordinator>();
            
            coordinator.ResourcesReset += TheCounters.ResetAll;
            coordinator.ResourceAdded[player] += AddResource;
        }
        
        private void AddResource(Resource resource)
        {
            TheCounters[resource]++;
        }
    }
}
