using System;
using UnityEngine;
using Utilities;

namespace Players.Structures
{
    // TODO - rename
    public class PlayerStructureMultiCounter : MonoBehaviour
    {
        private CounterDictionary<Type> TheCounters { get; } = new CounterDictionary<Type>();
        
        public Counter this[Type key]
        {
            get { return TheCounters[key]; }
            set { TheCounters[key] = value; }
        }
    }
}
