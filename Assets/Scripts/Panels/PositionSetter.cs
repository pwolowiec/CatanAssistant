using UnityEngine;

namespace Panels
{
    public class PositionSetter : MonoBehaviour
    {
        public virtual void SetPosition(Vector3 position)
        {
            transform.position = position;
        }
    }
}
