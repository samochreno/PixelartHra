using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [SerializeField] private BoxCollider2D bodyHitbox;
    private BoxCollider2D groundCheck;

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
}
