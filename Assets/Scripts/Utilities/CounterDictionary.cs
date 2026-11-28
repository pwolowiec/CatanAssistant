using System.Collections.Generic;

namespace Utilities
{
    public class CounterDictionary<T>
    {
        private readonly Dictionary<T, Counter> _dictionary = new Dictionary<T, Counter>();

        public Counter this[T key]
        {
            get
            {
                if(!_dictionary.ContainsKey(key))
                    _dictionary.Add(key, new Counter());
                return _dictionary[key];
            }
            set
            {
                _dictionary[key] = value;
            }
        }

        public void ResetAll()
        {
            foreach (var counter in _dictionary.Values)
                counter.Reset();
        }
    }
}
