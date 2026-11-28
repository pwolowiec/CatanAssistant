using UnityEngine;

namespace Utilities
{
    // TODO: rework this to be like PlayerInfo
    public class NameValueFinder : MonoBehaviour 
    {
        public int GetValue()
        {
            var l = gameObject.name.IndexOf('(') + 1;
            var r = gameObject.name.IndexOf(')');
            return int.Parse(gameObject.name.Substring(l, r - l));
        }
    }
}
