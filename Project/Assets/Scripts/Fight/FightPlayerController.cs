using UnityEngine;

public class FightPlayerController : MonoBehaviour
{
	[SerializeField] float JumpForce = 400f;
	[Range(0, 1)] [SerializeField] float CrouchSpeed = .5f;
	float MovementSmoothing = 0f;
	[SerializeField] bool AirControl = false;
	[SerializeField] Collider2D CrouchDisableCollider;
	[SerializeField] bool Grounded; 
	Rigidbody2D Rigidbody2D;
	bool FacingRight = true;
	Vector3 velocity = Vector3.zero;
	[SerializeField] Animator anim;

	void Awake()
	{
		Rigidbody2D = GetComponent<Rigidbody2D>();
	}

	void OnTriggerEnter2D(Collider2D other)
	{
        if(other.gameObject.tag == "Ground" || other.gameObject.tag == "Enemy")
        {
			Grounded = true;
        }
	}

	void OnTriggerStay2D(Collider2D other)
	{
        if(other.gameObject.tag == "Ground" || other.gameObject.tag == "Enemy")
        {
			Grounded = true;
        }
	}

	void OnTriggerExit2D(Collider2D other)
	{
        if(other.gameObject.tag == "Ground" || other.gameObject.tag == "Enemy")
        {
			Grounded = false;
        }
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
			
			if(swing == true)
				anim.SetBool("Swinging", true);
			else if(swing == false)
				anim.SetBool("Swinging", false);
		}
		if (Grounded)
		{
			if (crouch)
			{
				move *= CrouchSpeed;
				if (CrouchDisableCollider != null)
					CrouchDisableCollider.enabled = false;
			} else
			{
				if (CrouchDisableCollider != null)
					CrouchDisableCollider.enabled = true;
					if(swing == true)
						anim.SetBool("Swinging", true);
					else if(swing == false)
						anim.SetBool("Swinging", false);
			}
		}
		if (Grounded && jump)
		{
			Grounded = false;
			Rigidbody2D.AddForce(new Vector2(0f, JumpForce));
		}
	}


	void Flip()
	{
		FacingRight = !FacingRight;

		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;
	}
}
