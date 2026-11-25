using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Void Event", menuName = "ScriptableObjects/Events/Void Event")]
public class VoidEvent : ScriptableObject
{
    private List<VoidEventListener> _listeners = new List<VoidEventListener>();
    
    public void Invoke()
    {
        for (int i = 0; i < _listeners.Count; i++)
        {
            _listeners[i].OnEventInvoked();
        }
    }

    public void Subscribe(VoidEventListener listener)
    {
        _listeners.Add(listener);
    }

    public void Unsubscribe(VoidEventListener listener)
    {
        _listeners.Remove(listener);
    }
}
