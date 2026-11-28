using System;
using UnityEngine;

namespace Panels
{
    public class ReportingPositionSetter : PositionSetter
    {
        public event Action PositionChanged;
        
        public override void SetPosition(Vector3 position)
        {
            base.SetPosition(position);
            PositionChanged?.Invoke();
        }
    }
}
