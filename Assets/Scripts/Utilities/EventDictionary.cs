using System.Collections.Generic;

namespace Utilities
{
    public class EventDictionary<T>
    {
        private readonly Dictionary<T, EventProxy> _dictionary = new Dictionary<T, EventProxy>();

        public EventProxy this[T key]
        {
            get
            {
                return _dictionary.ContainsKey(key) ? _dictionary[key] : null;
            }
            set
            {
                if(!_dictionary.ContainsKey(key))
                    _dictionary.Add(key, new EventProxy());
                _dictionary[key] = value;
            }
        }
    }
    
    public class EventDictionary<T1, T2>
    {
        private readonly Dictionary<T1, EventProxy<T2>> _dictionary = new Dictionary<T1, EventProxy<T2>>();

        public EventProxy<T2> this[T1 key]
        {
            get
            {
                return _dictionary.ContainsKey(key) ? _dictionary[key] : null;
            }
            set
            {
                if(!_dictionary.ContainsKey(key))
                    _dictionary.Add(key, new EventProxy<T2>());
                _dictionary[key] = value;
            }
        }
    }
}
