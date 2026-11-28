using System;
using UnityEngine;

namespace Panels
{
    public class PanelOffsetAdjuster : MonoBehaviour
    {
        public ReportingPositionSetter PositionSetter;
        public Transform AnchoredTransform;

        private float AnchoredX => AnchoredTransform.position.x / AnchoredTransform.lossyScale.x;
        private float AnchoredY => AnchoredTransform.position.y / AnchoredTransform.lossyScale.y;

        public enum HorizontalAdjustmentType { DoNotAdjust, AdjustLeft, AdjustRight }
        public HorizontalAdjustmentType HorizontalAdjustment;
        public bool ShouldKeepWidth;
        
        public enum VerticalAdjustmentType { DoNotAdjust, AdjustBottom, AdjustTop }
        public VerticalAdjustmentType VerticalAdjustment;
        public bool ShouldKeepHeight;
        
        private RectTransform _rect;
        private float _width;
        private float _height;
        
        private void Start()
        {
            _rect = GetComponent<RectTransform>();
            _width =  _rect.offsetMax.x - _rect.offsetMin.x;
            _height = _rect.offsetMax.y - _rect.offsetMin.y;

            PositionSetter.PositionChanged += AdjustOffset;
        }

        private void AdjustOffset()
        {
            AdjustHorizontalOffset();
            AdjustVerticalOffset();
        }

        private void AdjustHorizontalOffset()
        {
            switch (HorizontalAdjustment)
            {
                case HorizontalAdjustmentType.AdjustLeft:
                    _rect.offsetMin = new Vector2(AnchoredX, _rect.offsetMin.y);
                    if(ShouldKeepWidth)
                        _rect.offsetMax = new Vector2(AnchoredX + _width, _rect.offsetMax.y);
                    break;
                case HorizontalAdjustmentType.AdjustRight:
                    _rect.offsetMax = new Vector2(AnchoredX, _rect.offsetMax.y);
                    if(ShouldKeepWidth)
                        _rect.offsetMin = new Vector2(AnchoredX - _width, _rect.offsetMin.y);
                    break;
                case HorizontalAdjustmentType.DoNotAdjust:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void AdjustVerticalOffset()
        {
            switch (VerticalAdjustment)
            {
                case VerticalAdjustmentType.AdjustBottom:
                    _rect.offsetMin = new Vector2(_rect.offsetMin.x, AnchoredY);
                    if(ShouldKeepHeight)
                        _rect.offsetMax = new Vector2(_rect.offsetMax.x, AnchoredY + _height);
                    break;
                case VerticalAdjustmentType.AdjustTop:
                    _rect.offsetMax = new Vector2(_rect.offsetMax.x, AnchoredY);
                    if(ShouldKeepHeight)
                        _rect.offsetMin = new Vector2(_rect.offsetMin.x, AnchoredY - _height);
                    break;
                case VerticalAdjustmentType.DoNotAdjust:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
