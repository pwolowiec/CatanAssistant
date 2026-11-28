using UnityEngine;

namespace Utilities
{
    public class ParentPrefabInstiantiator : MonoBehaviour
    {
        public GameObject ThePrefab;

        private void Awake()
        {
            var newObject = Instantiate(ThePrefab, transform.position, transform.rotation, transform.parent);
            transform.SetParent(newObject.transform);
            transform.SetSiblingIndex(0);
            
            Destroy(this);
        }
        
         // TODO: Something to do with rect size
    }
}
