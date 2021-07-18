using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FightPlayerController : MonoBehaviour
{
	#region Variables
	[SerializeField] private float jumpVelocity;
	private bool airControl = true;
	[HideInInspector] public bool grounded, blocking, facingRight, punchInProgress;
	private Rigidbody2D body;
	private bool jump, block, isMovement, punch, kick;
	private Animator anim;
	private float horizontalMove, move;
	public Transform lPunchAttackPoint, rPunchAttackPoint, lKickAttackPoint, rKickAttackPoint, jumpLPunchAttackPoint, jumpRPunchAttackPoint, doubleJumpParticlePos;
	[SerializeField] private LayerMask enemyLayers;
	private int punchInt, kickInt;
	private SimpleFlash flashEffect;
	private PixelSnapper pixelSnapper;
	private int moveValue;
	private bool canDoubleJump;
	private bool jumpButtonDown;
	private float doubleTapRightTimer, doubleTapLeftTimer;
	[SerializeField] private float doubleTapDelay;
	private bool dashing;
	private float dashTimer;
	[SerializeField] private float dashLenght, dashSpeed;
	private float dashTrailTimer;
	[SerializeField] private GameObject dashTrail;
	[SerializeField] private float dashTrailRate;
	public float dashPoints = 100;
	private int lastDashPoints;

	public bool canDash()
	{
		return Global.inventory.currentArmor.canDash;
	}

	public int minDamage()
	{
		int storeMinDamage;
		storeMinDamage = 90 * Global.statsManager.damage() / 100;
		if(storeMinDamage >= 1) return storeMinDamage;
		else return 1;
	}

	public int maxDamage()
	{
		int storeMaxDamage;
		storeMaxDamage = 110 * Global.statsManager.damage() / 100;
		if(storeMaxDamage >= 1) return storeMaxDamage;
		else return 1;
	}

	private void Awake()
	{
		Global.fightPlayer = gameObject;
		body = GetComponent<Rigidbody2D>();
		Global.fightPlayerController = this;
		flashEffect = GetComponent<SimpleFlash>();
		pixelSnapper = GetComponent<PixelSnapper>();
		anim = GetComponent<Animator>();
		StartMovement();
	}

	private void Start()
	{
		Global.playerHealthBar.SetHealth(1, 1);
	}

	private void Update() 
	{
		RefreshInput();
		pixelSnapper.PixelSnap();
		Move(false);
	}

	private void FixedUpdate()
	{
		Move(true);

		if(canDash() == true)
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
	#endregion

	#region Movement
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
			else if(Global.inputManager.GetKey("Right") == true && Global.inputManager.GetKey("Left") == false) horizontalMove = 1 * Global.statsManager.runSpeed();
			else if(Global.inputManager.GetKey("Right") == false && Global.inputManager.GetKey("Left") == true) horizontalMove = -1 * Global.statsManager.runSpeed();
			else if(Global.inputManager.GetKey("Right") == true && Global.inputManager.GetKey("Left") == true) horizontalMove = 0;

			if(Input.GetAxis("Horizontal") > 0) horizontalMove = 1 * Global.statsManager.runSpeed();
			else if(Input.GetAxis("Horizontal") < 0) horizontalMove = -1 * Global.statsManager.runSpeed();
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

		if(canDash() == false) return;

		if(punchInProgress == false)
		{
			bool doubleTapRight = false;
		
			if(Input.GetKeyDown(KeyCode.D))
			{
				if(Time.time < doubleTapRightTimer + doubleTapDelay) doubleTapRight = true;
				doubleTapRightTimer = Time.time;
			}
		
			if(doubleTapRight == true) Dash();

			bool doubleTapLeft = false;
		
			if(Input.GetKeyDown(KeyCode.A))
			{
				if(Time.time < doubleTapLeftTimer + doubleTapDelay) doubleTapLeft = true;
				doubleTapLeftTimer = Time.time;
			}
		
			if(doubleTapLeft == true) Dash();
		}
	}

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

	private void Move(bool inputFixedUpdate)
	{
		if(dashing == false)
		{
			pixelSnapper.PixelSnap();

			if(grounded == true || airControl == true)
			{
				if(facingRight == true) anim.SetFloat("AnimSpeed", body.velocity.x);
				else if(facingRight == false) anim.SetFloat("AnimSpeed", body.velocity.x * -1);
				else anim.SetFloat("AnimSpeed", 0);

				body.velocity = new Vector2(move * 10f, body.velocity.y);

				if(move > 0 && !facingRight) Flip();
				else if(move < 0 && facingRight) Flip();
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

				if(block == true && blocking == false)
				{
					Block();
				}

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

				if(Global.statsManager.canDoubleJump() == true) canDoubleJump = true;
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
				if(facingRight == true)
				{
					body.velocity = (Vector2.right * dashSpeed) / 100 * lastDashPoints;
				}
				else if(facingRight == false)
				{
					body.velocity = (Vector2.left * dashSpeed) / 100 * lastDashPoints;
				}

				DashTrail();
			}
			else if(dashTimer <= Time.time)
			{
				dashing = false;
				body.velocity = Vector2.zero;
			}
		}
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
	}

	private void BlockOff()
	{
		blocking = false;
	}

	private void Block()
	{
		anim.SetTrigger("Block");
	}
	#endregion

	#region Attack
	private void LPunch()
	{
		StartCoroutine(CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		anim.SetTrigger("LPunch");
		punchInt = punchInt + 1;
	}

	private void RPunch()
	{
		StartCoroutine(CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		anim.SetTrigger("RPunch");
		punchInt = punchInt + 1;
	}

	private void LKick()
	{
		StartCoroutine(CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		anim.SetTrigger("LKick");
		kickInt = kickInt + 1;
	}

	private void RKick()
	{
		StartCoroutine(CoNonJumpAttack());
		StopMovement();
		punchInProgress = true;
		anim.SetTrigger("RKick");
		kickInt = kickInt + 1;
	}

	private void JumpLPunch()
	{
		StartCoroutine(CoJumpAttack());
		punchInProgress = true;
		anim.SetTrigger("JumpLPunch");
		punchInt = punchInt + 1;
		PauseAirMovement();
	}

	private void JumpRPunch()
	{
		StartCoroutine(CoJumpAttack());
		punchInProgress = true;
		anim.SetTrigger("JumpRPunch");
		punchInt = punchInt + 1;
		PauseAirMovement();
	}

	private void JumpLKick()
	{
		StartCoroutine(CoJumpAttack());
		punchInProgress = true;
		anim.SetTrigger("JumpLKick");
		kickInt = kickInt + 1;
		PauseAirMovement();
	}
	
	private void JumpRKick()
	{
		StartCoroutine(CoJumpAttack());
		punchInProgress = true;
		anim.SetTrigger("JumpRKick");
		kickInt = kickInt + 1;
		PauseAirMovement();
	}

	private IEnumerator CoNonJumpAttack()
	{
		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		StartMovement();
	}

	private IEnumerator CoJumpAttack()
	{
		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		StartMovement();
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
		Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, Global.statsManager.attackRange(), enemyLayers);
		
		float randomRange = Random.value;
		bool isCritical()
		{
			if(randomRange <= 0.05f) return true;
			else return false;
		}

		foreach(Collider2D enemy in hitEnemies)
		{
			if(enemy.transform.parent.gameObject.GetComponent<Enemy>() != null)
			{
				if(isCritical() == false)
				{
					enemy.transform.parent.gameObject.GetComponent<Enemy>().TakeDamage
					(Random.Range(minDamage(), maxDamage() + 1), Global.statsManager.shakeIntensity(), 
					Global.statsManager.shakeTime(), Global.statsManager.hitFlashDuration(), attackPoint, Global.statsManager.hitParticle(), false);
				}
				else if(isCritical() == true)
				{
					enemy.transform.parent.gameObject.GetComponent<Enemy>().TakeDamage
					((Random.Range(minDamage(), maxDamage() + 1)) * 2, Global.statsManager.shakeIntensity() * 2,
					Global.statsManager.shakeTime(), Global.statsManager.hitFlashDuration(), attackPoint, Global.statsManager.hitParticle(), true);
				}
			}
		}
	}
	#endregion

	#region Damage
	public void TakeDamage(int inputDamage, float inputShakeIntensity, float inputShakeTime, float inputHitFlashDuration, Transform inputHitAttackPoint, GameObject inputHitParticle, GameObject enemy)
	{
		if(blocking == false)
		{
			float calculateDefense = Global.statsManager.defense();
			float calculateDamageToTake = inputDamage - (inputDamage * (calculateDefense / 100)); 
			int damageToTake = Mathf.RoundToInt(calculateDamageToTake);

			// HP
			Global.statsManager.currentHP -= damageToTake;
			if(Global.statsManager.currentHP <= 0) Die();

			// Flash, shake, sound...
			flashEffect.duration = inputHitFlashDuration;
			flashEffect.Flash();
			Global.gameManager.ShakeCamera(inputShakeIntensity, inputShakeTime);
			RefreshHPBar();
			Global.audioManager.Play("hit");
			Global.fightForegroundAnim.SetTrigger("hit");

			// Hit particle
			GameObject hitParticleInstance = Instantiate(inputHitParticle, inputHitAttackPoint) as GameObject;
			hitParticleInstance.transform.parent = Global.particleParentObject;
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
			GameObject damageParticleInstance = Instantiate(Global.damageParticle, Global.damageParticlePlayerPos) as GameObject;
			damageParticleInstance.transform.SetParent(Global.fightCameraFollowParticles.transform);
			damageParticleInstance.transform.GetChild(0).GetComponent<Animator>().Play("Damage");
			damageParticleInstance.transform.GetChild(0).GetComponent<TMPro.TextMeshPro>().text = 
			$"<cspace={Global.defaultTextSpacing}><font=hpyellow><color=yellow>{damageToTake.ToString()}";
		}
		else if(blocking == true)
		{
			Global.audioManager.Play("blockhit");
		}
	}

	private void Die()
	{
		RefreshHPBar();
		SceneManager.LoadScene("GameOver");
	}

	public void RefreshHPBar()
	{
		Global.playerHealthBar.SetHealth(Global.statsManager.maxHP(), Global.statsManager.currentHP);
	}
	#endregion
}