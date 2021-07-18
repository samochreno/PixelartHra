using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyType
{
	EnemyPrefab,
	EnemyPrefab2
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
	public float hitFlashDuration = 0.08f;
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
			default:
				break;
		}
	}

    public void TakeDamage(int damageToTake, float inputShakeIntensity, float inputShakeTime, float inputHitFlashDuration, Transform inputHitAttackPoint, GameObject inputHitParticle, bool inputIsCritical)
    {
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				enemyPrefab._TakeDamage(damageToTake, inputShakeIntensity, inputShakeTime, inputHitFlashDuration, inputHitAttackPoint, inputHitParticle, inputIsCritical);
				break;
			case EnemyType.EnemyPrefab2:
				enemyPrefab2._TakeDamage(damageToTake, inputShakeIntensity, inputShakeTime, inputHitFlashDuration, inputHitAttackPoint, inputHitParticle, inputIsCritical);
				break;
			default:
				return;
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
			default:
				return;
		}
	}
}