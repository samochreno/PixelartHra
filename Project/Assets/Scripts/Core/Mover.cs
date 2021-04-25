using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mover : MonoBehaviour 
{
    public Transform[] points;
    [SerializeField] Transform target;
    [SerializeField] float speed;
    Vector3 dirNormalized;
 
    void Start() 
    {
        dirNormalized = (target.position - transform.position).normalized;
    }
 
    void Update() 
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
