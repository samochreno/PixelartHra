using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class FightPlayerController : MonoBehaviour
{
	[SerializeField] float jumpForce = 400f;
	[SerializeField] bool airControl = false;
	[SerializeField] Collider2D crouchDisableCollider;
	public bool grounded;
	Rigidbody2D body;
	bool FacingRight = true;
	[SerializeField] Animator anim;
	[SerializeField] FightPlayerMovement fightPlayerMovement;
	[SerializeField] BoxCollider2D bodyHitbox;
	public bool wall;

	void Awake()
	{
		body = GetComponent<Rigidbody2D>();
	}

	public void Move(float move, bool crouch, bool jump, bool swing)
	{
		if(grounded == true || airControl == true)
		{
			body.velocity = new Vector2(move * 10f, body.velocity.y);
			if(move > 0 && !FacingRight)
			{
				Flip();
			}
			else if(move < 0 && FacingRight)
			{
				Flip();
			}
		}

		if(grounded == true)
		{
			if(FacingRight == true && wall == false) anim.SetFloat("AnimSpeed", body.velocity.x);
			else if(FacingRight == false && wall == false) anim.SetFloat("AnimSpeed", body.velocity.x * -1);
			else anim.SetFloat("AnimSpeed", 0);

			anim.SetBool("Grounded", true);

			if(crouch == true)
			{
				if(crouchDisableCollider != null)
				{
					crouchDisableCollider.enabled = false;
				}
			} 
			else
			{
				if (crouchDisableCollider != null)
				{
					crouchDisableCollider.enabled = true;
				}
			}
		}

		if(grounded == true && jump == true)
		{
			grounded = false;
			body.AddForce(new Vector2(0f, jumpForce));
			anim.SetTrigger("Jump");
		}

		if(grounded == false)
		{
			anim.SetFloat("AnimSpeed", 0);
			anim.SetBool("Grounded", false);
		}
	}

	void Flip()
	{
		FacingRight = !FacingRight;

		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;
	}

	IEnumerator StartMovement()
	{
		yield return new WaitForSeconds(0.5f);
		fightPlayerMovement.StartMovement();
	}

	public void ResetDirection()
	{
		transform.localScale = new Vector3(1, 1, 1);
		FacingRight = true;
	}
}
