using System;

namespace Utilities
{
    public class Counter
    {
        public event Action<int> ValueChangedTo;
        public event Action<int, int> ValueChangedFromTo;
        
        private int _value;
        public int Value
        {
            get { return _value; }
            private set
            {
                if(_value == value)
                    return;

                ValueChangedTo?.Invoke(value);
                ValueChangedFromTo?.Invoke(_value, value);

                _value = value;
            }
        }
        
        public Counter() {}
//        private Counter(int v)
//        {
//            Value = v;
//        }
        
        public static Counter operator+(Counter counter, int v)
        {
            counter.Value += v;
            return counter;
        }
        
        public static Counter operator-(Counter counter, int v)
        {
            return counter + -v;
        }
        
        public static Counter operator++(Counter counter)
        {
            return counter + 1;
        }

        public static Counter operator--(Counter counter)
        {
            return counter - 1;
        }

//        public static implicit operator Counter(int v)
//        {
//            return new Counter(v);
//        }

        public void Reset()
        {
            Value = 0;
        }
    }
}
