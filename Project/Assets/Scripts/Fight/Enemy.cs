using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    #region Variables
    public string enemyName;
    [HideInInspector] public int currentHP;
    public int maxHP;
    public int damage;
    public int xp;
    public int goldDrop;
    public float spawnX;
    public float spawnY;
	LayerMask fightPlayerLayers;
    SimpleFlash flashEffect;
    [SerializeField] float runSpeed, range;
    [SerializeField] bool punchInProgress, blocking, playerInRange, isMovement;
	public bool grounded;
    [SerializeField] float shakeIntensity, shakeTime, hitFlashDuration, attackPointRange, jumpForce;
    Animator anim;
    int punchInt, kickInt;
    [SerializeField] Transform lPunchAttackPoint, rPunchAttackPoint, lKickAttackPoint, rKickAttackPoint, jumpLPunchAttackPoint, jumpRPunchAttackPoint;
    Rigidbody2D body;
    float move, horizontalMove, moveValue;

    void Awake()
    {
        flashEffect = GetComponent<SimpleFlash>();
        currentHP = maxHP;
        transform.position = new Vector2(spawnX, spawnY);
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
		fightPlayerLayers = Global.fightPlayerLayers;
		Global.enemyHealthBar.SetHealth(maxHP, currentHP);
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
        Global.enemyHealthBar.SetHealth(maxHP, currentHP);
        Global.audioManager.Play("hitEnemy");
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
		if(Vector2.Distance(Global.fightPlayer.transform.position, transform.position) < range) playerInRange = true;
		else playerInRange = false;
			
		if(punchInProgress == false && blocking == false && isMovement == true)
		{
			if(Global.fightPlayer.transform.position.x - transform.position.x >= range * -1 && Global.fightPlayer.transform.position.x - transform.position.x <= range) moveValue = 0;
			else if(Global.fightPlayer.transform.position.x - transform.position.x > range) moveValue = 1;
			else if(Global.fightPlayer.transform.position.x - transform.position.x < range) moveValue = -1;

			if(Global.fightPlayer.transform.position.x - transform.position.x > 0) FlipToRight();
			else FlipToLeft();
				
			horizontalMove = moveValue * runSpeed;
			move = horizontalMove * Time.fixedDeltaTime;
			body.velocity = new Vector2(move * 10f, body.velocity.y);
		}

		anim.SetBool("Grounded", grounded);
		anim.SetBool("PlayerGrounded", Global.fightPlayerController.grounded);
		anim.SetBool("PlayerInRange", playerInRange);

		PixelSnap();

		if(body.velocity.x != 0) anim.SetFloat("AnimSpeed", 1);
    }

	void RandomAI()
	{
		anim.SetFloat("Random", Random.value); // Toto budem pouzivat na state machine v animatore ako tu https://www.youtube.com/watch?v=IR437gsoG-M
	}

    float newPosX, newPosY;

    void PixelSnap()
    {
        newPosX = Mathf.Round(transform.position.x / Global.pixelSnap) * Global.pixelSnap;
        newPosY = Mathf.Round(transform.position.y / Global.pixelSnap) * Global.pixelSnap;

        transform.position = (new Vector2(newPosX, newPosY));
    }

	void FlipToRight()
	{
		transform.localScale = new Vector3(1f, 1f, 1f);
	}

	void FlipToLeft()
	{
		transform.localScale = new Vector3(-1f, 1f, 1f);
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
			body.AddForce(new Vector2(0f, jumpForce * 100));
		}
	}

	public void Landed()
	{
		if(punchInProgress == true)
		{
			move = 0;
		}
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
            player.transform.parent.gameObject.GetComponent<FightPlayerController>().TakeDamage(damage, shakeIntensity, shakeTime, hitFlashDuration);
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