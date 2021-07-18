using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGroundCheck : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private BoxCollider2D bodyHitbox;
    private BoxCollider2D groundCheck;
    private float sizeX;

    private void Awake()
    {
        enemy = transform.parent.GetComponent<Enemy>();
        groundCheck = GetComponent<BoxCollider2D>();

		if(bodyHitbox.offset.y > 0)
		{
			groundCheck.offset = new Vector2(bodyHitbox.offset.x, (bodyHitbox.size.y / 2 + bodyHitbox.offset.y) * -1);
		}
		else if(bodyHitbox.offset.y < 0)
		{
			groundCheck.offset = new Vector2(bodyHitbox.offset.x, (bodyHitbox.size.y / 2 - bodyHitbox.offset.y) * -1);
		}
		else if(bodyHitbox.offset.y == 0)
		{
			groundCheck.offset = new Vector2(bodyHitbox.offset.x, (bodyHitbox.size.y / 2) * -1);
		}

        groundCheck.size = new Vector2(bodyHitbox.size.x - 0.0f, 0.003f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Ground")
        {
            enemy.Landed();
        } 
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "Ground")
        {
            enemy.grounded = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Ground")
        {
            enemy.grounded = false;
        }
    }
}
