using System;
using System.Collections.Generic;
using Structures;
using UnityEngine;

namespace Players.Structures
{
    public class PlayerStructureLimitChecker : MonoBehaviour
    {
        private PlayerStructureMultiCounter _structureCounters;

        private readonly Dictionary<Type, int> _limits = new Dictionary<Type, int>
        {
            [typeof(Settlement)] = 5,
            [typeof(City)] = 4,
            [typeof(Road)] = 15
        };
        
        private void Awake()
        {
            _structureCounters = GetComponent<PlayerStructureMultiCounter>();
        }

        public bool StructureIsAvailable(Type type)
        {
            return _structureCounters[type].Value < _limits[type];
        }
    }
}
