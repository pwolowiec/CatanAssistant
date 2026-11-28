using UnityEngine;
using Utilities;

namespace Panels
{
    public class SidePanelArrowRotator : MonoBehaviour
    {
        public Progressor PositiveProgressor;
        public Progressor NegativeProgressor;
        public Transform TheArrow;

        private Quaternion _positiveRotation;
        private Quaternion _negativeRotation;

        private void Start()
        {
            _positiveRotation = TheArrow.rotation;
            _negativeRotation = Quaternion.Euler(_positiveRotation.eulerAngles + Vector3.forward * 180);

            PositiveProgressor.ValueChanged += MakePositiveRotation;
            NegativeProgressor.ValueChanged += MakeNegativeRotation;
        }

        private void MakePositiveRotation(float x)
        {
            TheArrow.rotation = Quaternion.Lerp(_positiveRotation, _negativeRotation, x);
        }
        
        private void MakeNegativeRotation(float x)
        {
            TheArrow.rotation = Quaternion.Lerp(_negativeRotation, _positiveRotation, x);
        }
    }
}
