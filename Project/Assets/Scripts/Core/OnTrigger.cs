using UnityEngine;
using UnityEngine.Events;

public class OnTrigger : MonoBehaviour
{
    [SerializeField] private string tagString;
    [SerializeField] private UnityEvent onTriggerEnter;
    [SerializeField] private UnityEvent onTriggerStay;
    [SerializeField] private UnityEvent onTriggerExit;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag(tagString))
        {
            if(onTriggerEnter != null) onTriggerEnter.Invoke();
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.CompareTag(tagString))
        {
            if(onTriggerStay != null) onTriggerStay.Invoke();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.CompareTag(tagString)) 
        {
            if(onTriggerExit != null) onTriggerExit.Invoke();
        }
    }
}
