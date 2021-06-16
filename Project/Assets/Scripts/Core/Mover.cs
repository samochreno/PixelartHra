using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mover : MonoBehaviour 
{
    public Transform[] points;
    [SerializeField] private Transform target;
    [SerializeField] private float speed;
    private Vector3 dirNormalized;
 
    private void Start() 
    {
        dirNormalized = (target.position - transform.position).normalized;
    }
 
    private void Update() 
    {
        if(Vector3.Distance(target.position, transform.position) <= 1) 
        {
            enabled = false;
        } 
        else 
        {
            transform.position = transform.position + dirNormalized * speed * Time.deltaTime;
        }
    }
}
