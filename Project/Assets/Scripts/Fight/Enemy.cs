using UnityEngine;

public enum EnemyType
{
	EnemyPrefab,
	EnemyPrefab2
}

public enum FacingSide
{
	Right,
	Left
}

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SimpleFlash))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PixelSnapper))]
[RequireComponent(typeof(AnimationSound))]
public class Enemy : MonoBehaviour
{
	[SerializeField] private EnemyType enemyType;
	private EnemyPrefab enemyPrefab;
	private EnemyPrefab2 enemyPrefab2;

	public string enemyName;
	public float spawnX, spawnY;
    public int maxHP;
	public int damage;
	public int xpDrop;
	public int goldDrop;
	public float runSpeed = 11;
	public float jumpVelocity = 11;
	public GameObject hitParticle;
	public float attackPointRange = 0.30f;
    public float range = 1.1f;
    public float camShakeIntensity = 1f;
	public float camShakeDuration = 0.05f;
	[SerializeField] private float minKnockback;
	[SerializeField] private float maxKnockback;
	[SerializeField] private float minKnockbackDuration;
	[SerializeField] private float maxKnockbackDuration;
	[SerializeField] private GameObject fightScene;
	[HideInInspector] public bool grounded;
	[HideInInspector] public int currentHP;

	private void Awake()
	{
		currentHP = maxHP;
		Instantiate(fightScene, Global.fightSceneParent.transform);

		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				enemyPrefab = GetComponent<EnemyPrefab>();
				break;
			case EnemyType.EnemyPrefab2:
				enemyPrefab2 = GetComponent<EnemyPrefab2>();
				break;
		}
	}

    public void TakeDamage(Transform inputHitAttackPoint, bool inputIsCritical)
    {
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				enemyPrefab._TakeDamage(inputHitAttackPoint, inputIsCritical);
				break;
			case EnemyType.EnemyPrefab2:
				enemyPrefab2._TakeDamage(inputHitAttackPoint, inputIsCritical);
				break;
		}
    }

	public void Landed()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				enemyPrefab._Landed();
				break;
			case EnemyType.EnemyPrefab2:
				enemyPrefab2._Landed();
				break;
		}
	}

	public int GetDamage()
	{
		return Random.Range(GetMinDamage(), GetMaxDamage() + 1);
	}

	private int GetMinDamage()
	{
		int storeMinDamage;
		storeMinDamage = 90 * damage / 100;
		if(storeMinDamage >= 1) return storeMinDamage;
		else return 1;
	}
	
	private int GetMaxDamage()
	{
		int storeMaxDamage;
		storeMaxDamage = 110 * damage / 100;
		if(storeMaxDamage >= 1) return storeMaxDamage;
		else return 1;
	}

	public float GetShakeIntensity()
	{
		return camShakeIntensity;
	}

	public float GetShakeDuration()
	{
		return camShakeDuration;
	}
	
	public GameObject GetHitParticle()
	{
		return hitParticle;
	}

	public float GetKnockback()
	{
		return maxKnockback - (Global.fightPlayerController.GetHPpercentage() * ((maxKnockback - minKnockback) / 100));
	}

	public float GetKnockbackDuration()
	{
		return maxKnockbackDuration - (Global.fightPlayerController.GetHPpercentage() * ((maxKnockbackDuration - minKnockbackDuration) / 100));
	}

	public int GetHPpercentage()
	{
		return currentHP * 100 / maxHP;
	}

	public FacingSide GetFacingSide()
	{
		if(gameObject.transform.localScale.x == 1) return FacingSide.Right;
		else if(gameObject.transform.localScale.x == -1) return FacingSide.Left;

		throw new System.Exception();
	}
}