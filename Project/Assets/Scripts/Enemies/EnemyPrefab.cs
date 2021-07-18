using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPrefab : MonoBehaviour
{
    #region Variables
	private Enemy enemy;
    private SimpleFlash flashEffect;
    private bool punchInProgress, blocking, playerInRange, isMovement;
    private Animator anim;
    private int punchInt, kickInt;
    [SerializeField] private Transform lPunchAttackPoint, rPunchAttackPoint, lKickAttackPoint, rKickAttackPoint, jumpLPunchAttackPoint, jumpRPunchAttackPoint;
    private Rigidbody2D body;
    private float move, horizontalMove, moveValue;
	private PixelSnapper pixelSnapper;
	private Transform playerPos;
	private FightPlayerController fightPlayerController;
	[SerializeField] private Sprite faceNormal, faceDamaged, faceDead;
	private bool isDead;

    private void Awake()
    {
		enemy = GetComponent<Enemy>();
        flashEffect = GetComponent<SimpleFlash>();
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
		Global.enemyHealthBar.SetHealth(1, 1);
		pixelSnapper = GetComponent<PixelSnapper>();
		playerPos = Global.fightPlayer.transform;
		fightPlayerController = Global.fightPlayerController;
		RefreshFace();
		ResetDirection();
		StartMovement();
    }

	private void FixedUpdate()
	{
		if(isDead == false)
		{
			AI();
			RandomAI();
		}
	}

	private void Update()
	{
		pixelSnapper.PixelSnap();
	}
    #endregion

    #region Damage
    public void _TakeDamage(int inputDamage, float inputShakeIntensity, float inputShakeTime, float inputHitFlashDuration, Transform inputHitAttackPoint, GameObject inputHitParticle, bool inputIsCritical)
    {
		if(isDead == true) return;

		if(blocking == false)
		{
			// HP
			enemy.currentHP -= inputDamage;
			if(enemy.currentHP <= 0) Die();

			// Flash, shake, sound...
			flashEffect.duration = inputHitFlashDuration;
			flashEffect.Flash();
			Global.gameManager.ShakeCamera(inputShakeIntensity, inputShakeTime);
			Global.enemyHealthBar.SetHealth(enemy.maxHP, enemy.currentHP);
			if(inputIsCritical == false) Global.audioManager.Play("hit");
			else if(inputIsCritical == true) Global.audioManager.Play("critHit");
			
			// Hit particle
			GameObject hitParticleInstance = Instantiate(inputHitParticle, inputHitAttackPoint) as GameObject;
			hitParticleInstance.transform.parent = Global.particleParentObject.transform;
			hitParticleInstance.GetComponent<PixelSnapper>().PixelSnap();
			int randomRotate = Random.Range(0, 4);
			switch(randomRotate)
			{
				case 0: 
					hitParticleInstance.transform.Rotate(0, 0, 0);
					break;
				case 1:
					hitParticleInstance.transform.Rotate(0, 0, 90);
					break;
				case 2:
					hitParticleInstance.transform.Rotate(0, 0, 180);
					break;
				case 3:
					hitParticleInstance.transform.Rotate(0, 0, 270);
					break;
			}

			// Damage text
			GameObject damageParticleInstance = Instantiate(Global.damageParticle, Global.damageParticleEnemyPos) as GameObject;
			damageParticleInstance.transform.SetParent(Global.fightCameraFollowParticles.transform);
			damageParticleInstance.transform.GetChild(0).GetComponent<Animator>().Play("Damage");
			damageParticleInstance.transform.GetChild(0).GetComponent<TMPro.TextMeshPro>().text = 
			$"<cspace={Global.defaultTextSpacing}><font=hpyellow><color=yellow>{inputDamage.ToString()}";
			RefreshFace();
		}
		else if(blocking == true)
		{
			Global.audioManager.Play("blockhit");
		}
    }

    private void Die()
    {
		Global.statsManager.xp += enemy.xpDrop;
		Global.statsManager.gold += enemy.goldDrop;
        anim.SetTrigger("Die");
		isDead = true;
		RefreshFace();
		Global.gameManager.FightEnd();
    }

	private int minDamage()
	{
		int storeMinDamage;
		storeMinDamage = 90 * enemy.damage / 100;
		if(storeMinDamage >= 1) return storeMinDamage;
		else return 1;
	}
	
	private int maxDamage()
	{
		int storeMaxDamage;
		storeMaxDamage = 110 * enemy.damage / 100;
		if(storeMaxDamage >= 1) return storeMaxDamage;
		else return 1;
	}

	private int HPpercentage()
	{
		return enemy.currentHP * 100 / enemy.maxHP;
	}
    #endregion

    #region Movement and AI
    private void AI()
    {
		if(Vector2.Distance(playerPos.position, transform.position) < enemy.range) playerInRange = true;
		else playerInRange = false;

		if(punchInProgress == false && blocking == false && isMovement == true && Global.gameState == GameState.Fighting)
		{	
			if(playerPos.position.x - transform.position.x >= enemy.range * -1 && playerPos.position.x - transform.position.x <= enemy.range) moveValue = 0;
			else if(playerPos.position.x - transform.position.x > enemy.range) moveValue = 1;
			else if(playerPos.position.x - transform.position.x < enemy.range) moveValue = -1;

			if(blocking == false)
			{
				if(playerPos.position.x - transform.position.x > 0) FlipToRight();
				else FlipToLeft();
			}
			
			horizontalMove = moveValue * enemy.runSpeed;
			move = horizontalMove * Time.fixedDeltaTime;
			body.velocity = new Vector2(move * 10f, body.velocity.y);
		}

		if(punchInProgress == true && enemy.grounded == true)
		{
			moveValue = 0;
		}

		anim.SetBool("Grounded", enemy.grounded);
		anim.SetBool("PlayerGrounded", fightPlayerController.grounded);
		anim.SetBool("PlayerInRange", playerInRange);
		anim.SetBool("PlayerPunchInProgress", fightPlayerController.punchInProgress);

		if(Global.gameState == GameState.Fighting) anim.SetBool("Movement", true);
		else if(Global.gameState != GameState.Fighting) anim.SetBool("Movement", false);

		if(moveValue != 0 && punchInProgress == false && blocking == false && isMovement == true && Global.gameState == GameState.Fighting) anim.SetFloat("AnimSpeed", 1);
		else anim.SetFloat("AnimSpeed", 0);
    }

	private void RandomAI()
	{
		anim.SetFloat("Random", Random.value);
	}

	private void FlipToRight()
	{
		transform.localScale = new Vector3(1f, 1f, 1f);
	}

	private void FlipToLeft()
	{
		transform.localScale = new Vector3(-1f, 1f, 1f);
	}

	private void ResetDirection()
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

    private void PauseAirMovement()
	{
		isMovement = false;
	}

	public void Jump()
	{
		if(enemy.grounded == true)
		{
			enemy.grounded = false;
			body.velocity = Vector2.up * enemy.jumpVelocity;
		}
	}

	public void _Landed()
	{
		if(punchInProgress == true)
		{
			move = 0;
		}
	}

	public void BlockOn()
	{
		StopMovement();
		blocking = true;
	}

	public void BlockOff()
	{
		blocking = false;
	}

	private void Block()
	{
		anim.SetTrigger("Block");
	}
    #endregion

	#region Attack
	public void LPunch()
	{
		StartCoroutine(_CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		punchInt = punchInt + 1;
	}

	public void RPunch()
	{
		StartCoroutine(_CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		punchInt = punchInt + 1;
	}

	public void LKick()
	{
		StartCoroutine(_CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		kickInt = kickInt + 1;
	}

	public void RKick()
	{
		StartCoroutine(_CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		kickInt = kickInt + 1;
	}

	public void JumpLPunch()
	{
		Jump();
		StartCoroutine(_CoJumpAttack());
		punchInProgress = true;
		punchInt = punchInt + 1;
		PauseAirMovement();
	}

	public void JumpRPunch()
	{
		Jump();
		StartCoroutine(_CoJumpAttack());
		punchInProgress = true;
		punchInt = punchInt + 1;
		PauseAirMovement();
	}

	public void JumpLKick()
	{
		Jump();
		StartCoroutine(_CoJumpAttack());
		punchInProgress = true;
		kickInt = kickInt + 1;
		PauseAirMovement();
	}
	
	public void JumpRKick()
	{
		Jump();
		StartCoroutine(_CoJumpAttack());
		punchInProgress = true;
		kickInt = kickInt + 1;
		PauseAirMovement();
	}

	private IEnumerator _CoNonJumpAttack()
	{
		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		StartMovement();
	}

	private IEnumerator _CoJumpAttack()
	{
		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		StartMovement();
	}

	public void CoAttack(string attackPoint)
	{
		switch(attackPoint)
		{
			case "punchL":
				Attack(lPunchAttackPoint);
				break;
			case "punchR":
				Attack(rPunchAttackPoint);
				break;
			case "kickL":
				Attack(lKickAttackPoint);
				break;
			case "kickR":
				Attack(rKickAttackPoint);
				break;
			case "punchLJump":
				Attack(jumpLPunchAttackPoint);
				break;
			case "punchRJump":
				Attack(jumpRPunchAttackPoint);
				break;
			default:
				Debug.LogError("Incorrect attack point string in an animation event.");
				break;
		}
	}

	private void Attack(Transform attackPoint)
	{
		Collider2D[] players = Physics2D.OverlapCircleAll(attackPoint.position, enemy.attackPointRange, Global.fightPlayerLayers);
        foreach(Collider2D player in players) 
        {
			player.transform.parent.gameObject.GetComponent<FightPlayerController>().TakeDamage(Random.Range(minDamage(), maxDamage() + 1), enemy.camShakeIntensity, enemy.camShakeDuration, enemy.hitFlashDuration, attackPoint, enemy.hitParticle, gameObject);
        }
	}
    #endregion

	#region Faces
	private void RefreshFace()
	{
		if(HPpercentage() >= 50) Global.enemyFace.sprite = faceNormal;
		else if(HPpercentage() < 50 && isDead == false) Global.enemyFace.sprite = faceDamaged;
		else if(isDead == true) Global.enemyFace.sprite = faceDead;
	}
	#endregion
}