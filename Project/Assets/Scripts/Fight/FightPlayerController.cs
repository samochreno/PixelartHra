using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FightPlayerController : MonoBehaviour
{
	#region Variables
	[SerializeField] int currentHP, maxHP, damage;
	[SerializeField] float shakeIntensity = 1f, shakeTime = 0.05f, hitFlashDuration = 0.075f;
	[SerializeField] float jumpForce;
	[SerializeField] bool airControl;
	public bool grounded;
	Rigidbody2D body;
	[SerializeField] bool facingRight = true, jump, block, isMovement, punch, kick, blocking, punchInProgress;
	[SerializeField] public Animator anim;
	float horizontalMove, move;
	[SerializeField] float runSpeed = 11f;
	public Transform lPunchAttackPoint, rPunchAttackPoint, lKickAttackPoint, rKickAttackPoint, 
	jumpLPunchAttackPoint, jumpRPunchAttackPoint;
	[SerializeField] float attackRange = 0.5f;
	[SerializeField] LayerMask enemyLayers;
	int punchInt, kickInt;
	[SerializeField] BoxCollider2D fullHitbox;
	SimpleFlash flashEffect;


	void Awake()
	{
		Global.fightPlayer = gameObject;
		body = GetComponent<Rigidbody2D>();
		Global.fightPlayerController = this;
		flashEffect = GetComponent<SimpleFlash>();
	}
	
	void Start()
	{
		RefreshHealthBar();
	}

	void Update() 
	{
		RefreshInput();
		PixelSnap();
	}

	void FixedUpdate()
	{
		Move();
		PixelSnap();
	}
	#endregion

	#region Movement
	void RefreshInput()
	{
		if(isMovement == true)
		{
			block = Input.GetButton("Block");
			jump = Input.GetButton("Jump");
			punch = Input.GetButtonDown("Attack1");
			kick = Input.GetButtonDown("Attack2");
			move = horizontalMove * Time.fixedDeltaTime;

			if(block == false) horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed;
			else horizontalMove = 0f;
		}
	}

    float newPosX, newPosY;

    void PixelSnap()
    {
        newPosX = Mathf.Round(transform.position.x / Global.pixelSnap) * Global.pixelSnap;
        newPosY = Mathf.Round(transform.position.y / Global.pixelSnap) * Global.pixelSnap;

        transform.position = (new Vector2(newPosX, newPosY));
    }

	public void Move()
	{
		if(grounded == true || airControl == true)
		{
			if(facingRight == true) anim.SetFloat("AnimSpeed", body.velocity.x);
			else if(facingRight == false) anim.SetFloat("AnimSpeed", body.velocity.x * -1);
			else anim.SetFloat("AnimSpeed", 0);

			body.velocity = new Vector2(move * 10f, body.velocity.y);

			if(move > 0 && !facingRight) Flip();
			else if(move < 0 && facingRight) Flip();
		}

		if(grounded == true)
		{
			anim.SetBool("Grounded", true);

			if(block == true)
			{
				blocking = true;
				anim.SetBool("Blocking", true);
			}
			else
			{
				blocking = false;
				anim.SetBool("Blocking", false);
			}
		}

		if(grounded == true && jump == true)
		{
			Jump();
		}

		if(grounded == false)
		{
			anim.SetBool("Grounded", false);
			
			if(blocking == false && punchInProgress == false)
			{
				if(punch == true && punchInt % 2 == 0) JumpLPunch();
				else if(punch == true && punchInt % 2 == 1) JumpRPunch();
				else if(kick == true && kickInt % 2 == 0) JumpLKick();
				else if(kick == true && kickInt % 2 == 1) JumpRKick();
			}
		}
		
		if(grounded == true)
		{
			if(blocking == false && punchInProgress == false)
			{
				if(punch == true && punchInt % 2 == 0) LPunch();
				else if(punch == true && punchInt % 2 == 1) RPunch();
				else if(kick == true && kickInt % 2 == 0) LKick();
				else if(kick == true && kickInt % 2 == 1) RKick();
			}
		}
	}

	public void Landed()
	{
		if(punchInProgress == true)
		{
			move = 0;
		}
	}

	void Flip()
	{
		facingRight = !facingRight;

		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;
	}

	public void ResetDirection()
	{
		transform.localScale = new Vector3(1, 1, 1);
		facingRight = true;
	}

	public void StartMovement()
	{
		isMovement = true;
		airControl = true;
	}
	
	public void StopMovement()
	{
		isMovement = false;
		jump = false;
		block = false;
		horizontalMove = 0f;
		move = 0f;
		kick = false;
		punch = false;
		airControl = false;
	}

	void PauseAirMovement()
	{
		isMovement = false;
		airControl = false;
		jump = false;
		block = false;
		kick = false;
		punch = false;
	}

	void Jump()
	{
		grounded = false;
		body.AddForce(new Vector2(0f, jumpForce * 100));
		anim.SetTrigger("Jump");
	}

	void BlockOn()
	{
		fullHitbox.enabled = false;
	}

	void BlockOff()
	{
		fullHitbox.enabled = true;
	}
	#endregion

	#region Attack
	void LPunch()
	{
		StartCoroutine(CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		anim.SetTrigger("LPunch");
		punchInt = punchInt + 1;
	}

	void RPunch()
	{
		StartCoroutine(CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		anim.SetTrigger("RPunch");
		punchInt = punchInt + 1;
	}

	void LKick()
	{
		StartCoroutine(CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		anim.SetTrigger("LKick");
		kickInt = kickInt + 1;
	}

	void RKick()
	{
		StartCoroutine(CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		anim.SetTrigger("RKick");
		kickInt = kickInt + 1;
	}

	void JumpLPunch()
	{
		StartCoroutine(CoJumpAttack());
		punchInProgress = true;
		anim.SetTrigger("JumpLPunch");
		punchInt = punchInt + 1;
		PauseAirMovement();
	}

	void JumpRPunch()
	{
		StartCoroutine(CoJumpAttack());
		punchInProgress = true;
		anim.SetTrigger("JumpRPunch");
		punchInt = punchInt + 1;
		PauseAirMovement();
	}

	void JumpLKick()
	{
		StartCoroutine(CoJumpAttack());
		punchInProgress = true;
		anim.SetTrigger("JumpLKick");
		kickInt = kickInt + 1;
		PauseAirMovement();
	}
	
	void JumpRKick()
	{
		StartCoroutine(CoJumpAttack());
		punchInProgress = true;
		anim.SetTrigger("JumpRKick");
		kickInt = kickInt + 1;
		PauseAirMovement();
	}

	IEnumerator CoNonJumpAttack()
	{
		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		StartMovement();
	}

	IEnumerator CoJumpAttack()
	{
		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		StartMovement();
	}

	void CoAttack(string attackPoint)
	{
		if(attackPoint == "lPunch") Attack(lPunchAttackPoint);
		else if(attackPoint == "rPunch") Attack(rPunchAttackPoint);
		else if(attackPoint == "lKick") Attack(lKickAttackPoint);
		else if(attackPoint == "rKick") Attack(rKickAttackPoint);
		
		else if(attackPoint == "jumpLPunch") Attack(jumpLPunchAttackPoint);
		else if(attackPoint == "jumpRPunch") Attack(jumpRPunchAttackPoint);
	}

	void Attack(Transform attackPoint)
	{
		Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

		foreach(Collider2D enemy in hitEnemies)
		{
			if(enemy.transform.parent.gameObject.GetComponent<Enemy>() != null)
			{
				enemy.transform.parent.gameObject.GetComponent<Enemy>().TakeDamage(damage, shakeIntensity, shakeTime, hitFlashDuration);
			}
		}
	}

	public void ResetEnemyHealthBar()
	{
		Global.enemyHealthBar.SetHealth(1, 1);
	}

	void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(lPunchAttackPoint.position, attackRange);
		Gizmos.DrawWireSphere(rPunchAttackPoint.position, attackRange);
		Gizmos.DrawWireSphere(lKickAttackPoint.position, attackRange);
		Gizmos.DrawWireSphere(rKickAttackPoint.position, attackRange);
		Gizmos.DrawWireSphere(jumpLPunchAttackPoint.position, attackRange);
		Gizmos.DrawWireSphere(jumpRPunchAttackPoint.position, attackRange);
	}

	#endregion

	#region Damage
	public void TakeDamage(int damageToTake, float inputShakeIntensity, float inputShakeTime, float inputHitFlashDuration)
	{
        currentHP -= damageToTake;

        if(currentHP <= 0)
        {
            Die();
        }

        flashEffect.duration = inputHitFlashDuration;
        flashEffect.Flash();
        Global.gameManager.ShakeCamera(inputShakeIntensity, inputShakeTime);
        RefreshHealthBar();
        Global.audioManager.Play("hitEnemy");
	}

	void Die()
	{
		RefreshHealthBar();
		Global.ResetTemp();
		SceneManager.LoadScene("GameOver");
	}

	public void RefreshHealthBar()
	{
		Global.playerHealthBar.SetHealth(maxHP, currentHP);
	}
	#endregion
}