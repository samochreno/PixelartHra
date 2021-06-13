using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Events;

public class ActivatorStorage : MonoBehaviour
{
    [System.Serializable]
    public class ActivatorEvent
    {
        public string eventName;
        public bool hasHappened;
        public Collider2D activator;
        public UnityEvent eventToActivate;
    }

    public ActivatorEvent[] activatorEvents;

    public void ActivateEvent(Collider2D inputHitbox)
    {
        foreach(ActivatorEvent activatorEvent in activatorEvents)
        {
            if(activatorEvent.activator == inputHitbox)
            {
                activatorEvent.hasHappened = true;
                activatorEvent.activator.enabled = false;
                activatorEvent.eventToActivate.Invoke();
            }
        }
    }

    public void Save()
    {
        foreach(ActivatorEvent activatorEvent in activatorEvents)
        {
            if(activatorEvent.hasHappened == true) PlayerPrefs.SetInt("Event" + activatorEvent.eventName, 1);
            else PlayerPrefs.SetInt("Event" + activatorEvent.eventName, 0);
        }
    }

    public void Load()
    {
        foreach(ActivatorEvent activatorEvent in activatorEvents)
        {
            if(PlayerPrefs.GetInt("Event" + activatorEvent.eventName) == 1)
            {
                activatorEvent.hasHappened = true;
                activatorEvent.activator.enabled = false;
            }
            else
            {
                activatorEvent.hasHappened = false;
                activatorEvent.activator.enabled = true;
            }
        }
    }

    public void Reset()
    {
        foreach(ActivatorEvent activatorEvent in activatorEvents)
        {
            PlayerPrefs.SetInt("Event" + activatorEvent.eventName, 0);
        }
    }
}
