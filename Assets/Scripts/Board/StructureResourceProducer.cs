using System.Collections.Generic;
using Players.Resources;
using Structures;
using UnityEngine;

namespace Board
{
    public abstract class StructureResourceProducer : MonoBehaviour
    {
        private PlayerResourceMultiCounter _resourceCounter;

        private void Start()
        {
            var player = GetComponent<Structure>().ThePlayer;
            _resourceCounter = player.GetComponent<PlayerResourceMultiCounter>();
        }
        
        public void ProduceResourcesFrom(HexTerrain hexTerrain)
        {
            foreach (var resource in GetResourcesFrom(hexTerrain))
                _resourceCounter.TheCounters[resource]++;
        }

        protected abstract IEnumerable<Resource> GetResourcesFrom(HexTerrain hexTerrain);
    }
}
