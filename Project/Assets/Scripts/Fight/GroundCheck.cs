using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [SerializeField] FightPlayerController fightPlayerController;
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

        groundCheck.size = new Vector2(bodyHitbox.size.x - 0.035f, 0.005f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Ground" || other.gameObject.tag == "Enemy")
        {
            fightPlayerController.Grounded = true;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "Ground" || other.gameObject.tag == "Enemy")
        {
            fightPlayerController.Grounded = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Ground" || other.gameObject.tag == "Enemy")
        {
            fightPlayerController.Grounded = false;
        }
    }
}
