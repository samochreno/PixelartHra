using System.Collections;
using UnityEngine;

public class EnemyPrefab2 : MonoBehaviour
{
	private Enemy enemy;
    private SimpleFlash flashEffect;
    private bool punchInProgress;
	private bool blocking;
	private bool playerInRange;
	private bool isMovement;
    private Animator anim;
    private int punchInt;
	private int kickInt;
	[SerializeField] private Transform lPunchAttackPoint;
	[SerializeField] private Transform rPunchAttackPoint;
	[SerializeField] private Transform lKickAttackPoint;
	[SerializeField] private Transform rKickAttackPoint;
	[SerializeField] private Transform jumpLPunchAttackPoint;
	[SerializeField] private Transform jumpRPunchAttackPoint;
    private Rigidbody2D body;
    private float move;
	private float horizontalMove;
	private float moveValue;
	private PixelSnapper pixelSnapper;
	private FightPlayerController fightPlayerController;
	[SerializeField] private Sprite faceNormal;
	[SerializeField] private Sprite faceDamaged;
	[SerializeField] private Sprite faceDead;
	private bool isDead;
	private GameObject player;
	private float knockbackTimer;

    private void Awake()
    {
		enemy = GetComponent<Enemy>();
        flashEffect = GetComponent<SimpleFlash>();
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
		Global.enemyHealthBar.SetHealth(1, 1);
		pixelSnapper = GetComponent<PixelSnapper>();
		fightPlayerController = Global.fightPlayerController;
		RefreshFace();
		ResetDirection();
		StartMovement();
		player = Global.fightPlayer;
    }

	private void FixedUpdate()
	{
		if(isDead == false)
		{
			AI();
			RandomAI();
		}
		else if(isDead == true)
		{
			body.velocity = Vector2.zero;
		}
	}

	private void Update()
	{
		pixelSnapper.PixelSnap();

		if(knockbackTimer > 0) knockbackTimer -= Time.deltaTime;

		if(knockbackTimer < 0) knockbackTimer = 0;
	}

	private void RefreshFace()
	{
		if(enemy.GetHPpercentage() >= 50) Global.enemyFace.sprite = faceNormal;
		else if(enemy.GetHPpercentage() < 50 && isDead == false) Global.enemyFace.sprite = faceDamaged;
		else if(isDead == true) Global.enemyFace.sprite = faceDead;
	}

	#region Movement and AI
    private void AI()
    {
		if(punchInProgress == false && blocking == false && isMovement == true && Global.gameState == GameState.Fighting)
		{	

			if(player.transform.position.x - transform.position.x >= enemy.range * -1 && player.transform.position.x - transform.position.x <= enemy.range) moveValue = 0;
			else if(player.transform.position.x - transform.position.x > enemy.range) moveValue = 1;
			else if(player.transform.position.x - transform.position.x < enemy.range) moveValue = -1;

			if(blocking == false && punchInProgress == false)
			{
				if(player.transform.position.x - transform.position.x > 0) FlipToRight();
				else FlipToLeft();
			}
			
			horizontalMove = moveValue * enemy.runSpeed;
			move = horizontalMove * Time.fixedDeltaTime;

			anim.SetFloat("AnimSpeed", 0);
			anim.SetBool("Knockback", false);

			if(knockbackTimer <= 0)
			{
				body.velocity = new Vector2(move * 10f, body.velocity.y);

				if(body.velocity.x > 0.1 || body.velocity.x < -0.1) anim.SetFloat("AnimSpeed", 1);
			}
			else if(knockbackTimer > 0)
			{
				anim.SetBool("Knockback", true);

				var knockbackProgress = knockbackTimer / fightPlayerController.GetKnockbackDuration();
				if(fightPlayerController.GetFacingSide() == FacingSide.Right) body.velocity = new Vector2((fightPlayerController.GetKnockback() * knockbackProgress), body.velocity.y);
				else if(fightPlayerController.GetFacingSide() == FacingSide.Left) body.velocity = new Vector2((fightPlayerController.GetKnockback() * -1 * knockbackProgress), body.velocity.y);
			}
		}

		if(punchInProgress == true && enemy.grounded == true)
		{
			moveValue = 0;
		}

		if((blocking == true || punchInProgress == true) && enemy.grounded == true)
		{
			if(knockbackTimer <= 0)
			{
				body.velocity = Vector2.zero;
			}
			else if(knockbackTimer > 0)
			{
				var knockbackProgress = knockbackTimer / fightPlayerController.GetKnockbackDuration();
				if(fightPlayerController.GetFacingSide() == FacingSide.Right) body.velocity = new Vector2((fightPlayerController.GetKnockback() * knockbackProgress), body.velocity.y);
				else if(fightPlayerController.GetFacingSide() == FacingSide.Left) body.velocity = new Vector2((fightPlayerController.GetKnockback() * -1 * knockbackProgress), body.velocity.y);
			}
		}

		anim.SetBool("Grounded", enemy.grounded);
		anim.SetBool("PlayerGrounded", fightPlayerController.grounded);
		anim.SetBool("PlayerInRange", playerInRange);
		anim.SetBool("PlayerPunchInProgress", fightPlayerController.punchInProgress);

		if(Global.gameState == GameState.Fighting) anim.SetBool("Movement", true);
		else if(Global.gameState != GameState.Fighting) anim.SetBool("Movement", false);

		if(Vector2.Distance(player.transform.position, transform.position) < enemy.range) playerInRange = true;
		else playerInRange = false;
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

	#region Attack | HP | Damage
    public void _TakeDamage(Transform inputHitAttackPoint, bool inputIsCritical)
    {
		if(isDead == true) return;

		if(blocking == false)
		{
			var inputDamage = fightPlayerController.GetDamage();

			// HP
			enemy.currentHP -= inputDamage;

			if(enemy.currentHP <= 0) Die();

			// Flash, shake, sound...
			flashEffect.Flash();
			Global.gameManager.ShakeCamera(Global.statsManager.GetShakeIntensity(), Global.statsManager.GetShakeDuration());
			Global.enemyHealthBar.SetHealth(enemy.maxHP, enemy.currentHP);

			if(inputIsCritical == false)
			{
				var randomSound = Random.Range(0, 3);
				
				if(randomSound == 0) Global.audioManager.Play("hit1");
				else if(randomSound == 1) Global.audioManager.Play("hit2");
				else if(randomSound == 2) Global.audioManager.Play("hit3");
			}
			else if(inputIsCritical == true)
			{
				Global.audioManager.Play("critHit");
			}
			
			// Hit particle
			GameObject hitParticleInstance = Instantiate(Global.statsManager.GetHitParticle(), inputHitAttackPoint) as GameObject;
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
			damageParticleInstance.transform.GetChild(0).GetComponent<TMPro.TextMeshPro>().text = Global.GetSpacing() + "<font=hpyellow><color=yellow>" + inputDamage.ToString();
			RefreshFace();

			// Knockback
			knockbackTimer = fightPlayerController.GetKnockbackDuration();
		}
		else if(blocking == true)
		{
			Global.audioManager.Play("blockhit");
		}
    }

    private void Die()
    {
		Global.statsManager.AddXP(enemy.xpDrop);
		Global.statsManager.AddGold(enemy.goldDrop);
        anim.SetTrigger("Die");
		isDead = true;
		RefreshFace();
		Global.gameManager.FightEnd();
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
		}
	}

	private void Attack(Transform attackPoint)
	{
		Collider2D[] players = Physics2D.OverlapCircleAll(attackPoint.position, enemy.attackPointRange, Global.fightPlayerLayers);
        foreach(Collider2D player in players)
        {
			player.transform.parent.gameObject.GetComponent<FightPlayerController>().TakeDamage(enemy, attackPoint);
        }
	}
    #endregion

	#region Punches and kicks
	public void LPunch()
	{
		StartCoroutine(_CoNonJumpAttack());
		Punch();
	}

	public void RPunch()
	{
		StartCoroutine(_CoNonJumpAttack());
		Punch();
	}

	public void LKick()
	{
		StartCoroutine(_CoNonJumpAttack());
		Kick();
	}

	public void RKick()
	{
		StartCoroutine(_CoNonJumpAttack());
		Kick();
	}

	public void JumpLPunch()
	{
		StartCoroutine(_CoJumpAttack());
		Punch();
	}

	public void JumpRPunch()
	{
		StartCoroutine(_CoJumpAttack());
		Punch();
	}

	public void JumpLKick()
	{
		StartCoroutine(_CoJumpAttack());
		Kick();
	}
	
	public void JumpRKick()
	{
		StartCoroutine(_CoJumpAttack());
		Kick();
	}

	private void Punch()
	{
		punchInProgress = true;
		punchInt += 1;
	}

	private void Kick()
	{
		punchInProgress = true;
		kickInt += 1;
	}

	private IEnumerator _CoNonJumpAttack()
	{
		StopMovement();

		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		StartMovement();
	}

	private IEnumerator _CoJumpAttack()
	{
		Jump();
		PauseAirMovement();

		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		StartMovement();
	}
	#endregion
}