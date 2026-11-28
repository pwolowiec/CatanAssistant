using System;
using UnityEngine;
using Utilities;

namespace Panels
{
    public abstract class PositionAdjuster : MonoBehaviour
    {
        public Transform Position0Marker;
        public Transform Position1Marker;

        public MotionCurve TheMotionCurve;
        public PositionSetter ThePositionSetter;
        private Func<float, float> _motionCurveFunc;

        protected void AdjustPosition(float x)
        {
            ThePositionSetter.SetPosition(
                Vector3.Lerp(
                    Position0Marker.position,
                    Position1Marker.position,
                    _motionCurveFunc(Mathf.Clamp01(x))));
        }

        private void Awake()
        {
            _motionCurveFunc = MotionCurves.MotionCurveToFunc[TheMotionCurve];
        }
    }
}
