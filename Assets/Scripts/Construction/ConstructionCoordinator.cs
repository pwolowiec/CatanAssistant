using System;
using UnityEngine;

namespace Construction
{
    public class ConstructionCoordinator : MonoBehaviour
    {
        public event Action NewConstructionCompleted;

        public void MarkNewConstructionCompleted()
        {
            NewConstructionCompleted?.Invoke();
        }
    }
}