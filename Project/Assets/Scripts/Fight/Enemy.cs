using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    #region Variables
    public string enemyName;
    public int currentHP;
    public int maxHP;
    public int damage;
    public int xp;
    public int goldDrop;
    public float spawnX;
    public float spawnY;
	[SerializeField] GameObject hitParticle;
	LayerMask fightPlayerLayers;
    SimpleFlash flashEffect;
    [SerializeField] float runSpeed, range;
    bool punchInProgress, blocking, playerInRange, isMovement;
	[HideInInspector] public bool grounded;
    [SerializeField] float shakeIntensity, shakeTime, hitFlashDuration, attackPointRange, jumpVelocity;
    Animator anim;
    int punchInt, kickInt;
    [SerializeField] Transform lPunchAttackPoint, rPunchAttackPoint, lKickAttackPoint, rKickAttackPoint, jumpLPunchAttackPoint, jumpRPunchAttackPoint;
    Rigidbody2D body;
    float move, horizontalMove, moveValue;
	PixelSnapper pixelSnapper;
	Transform playerPos;
	FightPlayerController fightPlayerController;
	bool facingRight;

    void Awake()
    {
        flashEffect = GetComponent<SimpleFlash>();
        currentHP = maxHP;
        transform.position = new Vector2(spawnX, spawnY);
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
		fightPlayerLayers = Global.fightPlayerLayers;
		Global.enemyHealthBar.SetHealth(maxHP, currentHP);
		pixelSnapper = GetComponent<PixelSnapper>();
		playerPos = Global.fightPlayer.transform;
		fightPlayerController = Global.fightPlayerController;
    }

	void Update()
	{
		AI();
	}

	void FixedUpdate()
	{
		RandomAI();
	}
    #endregion

    #region Damage
    public void TakeDamage(int damageToTake, float inputShakeIntensity, float inputShakeTime, float inputHitFlashDuration, Transform inputHitAttackPoint, GameObject inputHitParticle)
    {
		if(blocking == false)
		{
			// HP
			currentHP -= damageToTake;
			if(currentHP <= 0) Die();

			// Flash, shake, sound...
			flashEffect.duration = inputHitFlashDuration;
			flashEffect.Flash();
			Global.gameManager.ShakeCamera(inputShakeIntensity, inputShakeTime);
			Global.enemyHealthBar.SetHealth(maxHP, currentHP);
			Global.audioManager.Play("hit");
			
			// Hit particle
			GameObject hitParticleInstance = Instantiate(inputHitParticle, inputHitAttackPoint) as GameObject;
			hitParticleInstance.transform.parent = Global.particleParentObject.transform;
			hitParticleInstance.GetComponent<PixelSnapper>().PixelSnap();

			// Damage text
			GameObject damageParticleInstance = Instantiate(Global.damageParticle, Global.damageParticleEnemyPos) as GameObject;
			damageParticleInstance.transform.SetParent(Global.fightCameraFollowParticles.transform);
			damageParticleInstance.transform.GetChild(0).GetComponent<Animator>().Play("Damage");
			damageParticleInstance.transform.GetChild(0).GetComponent<TMPro.TextMeshPro>().text = 
			"<cspace=" + Global.defaultTextSpacing + "><font=hpyellow><color=yellow>" + damageToTake.ToString();
		}
		else if(blocking == true)
		{
			Global.audioManager.Play("blockhit");
		}
    }

    void Die()
    {
        // Die animation
		// Droping xp and gold

        Destroy(gameObject);
    }
    #endregion

    #region Movement and AI
    void AI()
    {
		if(Vector2.Distance(playerPos.position, transform.position) < range) playerInRange = true;
		else playerInRange = false;

		if(punchInProgress == false && blocking == false && isMovement == true)
		{	
			if(playerPos.position.x - transform.position.x >= range * -1 && playerPos.position.x - transform.position.x <= range) moveValue = 0;
			else if(playerPos.position.x - transform.position.x > range) moveValue = 1;
			else if(playerPos.position.x - transform.position.x < range) moveValue = -1;

			if(blocking == false)
			{
				if(playerPos.position.x - transform.position.x > 0) FlipToRight();
				else FlipToLeft();
			}
			
			horizontalMove = moveValue * runSpeed;
			move = horizontalMove * Time.fixedDeltaTime;
			body.velocity = new Vector2(move * 10f, body.velocity.y);
		}

		if(punchInProgress == true && grounded == true)
		{
			moveValue = 0;
		}

		anim.SetBool("Grounded", grounded);
		anim.SetBool("PlayerGrounded", fightPlayerController.grounded);
		anim.SetBool("PlayerInRange", playerInRange);
		anim.SetBool("Movement", isMovement);
		anim.SetBool("PlayerPunchInProgress", fightPlayerController.punchInProgress);

		pixelSnapper.PixelSnap();

		if(moveValue != 0 && punchInProgress == false && blocking == false && isMovement == true) anim.SetFloat("AnimSpeed", 1);
		else anim.SetFloat("AnimSpeed", 0);
    }

	void RandomAI()
	{
		anim.SetFloat("Random", Random.value);
	}

	void FlipToRight()
	{
		transform.localScale = new Vector3(1f, 1f, 1f);
		facingRight = true;
	}

	void FlipToLeft()
	{
		transform.localScale = new Vector3(-1f, 1f, 1f);
		facingRight = false;
	}

	public void ResetDirection()
	{
		FlipToLeft();
	}

    public void StartMovement()
	{
		isMovement = true;
	}

    public void StopMovement()
	{
		isMovement = false;
		horizontalMove = 0f;
		move = 0f;
	}

    void PauseAirMovement()
	{
		isMovement = false;
	}

	void Jump()
	{
		if(grounded == true)
		{
			grounded = false;
			body.velocity = Vector2.up * jumpVelocity;
		}
	}

	public void Landed()
	{
		if(punchInProgress == true)
		{
			move = 0;
		}
	}

	void BlockOn()
	{
		StopMovement();
		blocking = true;
	}

	void BlockOff()
	{
		blocking = false;
	}

	void Block()
	{
		anim.SetTrigger("Block");
	}
    #endregion

	#region Attack
	void LPunch()
	{
		StartCoroutine(CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		punchInt = punchInt + 1;
	}

	void RPunch()
	{
		StartCoroutine(CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		punchInt = punchInt + 1;
	}

	void LKick()
	{
		StartCoroutine(CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		kickInt = kickInt + 1;
	}

	void RKick()
	{
		StartCoroutine(CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		kickInt = kickInt + 1;
	}

	void JumpLPunch()
	{
		Jump();
		StartCoroutine(CoJumpAttack());
		punchInProgress = true;
		punchInt = punchInt + 1;
		PauseAirMovement();
	}

	void JumpRPunch()
	{
		Jump();
		StartCoroutine(CoJumpAttack());
		punchInProgress = true;
		punchInt = punchInt + 1;
		PauseAirMovement();
	}

	void JumpLKick()
	{
		Jump();
		StartCoroutine(CoJumpAttack());
		punchInProgress = true;
		kickInt = kickInt + 1;
		PauseAirMovement();
	}
	
	void JumpRKick()
	{
		Jump();
		StartCoroutine(CoJumpAttack());
		punchInProgress = true;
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
		Collider2D[] players = Physics2D.OverlapCircleAll(attackPoint.position, attackPointRange, fightPlayerLayers);
        foreach(Collider2D player in players) 
        {
            player.transform.parent.gameObject.GetComponent<FightPlayerController>().TakeDamage(damage, shakeIntensity, shakeTime, hitFlashDuration, attackPoint, hitParticle);
        }
	}

	void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(lPunchAttackPoint.position, attackPointRange);
		Gizmos.DrawWireSphere(rPunchAttackPoint.position, attackPointRange);
		Gizmos.DrawWireSphere(lKickAttackPoint.position, attackPointRange);
		Gizmos.DrawWireSphere(rKickAttackPoint.position, attackPointRange);
		Gizmos.DrawWireSphere(jumpLPunchAttackPoint.position, attackPointRange);
		Gizmos.DrawWireSphere(jumpRPunchAttackPoint.position, attackPointRange);
	}
    #endregion
}