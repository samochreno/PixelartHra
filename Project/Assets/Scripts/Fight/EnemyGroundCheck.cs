using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGroundCheck : MonoBehaviour
{
    [SerializeField] Enemy enemy;
    [SerializeField] BoxCollider2D bodyHitbox;
    BoxCollider2D groundCheck;
    float sizeX;

    void Awake()
    {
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

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Ground")
        {
            enemy.Landed();
        } 
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "Ground")
        {
            enemy.grounded = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Ground")
        {
            enemy.grounded = false;
        }
    }
}
