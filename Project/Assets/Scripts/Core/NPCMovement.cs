using System.Collections;
using System.Collections.Generic;
using UnityEngine;
 
public class NPCMovement : MonoBehaviour // Iba movement a animacia 
{
    Rigidbody2D body;
    private Animator animator;
    Vector2 movement;
    private float speed, directionX, directionY;
    private Vector2 direction, movementDirection;
    public GameObject player;
    private PlayerController movementscript;
    private Rigidbody2D mainbody;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        animator = gameObject.GetComponent<Animator>();
        speed = 4.5f;
        movementscript = player.GetComponent<PlayerController>();
        mainbody = player.GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        movementDirection = new Vector2(directionX, directionY);
        animator.SetFloat("AnimSpeed", body.velocity.sqrMagnitude);
        direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }
    private void FixedUpdate()
    {
        body.velocity = movementDirection * speed;

        if (movementDirection != Vector2.zero)
        {
           animator.SetFloat("Horizontal", body.velocity.x);
           animator.SetFloat("Vertical", body.velocity.y);
        }
    }

    // Pohyb do prava
    public void MoveRight()
    {
        movementscript.enabled = false;
        StartCoroutine(MoveRightCor());
        directionX = 1f;
    }
    IEnumerator MoveRightCor()
    {
        yield return new WaitForSeconds(1f);
        movementscript.enabled = true;
        directionX = 0f;
    }
}