using System.Collections.Generic;
using UnityEngine;
using Utilities;

namespace Panels
{
    public class CascadingPositionAdjusterCoordinator : MonoBehaviour
    {
        public Progressor TheProgressor;
        public List<SimplePositionAdjuster> Adjusters;

        private int _count;
        private readonly List<float> _startMoments = new List<float>();
        private readonly List<float> _timeSlotSizes = new List<float>();
        
        private void Start()
        {
            TheProgressor.ValueChanged += AdjustPositions;

            for (var i = 0; i < Adjusters.Count; i++)
            {
                float j = Adjusters.Count - (i + 1);
                _startMoments.Add(j / Adjusters.Count);
                _timeSlotSizes.Add(1.0f / Adjusters.Count);
            }
        }

        private void AdjustPositions(float x)
        {
            for (var i = 0; i < Adjusters.Count; i++)
                if(Adjusters[i] != null)
                    Adjusters[i].AdjustPosition((x - _startMoments[i]) / _timeSlotSizes[i]);
        }
    }
}
