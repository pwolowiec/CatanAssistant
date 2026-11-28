using System;
using UnityEngine;
using Utilities;

namespace Players.Resources
{
    public class ResourceCounterCoordinator : MonoBehaviour
    {
        public EventDictionary<Player, Resource> ResourceAdded = new EventDictionary<Player, Resource>();
        public event Action ResourcesReset;
        
        public void AddResource(Player player, Resource resource)
        {
            ResourceAdded[player]?.Invoke(resource);
        }

        private void Start()
        {
            GetComponent<TurnCoordinator>().NewTurnStarted += () => ResourcesReset?.Invoke();
        }
    }
}
