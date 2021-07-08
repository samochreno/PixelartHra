using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPrefab2 : MonoBehaviour
{
    #region Variables
    public string enemyName;
    private int currentHP;
    public int maxHP;
	public int damage;
    public int xpDrop;
    public int goldDrop;
    public float spawnX;
    public float spawnY;
	[SerializeField] private GameObject hitParticle;
	private LayerMask fightPlayerLayers;
    private SimpleFlash flashEffect;
    [SerializeField] private float runSpeed, range;
    private bool punchInProgress, blocking, playerInRange, isMovement;
	[HideInInspector] public bool grounded;
    [SerializeField] private float camShakeIntensity, camShakeDuration, hitFlashDuration, attackPointRange, jumpVelocity;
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
	[SerializeField] private GameObject fightScene;

    private void Awake()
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
		RefreshFace();
		Instantiate(fightScene, Global.fightSceneParent.transform);
    }

	private void FixedUpdate()
	{
		if(isDead == false)
		{
			_AI();
			_RandomAI();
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
			currentHP -= inputDamage;
			if(currentHP <= 0) _Die();

			// Flash, shake, sound...
			flashEffect.duration = inputHitFlashDuration;
			flashEffect.Flash();
			Global.gameManager.ShakeCamera(inputShakeIntensity, inputShakeTime);
			Global.enemyHealthBar.SetHealth(maxHP, currentHP);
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
					print(0);
					break;
				case 1:
					hitParticleInstance.transform.Rotate(0, 0, 90);
					print(90);
					break;
				case 2:
					hitParticleInstance.transform.Rotate(0, 0, 180);
					print(180);
					break;
				case 3:
					hitParticleInstance.transform.Rotate(0, 0, 270);
					print(270);
					break;
			}

			// Damage text
			GameObject damageParticleInstance = Instantiate(Global.damageParticle, Global.damageParticleEnemyPos) as GameObject;
			damageParticleInstance.transform.SetParent(Global.fightCameraFollowParticles.transform);
			damageParticleInstance.transform.GetChild(0).GetComponent<Animator>().Play("Damage");
			damageParticleInstance.transform.GetChild(0).GetComponent<TMPro.TextMeshPro>().text = 
			"<cspace=" + Global.defaultTextSpacing + "><font=hpyellow><color=yellow>" + inputDamage.ToString();
			RefreshFace();
		}
		else if(blocking == true)
		{
			Global.audioManager.Play("blockhit");
		}
    }

    private void _Die()
    {
		Global.statsManager.xp += xpDrop;
		Global.statsManager.gold += goldDrop;
        anim.SetTrigger("Die");
		isDead = true;
		RefreshFace();
		Global.gameManager.FightEnd();
    }

	private int _minDamage()
	{
		int storeMinDamage;
		storeMinDamage = 90 * damage / 100;
		if(storeMinDamage >= 1) return storeMinDamage;
		else return 1;
	}
	
	private int _maxDamage()
	{
		int storeMaxDamage;
		storeMaxDamage = 110 * damage / 100;
		if(storeMaxDamage >= 1) return storeMaxDamage;
		else return 1;
	}

	private int _HPpercentage()
	{
		return currentHP * 100 / maxHP;
	}
    #endregion

    #region Movement and AI
    private void _AI()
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
				if(playerPos.position.x - transform.position.x > 0) _FlipToRight();
				else _FlipToLeft();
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

		if(moveValue != 0 && punchInProgress == false && blocking == false && isMovement == true) anim.SetFloat("AnimSpeed", 1);
		else anim.SetFloat("AnimSpeed", 0);
    }

	private void _RandomAI()
	{
		anim.SetFloat("Random", Random.value);
	}

	private void _FlipToRight()
	{
		transform.localScale = new Vector3(1f, 1f, 1f);
	}

	private void _FlipToLeft()
	{
		transform.localScale = new Vector3(-1f, 1f, 1f);
	}

	public void _ResetDirection()
	{
		_FlipToLeft();
	}

    public void _StartMovement()
	{
		isMovement = true;
	}

    public void _StopMovement()
	{
		isMovement = false;
		horizontalMove = 0f;
		move = 0f;
	}

    private void _PauseAirMovement()
	{
		isMovement = false;
	}

	public void _Jump()
	{
		if(grounded == true)
		{
			grounded = false;
			body.velocity = Vector2.up * jumpVelocity;
		}
	}

	public void _Landed()
	{
		if(punchInProgress == true)
		{
			move = 0;
		}
	}

	public void _BlockOn()
	{
		_StopMovement();
		blocking = true;
	}

	public void _BlockOff()
	{
		blocking = false;
	}

	void _Block()
	{
		anim.SetTrigger("Block");
	}
    #endregion

	#region Attack
	public void _LPunch()
	{
		StartCoroutine(_CoNonJumpAttack());
		_StopMovement();
		punchInProgress = true;
		punchInt = punchInt + 1;
	}

	public void _RPunch()
	{
		StartCoroutine(_CoNonJumpAttack());
		_StopMovement();
		punchInProgress = true;
		punchInt = punchInt + 1;
	}

	public void _LKick()
	{
		StartCoroutine(_CoNonJumpAttack());
		_StopMovement();
		punchInProgress = true;
		kickInt = kickInt + 1;
	}

	public void _RKick()
	{
		StartCoroutine(_CoNonJumpAttack());
		_StopMovement();
		punchInProgress = true;
		kickInt = kickInt + 1;
	}

	public void _JumpLPunch()
	{
		_Jump();
		StartCoroutine(_CoJumpAttack());
		punchInProgress = true;
		punchInt = punchInt + 1;
		_PauseAirMovement();
	}

	public void _JumpRPunch()
	{
		_Jump();
		StartCoroutine(_CoJumpAttack());
		punchInProgress = true;
		punchInt = punchInt + 1;
		_PauseAirMovement();
	}

	public void _JumpLKick()
	{
		_Jump();
		StartCoroutine(_CoJumpAttack());
		punchInProgress = true;
		kickInt = kickInt + 1;
		_PauseAirMovement();
	}
	
	public void _JumpRKick()
	{
		_Jump();
		StartCoroutine(_CoJumpAttack());
		punchInProgress = true;
		kickInt = kickInt + 1;
		_PauseAirMovement();
	}

	private IEnumerator _CoNonJumpAttack()
	{
		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		_StartMovement();
	}

	private IEnumerator _CoJumpAttack()
	{
		yield return new WaitForSeconds(0.25f);
		punchInProgress = false;
		_StartMovement();
	}

	public void _CoAttack(string attackPoint)
	{
		if(attackPoint == "lPunch") _Attack(lPunchAttackPoint);
		else if(attackPoint == "rPunch") _Attack(rPunchAttackPoint);
		else if(attackPoint == "lKick") _Attack(lKickAttackPoint);
		else if(attackPoint == "rKick") _Attack(rKickAttackPoint);
		else if(attackPoint == "jumpLPunch") _Attack(jumpLPunchAttackPoint);
		else if(attackPoint == "jumpRPunch") _Attack(jumpRPunchAttackPoint);
	}

	private void _Attack(Transform attackPoint)
	{
		Collider2D[] players = Physics2D.OverlapCircleAll(attackPoint.position, attackPointRange, fightPlayerLayers);
        foreach(Collider2D player in players) 
        {
			player.transform.parent.gameObject.GetComponent<FightPlayerController>().TakeDamage
			(Random.Range(_minDamage(), _maxDamage() + 1), camShakeIntensity, camShakeDuration, hitFlashDuration, attackPoint, hitParticle, gameObject);
        }
	}
    #endregion

	#region Faces
	private void RefreshFace()
	{
		if(_HPpercentage() >= 50) Global.enemyFace.sprite = faceNormal;
		else if(_HPpercentage() < 50 && isDead == false) Global.enemyFace.sprite = faceDamaged;
		else if(isDead == true) Global.enemyFace.sprite = faceDead;
	}
	#endregion
}