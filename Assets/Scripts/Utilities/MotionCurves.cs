using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utilities
{
    public enum MotionCurve
    {
        StandardCurve,
        DecelerationCurve,
        AccelerationCurve,
        SharpCurve
    }

    public static class MotionCurves
    {
        private const float Precision = 1000;

        public static readonly Dictionary<MotionCurve, Func<float, float>> MotionCurveToFunc =
            new Dictionary<MotionCurve, Func<float, float>>
            {
                [MotionCurve.StandardCurve] = GetNormalizedCubicBezierFunc(0.4f, 0.2f),
                [MotionCurve.DecelerationCurve] = GetNormalizedCubicBezierFunc(0.0f, 0.2f),
                [MotionCurve.AccelerationCurve] = GetNormalizedCubicBezierFunc(0.4f, 1.0f),
                [MotionCurve.SharpCurve] = GetNormalizedCubicBezierFunc(0.4f, 0.6f)
            };

        private static Func<float, float> GetNormalizedCubicBezierFunc(float x1, float x2)
        {
            return GetCubicBezierFunc(Vector2.zero, new Vector2(x1, 0f), new Vector2(x2, 1f), Vector2.one);
        }
        
        private static Func<float, float> GetCubicBezierFunc(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
        {
            var xList = new List<float>();
            var yList = new List<float>();
            for (var i = 0; i <= Precision; i++)
            {
                var t = i / Precision;
                var p = GetCubicBezierPoint(t, p0, p1, p2, p3);
                xList.Add(p.x);
                yList.Add(p.y);
            }

            return x => yList[xList.FindIndex(x0 => x0 >= x)];
        }

        private static Vector2 GetCubicBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
        {
            var u = 1 - t;
            return
                p0 * u * u * u +
                p1 * u * u * t * 3 +
                p2 * u * t * t * 3 +
                p3 * t * t * t;
        }
    }
}