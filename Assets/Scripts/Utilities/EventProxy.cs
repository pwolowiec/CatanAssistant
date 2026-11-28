using System;

namespace Utilities
{
    public class EventProxy
    {
        private event Action TheEvent;

        public void Invoke()
        {
            TheEvent?.Invoke();
        }
        
        public static EventProxy operator +(EventProxy proxy, Action action)
        {
            if(proxy == null)
                proxy = new EventProxy();
            
            proxy.TheEvent += action;
            return proxy;
        }

        public static EventProxy operator -(EventProxy proxy, Action action)
        {
            if(proxy == null)
                proxy = new EventProxy();
            
            proxy.TheEvent -= action;
            return proxy;
        }
    }
    
    public class EventProxy<T>
    {
        private event Action<T> TheEvent;

        public void Invoke(T t)
        {
            TheEvent?.Invoke(t);
        }
        
        public static EventProxy<T> operator +(EventProxy<T> proxy, Action<T> action)
        {
            if(proxy == null)
                proxy = new EventProxy<T>();
            
            proxy.TheEvent += action;
            return proxy;
        }

        public static EventProxy<T> operator -(EventProxy<T> proxy, Action<T> action)
        {
            if(proxy == null)
                proxy = new EventProxy<T>();
            
            proxy.TheEvent -= action;
            return proxy;
        }
    }
}
