using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class FightPlayerController : MonoBehaviour
{
	private Rigidbody2D body;
	private SimpleFlash flashEffect;
	private PixelSnapper pixelSnapper;
	private float jumpVelocity = 10f;
	private bool airControl = true;
	public bool grounded { get; set; }
	[HideInInspector] public bool blocking;
	[HideInInspector] public bool punchInProgress;
	private bool jump;
	private bool block;
	private bool isMovement;
	private bool punch;
	private bool kick;
	private Animator anim;
	private float horizontalMove;
	private float move;
	public Transform lPunchAttackPoint;
	public Transform rPunchAttackPoint;
	public Transform lKickAttackPoint;
	public Transform rKickAttackPoint;
	public Transform jumpLPunchAttackPoint;
	public Transform jumpRPunchAttackPoint;
	public Transform doubleJumpParticlePos;
	[SerializeField] private LayerMask enemyLayers;
	private int punchInt;
	private int kickInt;
	private int moveValue;
	private bool canDoubleJump;
	private bool jumpButtonDown;
	[HideInInspector] public bool inWall { get; set; }
	private bool isDead;

	// Knockback
	[SerializeField] private float minKnockback;
	[SerializeField] private float maxKnockback;
	[SerializeField] private float minKnockbackDuration;
	[SerializeField] private float maxKnockbackDuration;
	private float knockbackTimer;


	// Dash
	private float dashLenght = 0.15f;
	private float dashSpeed = 25f;
	private float dashTrailRate = 0.05f;
	private float doubleTapDelay = 0.3f;
	private float doubleTapRightTimer;
	private float doubleTapLeftTimer;
	private float doubleTapControllerTimer;
	private bool dashing;
	private float dashTimer;
	private float dashTrailTimer;
	[SerializeField] private GameObject dashTrail;
	private int lastDashPoints;
	[HideInInspector] public float dashPoints;
	private bool preBlock;
	private SpriteRenderer spriteRenderer;
	private Material originalMaterial;

	private void Awake()
	{
		body = GetComponent<Rigidbody2D>();
		flashEffect = GetComponent<SimpleFlash>();
		pixelSnapper = GetComponent<PixelSnapper>();
		anim = GetComponent<Animator>();
		StartMovement();
		Global.playerHealthBar.SetHealth(1, 1);
		spriteRenderer = GetComponent<SpriteRenderer>();
		originalMaterial = spriteRenderer.material;
		anim.updateMode = AnimatorUpdateMode.Normal;
	}

	private void Update() 
	{
		if(knockbackTimer > 0) knockbackTimer -= Time.deltaTime;

		if(knockbackTimer < 0) knockbackTimer = 0;

		if(Global.gameState == GameState.FightPaused) body.velocity = Vector2.zero;

		if(Global.gameState != GameState.Fighting) return;

		Move(false);
		RefreshInput();
	}

	private void FixedUpdate()
	{ 
		if(Global.gameState == GameState.FightPaused) body.velocity = Vector2.zero;

		if(Global.gameState != GameState.Fighting) return;

		Move(true);

		if(CanDash() == true)
		{
			if(dashPoints < 100)
			{
				dashPoints += 0.75f;
			}
			else if(dashPoints > 100) dashPoints = 100;

			Global.dashBar.SetHealth(100, Mathf.RoundToInt(dashPoints));

			if(dashPoints >= 50) Global.dashIcon.sprite = Global.dashIcon1;
			else if(dashPoints < 50) Global.dashIcon.sprite = Global.dashIcon2;
		}
	}

	private void RefreshInput()
	{
		if(Global.gameState != GameState.Fighting) return;

		if(isMovement == false) return;

		if(dashing == true) return;

		if(grounded == true && punchInProgress == false)
		{
			if(Global.inputManager.GetKeyDown("Block") || Input.GetButtonDown("Cancel")) block = true;
			else block = false;
		}
		else block = false;

		if(Global.inputManager.GetKeyDown("Attack1") || Input.GetButtonDown("Attack1")) punch = true;
		else punch = false;

		if(Global.inputManager.GetKeyDown("Attack2") || Input.GetButtonDown("Attack2")) kick = true;
		else kick = false;

		if(block == false)
		{
			if(Global.inputManager.GetKey("Right") == false && Global.inputManager.GetKey("Left") == false) horizontalMove = 0;
			else if(Global.inputManager.GetKey("Right") == true && Global.inputManager.GetKey("Left") == false) horizontalMove = 1 * Global.statsManager.GetRunSpeed();
			else if(Global.inputManager.GetKey("Right") == false && Global.inputManager.GetKey("Left") == true) horizontalMove = -1 * Global.statsManager.GetRunSpeed();
			else if(Global.inputManager.GetKey("Right") == true && Global.inputManager.GetKey("Left") == true) horizontalMove = 0;

			if(Input.GetAxis("Horizontal") > 0) horizontalMove = 1 * Global.statsManager.GetRunSpeed();
			else if(Input.GetAxis("Horizontal") < 0) horizontalMove = -1 * Global.statsManager.GetRunSpeed();
		}
		else
		{
			horizontalMove = 0f;
		}

		move = horizontalMove * Time.fixedDeltaTime;

		if(block == false && Global.inputManager.GetKeyDown("Up") && grounded == false) jump = true;
		else if(block == false && Global.inputManager.GetKey("Up") == true && grounded == true) jump = true;
		else if(block == false && Input.GetButtonDown("Interact") && grounded == false) jump = true;
		else if(block == false && Input.GetButton("Interact") == true && grounded == true) jump = true;
		else jump = false;

		if(Global.inputManager.GetKeyDown("Up") == true || Input.GetButtonDown("Interact") == true)
		{
			jumpButtonDown = true;
		}
		else
		{
			jumpButtonDown = false;
		}

		if(CanDash() == false) return;

		if(punchInProgress == false)
		{
			bool doubleTapRight = false;
			bool doubleTapLeft = false;
			bool doubleTapController = false;
		
			if(Global.inputManager.GetKeyDown("Right"))
			{
				if(Time.time < doubleTapRightTimer + doubleTapDelay) doubleTapRight = true;
				doubleTapRightTimer = Time.time;
			}
		
			if(Global.inputManager.GetKeyDown("Left"))
			{
				if(Time.time < doubleTapLeftTimer + doubleTapDelay) doubleTapLeft = true;
				doubleTapLeftTimer = Time.time;
			}

			if(Input.GetButtonDown("Dash"))
			{
				if(Time.time < doubleTapControllerTimer + doubleTapDelay) doubleTapController = true;
				doubleTapControllerTimer = Time.time;
			}
		
			if(doubleTapRight == true) Dash();
			else if(doubleTapLeft == true) Dash();
			else if(doubleTapController == true) Dash();
		}
	}

	#region Dash
	private void Dash()
	{
		if(dashPoints < 50) return;

		lastDashPoints = Mathf.RoundToInt(dashPoints);
		dashPoints = 0;
		dashPoints = 0;
		dashing = true;
		dashTimer = Time.time + dashLenght;
		anim.SetTrigger("Dash");
	}

	public bool CanDash()
	{
		return Global.statsManager.GetCanDash();
	}

	private void DashTrail()
	{
		if(dashTrailTimer <= Time.time)
		{
			GameObject dashTrailInstance = Instantiate(dashTrail, transform);
			dashTrailInstance.transform.parent = Global.particleParentObject;
			dashTrailTimer = Time.time + dashTrailRate;
		}
	}
	#endregion

	#region Movement
	private void Move(bool inputFixedUpdate)
	{
		if(isDead == true) return;

		pixelSnapper.PixelSnap();

		if(dashing == false)
		{
			if(grounded == true || airControl == true)
			{
				anim.SetFloat("AnimSpeed", 0);

				if(knockbackTimer <= 0)
				{
					body.velocity = new Vector2(move * 10f, body.velocity.y);

					if(body.velocity.x > 0.1 || body.velocity.x < -0.1) anim.SetFloat("AnimSpeed", 1);
				}
				else if(knockbackTimer > 0)
				{
					var enemy = Global.currentEnemy.GetComponent<Enemy>();
					var knockbackProgress = knockbackTimer / enemy.GetKnockbackDuration();

					if(enemy.GetFacingSide() == FacingSide.Right) body.velocity = new Vector2((enemy.GetKnockback() * knockbackProgress) + move * 10f, body.velocity.y);
					else if(enemy.GetFacingSide() == FacingSide.Left) body.velocity = new Vector2((enemy.GetKnockback() * -1 * knockbackProgress) + move * 10f, body.velocity.y);
				}

				if(move > 0 && GetFacingSide() == FacingSide.Left) Flip();
				else if(move < 0 && GetFacingSide() == FacingSide.Right) Flip();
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

			if(inputFixedUpdate == true) return; // RETURN AK JE TO VO FIXEDUPDATE LEBO SA BUGUJE BLOCK A JUMP BEZ TOHO

			if(grounded == true)
			{
				anim.SetBool("Grounded", true);

				if(block == true && blocking == false && preBlock == false) Block();

				if(blocking == false && punchInProgress == false)
				{
					if(punch == true && punchInt % 2 == 0) LPunch();
					else if(punch == true && punchInt % 2 == 1) RPunch();
					else if(kick == true && kickInt % 2 == 0) LKick();
					else if(kick == true && kickInt % 2 == 1) RKick();
				}

				if(punchInProgress == true)
				{
					move = 0;
					grounded = true;
				}

				if(Global.statsManager.GetCanDoubleJump() == true) canDoubleJump = true;
			}

			if(jump == true)
			{
				if(grounded == true)
				{
					Jump();
				}
				else if(canDoubleJump == true)
				{
					if(jumpButtonDown == true)
					{
						GameObject doubleJumpParticleInstance = Instantiate(Global.doubleJumpParticle, doubleJumpParticlePos) as GameObject;
						doubleJumpParticleInstance.transform.parent = Global.particleParentObject;
						doubleJumpParticleInstance.GetComponent<PixelSnapper>().PixelSnap();
						Jump();
						canDoubleJump = false;
					}
				}
			}
		}
		else if(dashing == true)
		{
			if(dashTimer > Time.time)
			{
				if(GetFacingSide() == FacingSide.Right) body.velocity = (Vector2.right * dashSpeed) / 100 * lastDashPoints;
				else if(GetFacingSide() == FacingSide.Left) body.velocity = (Vector2.left * dashSpeed) / 100 * lastDashPoints;

				DashTrail();
			}
			else if(dashTimer <= Time.time)
			{
				dashing = false;
				body.velocity = Vector2.zero;
			}
		}

		if(inWall == true) anim.SetFloat("AnimSpeed", 0);
	}
	
	public FacingSide GetFacingSide()
	{
		if(gameObject.transform.localScale.x == 1) return FacingSide.Right;
		else if(gameObject.transform.localScale.x == -1) return FacingSide.Left;

		throw new System.Exception();
	}

	public void Landed()
	{
		if(punchInProgress == true)
		{
			move = 0;
			grounded = true;
		}
	}

	private void Flip()
	{
		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;
	}

	public void ResetDirection()
	{
		transform.localScale = new Vector3(1, 1, 1);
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

	private void PauseAirMovement()
	{
		isMovement = false;
		airControl = false;
		jump = false;
		block = false;
		kick = false;
		punch = false;
	}

	private void Jump()
	{
		grounded = false;
		anim.SetTrigger("Jump");
		body.velocity = Vector2.up * jumpVelocity;
	}

	private void BlockOn()
	{
		StopMovement();
		blocking = true;
		preBlock = false;
	}

	private void BlockOff()
	{
		blocking = false;
	}

	private void Block()
	{
		anim.SetTrigger("Block");
		preBlock = true;
	}

	public void FightStart()
	{
		anim.SetTrigger("Idle");
		grounded = true;
		anim.SetFloat("AnimSpeed", 0);
		horizontalMove = 0f;
		move = 0f;
	}

	public void FightEnd()
	{
		anim.SetFloat("AnimSpeed", 0);
		horizontalMove = 0f;
		move = 0f;
	}
	#endregion

	#region Attack | HP | Damage
	public int GetHPpercentage()
	{
		return Global.statsManager.currentHP * 100 / Global.statsManager.GetMaxHP();
	}

	public float GetKnockback()
	{
		return maxKnockback - (Global.currentEnemy.GetComponent<Enemy>().GetHPpercentage() * ((maxKnockback - minKnockback) / 100));
	}

	public float GetKnockbackDuration()
	{
		return maxKnockbackDuration - (Global.currentEnemy.GetComponent<Enemy>().GetHPpercentage() * ((maxKnockbackDuration - minKnockbackDuration) / 100));
	}

	private int GetMinDamage()
	{
		var storeMinDamage = 90 * Global.statsManager.GetDamage() / 100;

		if(storeMinDamage >= 1) return storeMinDamage;
		else return 1;
	}

	private int GetMaxDamage()
	{
		var storeMaxDamage = 110 * Global.statsManager.GetDamage() / 100; 

		if(storeMaxDamage >= 1) return storeMaxDamage;
		else return 1;
	}

	public int GetDamage()
	{
		return Random.Range(GetMinDamage(), GetMaxDamage() + 1);
	}
	
	private void CoAttack(string attackPoint)
	{
		if(attackPoint == "lPunch") Attack(lPunchAttackPoint);
		else if(attackPoint == "rPunch") Attack(rPunchAttackPoint);
		else if(attackPoint == "lKick") Attack(lKickAttackPoint);
		else if(attackPoint == "rKick") Attack(rKickAttackPoint);
		else if(attackPoint == "jumpLPunch") Attack(jumpLPunchAttackPoint);
		else if(attackPoint == "jumpRPunch") Attack(jumpRPunchAttackPoint);
	}

	private void Attack(Transform attackPoint)
	{
		Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, Global.statsManager.GetAttackRange(), enemyLayers);
		var randomRange = Random.value;

		bool IsCritical()
		{
			if(randomRange <= 0.05f) return true;
			else return false;
		}

		foreach(Collider2D enemy in hitEnemies)
		{
			if(enemy.transform.parent.gameObject.GetComponent<Enemy>() != null)
			{
				if(IsCritical() == false)
				{
					enemy.transform.parent.gameObject.GetComponent<Enemy>().TakeDamage(attackPoint, false);
				}
				else if(IsCritical() == true)
				{
					enemy.transform.parent.gameObject.GetComponent<Enemy>().TakeDamage(attackPoint, true);
				}
			}
		}
	}

	public void TakeDamage(Enemy enemy, Transform inputHitAttackPoint)
	{
		if(blocking == false)
		{
			float calculateDefense = Global.statsManager.GetDefense();
			float calculateDamageToTake = enemy.GetDamage() - (enemy.GetDamage() * (calculateDefense / 100)); 
			int damageToTake = Mathf.RoundToInt(calculateDamageToTake);

			// HP
			Global.statsManager.AddHP(damageToTake * -1);

			if(Global.statsManager.currentHP <= 0) 
			{
				Die();
				isDead = true;
			}

			// Flash, shake, sound...
			if(isDead == false)
			{
				flashEffect.Flash();
				Global.gameManager.ShakeCamera(enemy.GetShakeIntensity(), enemy.GetShakeDuration());
				RefreshHPBar();

				var randomSound = Random.Range(0, 3);
				
				if(randomSound == 0) Global.audioManager.Play("hit1");
				else if(randomSound == 1) Global.audioManager.Play("hit2");
				else if(randomSound == 2) Global.audioManager.Play("hit3");

				Global.fightForegroundAnim.SetTrigger("hit");

				// Hit particle
				GameObject hitParticleInstance = Instantiate(enemy.GetHitParticle(), inputHitAttackPoint) as GameObject;
				hitParticleInstance.transform.parent = Global.particleParentObject;
				hitParticleInstance.GetComponent<PixelSnapper>().PixelSnap();
				var randomRotate = Random.Range(0, 4);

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

				GameObject damageParticleInstance = Instantiate(Global.damageParticle, Global.damageParticlePlayerPos) as GameObject;
				damageParticleInstance.transform.SetParent(Global.fightCameraFollowParticles.transform);
				damageParticleInstance.transform.GetChild(0).GetComponent<Animator>().Play("Damage");
				damageParticleInstance.transform.GetChild(0).GetComponent<TMPro.TextMeshPro>().SetText(Global.GetSpacing() + "<font=hpyellow><color=yellow>" + damageToTake.ToString());

				// Knockback
				knockbackTimer = enemy.GetKnockbackDuration();
			}
		}
		else if(blocking == true)
		{
			Global.audioManager.Play("blockhit");
		}
	}

	private void Die()
	{
		RefreshHPBar();
		anim.SetTrigger("Die");
		Time.timeScale = 0;
		Global.fightRoom.SetActive(false);
		Global.currentEnemy.SetActive(false);
		Global.particleParentObject.gameObject.SetActive(false);
		anim.updateMode = AnimatorUpdateMode.UnscaledTime;
	}

	private void GameOver()
	{
		SceneManager.LoadScene("GameOver");
		Time.timeScale = 1;
	}

	public void RefreshHPBar()
	{
		Global.playerHealthBar.SetHealth(Global.statsManager.GetMaxHP(), Global.statsManager.currentHP);
	}
	#endregion

	#region Punches and kicks
	private void LPunch()
	{
		anim.SetTrigger("LPunch");
		StartCoroutine(CoNonJumpAttack());
		Punch();
	}

	private void RPunch()
	{
		anim.SetTrigger("RPunch");
		StartCoroutine(CoNonJumpAttack());
		Punch();
	}

	private void LKick()
	{
		anim.SetTrigger("LKick");
		StartCoroutine(CoNonJumpAttack());
		Kick();
	}

	private void RKick()
	{
		anim.SetTrigger("RKick");
		StartCoroutine(CoNonJumpAttack());
		Kick();
	}

	private void JumpLPunch()
	{
		anim.SetTrigger("JumpLPunch");
		StartCoroutine(CoJumpAttack());
		Punch();
	}

	private void JumpRPunch()
	{
		anim.SetTrigger("JumpRPunch");
		StartCoroutine(CoJumpAttack());
		Punch();
	}

	private void JumpLKick()
	{
		anim.SetTrigger("JumpLKick");
		StartCoroutine(CoJumpAttack());
		Kick();
	}
	
	private void JumpRKick()
	{
		anim.SetTrigger("JumpRKick");
		StartCoroutine(CoJumpAttack());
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

	private IEnumerator CoNonJumpAttack()
	{
		PauseAirMovement();

		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		StartMovement();
	}

	private IEnumerator CoJumpAttack()
	{
		StopMovement();

		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		StartMovement();
	}
	#endregion
}