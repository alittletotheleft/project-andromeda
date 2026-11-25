using System.Collections.Generic;
using UnityEngine;

public abstract class TwoParamEvent<T,U> : ScriptableObject
{   
    private List<TwoParamEventListener<T,U>> _listeners = new List<TwoParamEventListener<T,U>>();
    
    public void Invoke(T param1, U param2)
    {
        for (int i = 0; i < _listeners.Count; i++)
        {
            _listeners[i].OnEventInvoked(param1, param2);
        }
    }

    public void Subscribe(TwoParamEventListener<T,U> listener)
    {
        _listeners.Add(listener);
    }

    public void Unsubscribe(TwoParamEventListener<T,U> listener)
    {
        _listeners.Remove(listener);
    }
}