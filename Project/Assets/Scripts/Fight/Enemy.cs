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
    SimpleFlash flashEffect;
    [SerializeField] LayerMask fightPlayerLayers;
    [SerializeField] float runSpeed, distance;
    [SerializeField] bool punchInProgress, blocking, facingRight, playerInRange;
    [SerializeField] float shakeIntensity, shakeTime, hitFlashDuration, attackRange;
    Vector2 targetPosition;
    Animator anim;
    int punchInt, kickInt;
    [SerializeField] Transform lPunchAttackPoint, rPunchAttackPoint, lKickAttackPoint, rKickAttackPoint, jumpLPunchAttackPoint, jumpRPunchAttackPoint;
    Rigidbody2D body;
    float move, horizontalMove;

    void Awake()
    {
        flashEffect = GetComponent<SimpleFlash>();
        currentHP = maxHP;
        transform.position = new Vector2(spawnX, spawnY);
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // PixelSnap();
        AI();
    }

    void FixedUpdate()
    {
        // PixelSnap();
    }
    #endregion

    #region Damage
    public void TakeDamage(GameManager gameManager, int damageToTake, float shakeIntensity, float shakeTime, float hitFlashDuration,HealthBar healthBar, AudioManager audioManager)
    {
        currentHP -= damageToTake;

        if(currentHP <= 0)
        {
            Die();
        }

        flashEffect.duration = hitFlashDuration;
        flashEffect.Flash();
        gameManager.ShakeCamera(shakeIntensity, shakeTime);

        healthBar.SetHealth(maxHP, currentHP);

        audioManager.Play("hitEnemy");
    }

    void Die()
    {
        // Die animation

        Destroy(gameObject);
    }
    #endregion

    float value;

    #region Movement and AI
    void AI()
    {
        if(Vector2.Distance(Global.fightPlayer.transform.position, transform.position) < distance) playerInRange = true;
        else playerInRange = false;
        
        if(punchInProgress == false && blocking == false)
        {
            if(Global.fightPlayer.transform.position.x - transform.position.x >= distance * -1 && Global.fightPlayer.transform.position.x - transform.position.x <= distance) value = 0;
            else if(Global.fightPlayer.transform.position.x - transform.position.x > distance) value = 1;
            else if(Global.fightPlayer.transform.position.x - transform.position.x < distance) value = -1;
            
            horizontalMove = value * runSpeed;
            move = horizontalMove * Time.fixedDeltaTime;
            body.velocity = new Vector2(move * 10f, body.velocity.y);
            PixelSnap();
        }

        if(body.velocity.x > 0.1) FlipToRight();
        else if(body.velocity.x < -0.1) FlipToLeft();

        // anim.SetFloat("Random", Random.value); Toto budem pouzivat na state machine v animatore ako tu https://www.youtube.com/watch?v=IR437gsoG-M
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
		facingRight = true;
		Vector3 theScale = new Vector3(1f, 1f, 1f);
		transform.localScale = theScale;
	}

	void FlipToLeft()
	{
		facingRight = false;
		Vector3 theScale = new Vector3(-1f, 1f, 1f);
		transform.localScale = theScale;
	}

    public void StartMovement(){}

    public void StopMovement(){}

    public void PauseAirMovement(){}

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
		Collider2D[] players = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, fightPlayerLayers);
        foreach(Collider2D player in players) 
        {
            player.gameObject.GetComponent<FightPlayerController>().TakeDamage(damage, shakeIntensity, shakeTime, hitFlashDuration);
        }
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
}