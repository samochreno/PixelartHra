using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class FightPlayerController : MonoBehaviour
{
	public int damage = 1;
	[SerializeField] float multipleOf;
	[SerializeField] GameManager gameManager;
	[SerializeField] float shakeIntensity = 1f, shakeTime = 0.05f, hitFlashDuration = 0.075f;
	[SerializeField] AudioManager audioManager;
	[SerializeField] float jumpForce;
	[SerializeField] bool airControl;
	[SerializeField] Collider2D crouchDisableCollider;
	public bool grounded, wall;
	Rigidbody2D body;
	[SerializeField] bool FacingRight = true, jump, crouch, isMovement, leftPunch, rightPunch, crouching, punchInProgress;
	[SerializeField] public Animator anim;
	[SerializeField] BoxCollider2D bodyHitbox;
	float horizontalMove, move;
	[SerializeField] float runSpeed = 11f;
	[SerializeField] Transform attackPoint;
	[SerializeField] float attackRange = 0.5f;
	[SerializeField] LayerMask enemyLayers;
	[SerializeField] HealthBar enemyHealthBar;
	float newPosX, newPosY;

	void Awake()
	{
		body = GetComponent<Rigidbody2D>();
	}

	void Update() 
	{
		if(isMovement == true)
		{
			if(crouch == false)horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed;
			else horizontalMove = 0f;
		}

		PixelSnap();
	}

	void FixedUpdate()
	{
		if(isMovement == true)
		{
			crouch = Input.GetButton("Crouch");
			jump = Input.GetButton("Jump");
			leftPunch = Input.GetKey(KeyCode.J);
			rightPunch = Input.GetKey(KeyCode.K);
			move = horizontalMove * Time.fixedDeltaTime;
		}

		Move();

		PixelSnap();
	}

    void PixelSnap() // multipleOf = 1 / PPU
    {
        newPosX = Mathf.Round(transform.position.x / Global.pixelSnap) * Global.pixelSnap;
        newPosY = Mathf.Round(transform.position.y / Global.pixelSnap) * Global.pixelSnap;

        transform.position = (new Vector2(newPosX, newPosY));
    }

	public void Move()
	{
		if(grounded == true || airControl == true)
		{
			if(FacingRight == true && wall == false) anim.SetFloat("AnimSpeed", body.velocity.x);
			else if(FacingRight == false && wall == false) anim.SetFloat("AnimSpeed", body.velocity.x * -1);
			else anim.SetFloat("AnimSpeed", 0);

			body.velocity = new Vector2(move * 10f, body.velocity.y);

			if(move > 0 && !FacingRight) Flip();
			else if(move < 0 && FacingRight) Flip();
		}

		if(grounded == true)
		{
			anim.SetBool("Grounded", true);

			if(crouch == true)
			{
				if(crouchDisableCollider != null)
				{
					crouchDisableCollider.enabled = false;
					crouching = true;
					anim.SetBool("Crouching", true);
				}
			} 
			else
			{
				if (crouchDisableCollider != null)
				{
					crouchDisableCollider.enabled = true;
					crouching = false;
					anim.SetBool("Crouching", false);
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
			anim.SetBool("Grounded", false);
		}
		
		if(grounded == true)
		{
			if(crouching == false && punchInProgress == false)
			{
				if(leftPunch == true) LPunch();

				if(rightPunch == true) RPunch();
			}
		}
	}

	void Flip()
	{
		FacingRight = !FacingRight;

		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;
	}

	public void ResetDirection()
	{
		transform.localScale = new Vector3(1, 1, 1);
		FacingRight = true;
	}

	public void StartMovement()
	{
		isMovement = true;
		isMovement = true;
	}
	
	public void StopMovement()
	{
		isMovement = false;
		jump = false;
		crouch = false;
		horizontalMove = 0f;
		move = 0f;
		leftPunch = false;
		rightPunch = false;
	}

	#region Punches
	void LPunch()
	{
		StartCoroutine(CoLPunch());
		StopMovement();
		punchInProgress = true;
		anim.SetTrigger("LPunch");
		StartCoroutine(CoAttack());
	}

	IEnumerator CoLPunch()
	{
		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		StartMovement();
	}

	void RPunch()
	{
		StartCoroutine(CoRPunch());
		StopMovement();
		punchInProgress = true;
		anim.SetTrigger("RPunch");
		StartCoroutine(CoAttack());
	}

	IEnumerator CoRPunch()
	{
		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		StartMovement();
	}

	IEnumerator CoAttack()
	{
		yield return new WaitForSeconds(0.1f);
		Attack();
	}

	void Attack()
	{
		Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

		foreach(Collider2D enemy in hitEnemies)
		{
			enemy.gameObject.GetComponent<Enemy>().TakeDamage(gameManager, damage, shakeIntensity, shakeTime, hitFlashDuration,enemyHealthBar, audioManager);
		}
	}

	public void ResetEnemyHealthBar()
	{
		enemyHealthBar.SetHealth(1, 1);
	}

	void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(attackPoint.position, attackRange);
	}
	#endregion
}