using UnityEngine;

namespace Areas
{
    // Its purpose of this class is to help others find the proper transform
    public class Plot : MonoBehaviour
    {
        public static implicit operator Transform(Plot p)
        {
            return p.transform;
        }
    }
}
