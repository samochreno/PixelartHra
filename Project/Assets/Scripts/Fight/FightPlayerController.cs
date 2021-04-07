using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class FightPlayerController : MonoBehaviour
{
	[SerializeField] float JumpForce = 400f;
	float MovementSmoothing = 0f;
	[SerializeField] bool AirControl = false;
	[SerializeField] Collider2D CrouchDisableCollider;
	public bool Grounded;
	Rigidbody2D Rigidbody2D;
	bool FacingRight = true;
	Vector3 velocity = Vector3.zero;
	[SerializeField] Animator anim;
	[SerializeField] FightPlayerMovement fightPlayerMovement;
	[SerializeField] Transform groundCheck;
	[SerializeField] BoxCollider2D bodyHitbox;

	void Awake()
	{
		Rigidbody2D = GetComponent<Rigidbody2D>();
	}

	public void Move(float move, bool crouch, bool jump, bool swing)
	{
		if (Grounded || AirControl)
		{
			Vector3 targetVelocity = new Vector2(move * 10f, Rigidbody2D.velocity.y);
			Rigidbody2D.velocity = Vector3.SmoothDamp(Rigidbody2D.velocity, targetVelocity, ref velocity, MovementSmoothing);
			if (move > 0 && !FacingRight)
			{
				Flip();
			}
			else if (move < 0 && FacingRight)
			{
				Flip();
			}
		}

		if (Grounded)
		{
			if (crouch)
			{
				if (CrouchDisableCollider != null)
					CrouchDisableCollider.enabled = false;
					CrouchingOn();
			} else
			{
				if (CrouchDisableCollider != null)
					CrouchDisableCollider.enabled = true;
					CrouchingOff();
			}
		}
		if (Grounded && jump)
		{
			Grounded = false;
			Rigidbody2D.AddForce(new Vector2(0f, JumpForce));
		}
	}

	public void Animate(float move, bool crouch, bool jump, bool swing)
	{
		if (Grounded)
		{	
			JumpingOff();
			FallingOff();

			if(swing == true)
			{
				SwingingOn();
				StartCoroutine(SwingOff());
				fightPlayerMovement.StopMovement();
				StartCoroutine(StartMovement());
			}
			else if(swing == false)
			{
				SwingingOff();
			}

			if(move == 0)
			{
				MovingOff();
			}
			else if(move > 0 || move < 0)
			{
				MovingOn();
			}
		}

		if (AirControl)
		{
			if(swing == true)
			{
				SwingingOn();
			}
			else if(swing == false)
			{
				SwingingOff();
			}
		}

		if (Grounded && jump)
		{
			JumpingOn();
		}

		if (Grounded == false)
		{
			FallingOn();
		}
	}

	void Flip()
	{
		FacingRight = !FacingRight;

		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;
	}

	void MovingOn()
	{

	}

	void MovingOff()
	{

	}

	void CrouchingOn()
	{
		fightPlayerMovement.crouching = true;
	}

	void CrouchingOff()
	{

	}

	void SwingingOn()
	{

	}

	void SwingingOff()
	{

	}

	void JumpingOn()
	{
	}

	void JumpingOff()
	{
	}

	void FallingOn()
	{
	}

	void FallingOff()
	{
	}

	IEnumerator StartMovement()
	{
		yield return new WaitForSeconds(0.5f);
		fightPlayerMovement.StartMovement();
	}

	IEnumerator SwingOff()
	{
		yield return new WaitForSeconds(0.1f);
		SwingingOff();
		fightPlayerMovement.swing = false;
	}
}
