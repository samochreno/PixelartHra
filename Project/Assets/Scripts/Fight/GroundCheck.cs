using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [SerializeField] private FightPlayerController fightPlayerController;
    [SerializeField] private BoxCollider2D bodyHitbox;
    private BoxCollider2D groundCheck;
    private float sizeX;

    private void Awake()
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

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Ground")
        {
            fightPlayerController.Landed();
        } 
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "Ground")
        {
            fightPlayerController.grounded = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Ground")
        {
            fightPlayerController.grounded = false;
        }
    }
}
