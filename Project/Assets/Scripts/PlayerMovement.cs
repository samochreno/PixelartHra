using System.Collections;
using System.Collections.Generic;
using UnityEngine;
 
public class PlayerMovement : MonoBehaviour // Iba movement a animacia
{
    Rigidbody2D body;
    private Animator animator;
    Vector2 movement;
    private float speed;
    private Vector2 movementDirection;
    
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        animator = gameObject.GetComponent<Animator>();
        speed = 4.5f;
    }
    void Update()
    {
        movementDirection = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        animator.SetFloat("AnimSpeed", body.velocity.sqrMagnitude);
    }
    private void FixedUpdate()
    {
        body.velocity = movementDirection * speed;

        if (movementDirection != Vector2.zero)
        {
           animator.SetFloat("Horizontal", body.velocity.x);
           animator.SetFloat("Vertical", body.velocity.y);
           animator.SetBool("moving", true);
        }
        else
        {
            animator.SetBool("moving", false);
        }
    }
}