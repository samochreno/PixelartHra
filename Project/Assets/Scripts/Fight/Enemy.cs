using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyType
{
	EnemyPrefab,
	EnemyPrefab2
}

public class Enemy : MonoBehaviour
{
	[SerializeField] private EnemyType enemyType;

	public bool grounded
	{
		get
		{
			switch(enemyType)
			{
				case EnemyType.EnemyPrefab:
					return GetComponent<EnemyPrefab>().grounded;
				case EnemyType.EnemyPrefab2:
					return GetComponent<EnemyPrefab2>().grounded;
				default:
					return false;
			}
		}
		set
		{
			switch(enemyType)
			{
				case EnemyType.EnemyPrefab:
					if(value == true) GetComponent<EnemyPrefab>().grounded = true;
					else if(value == false) GetComponent<EnemyPrefab>().grounded = false;
					break;
				case EnemyType.EnemyPrefab2:
					if(value == true) GetComponent<EnemyPrefab2>().grounded = true;
					else if(value == false) GetComponent<EnemyPrefab2>().grounded = false;
					break;
				default:
					return;
			}
		}
	}

	public float spawnX()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				return GetComponent<EnemyPrefab>().spawnX;
			case EnemyType.EnemyPrefab2:
				return GetComponent<EnemyPrefab2>().spawnX;
			default:
				return 0;
		}
	}

	public float spawnY()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				return GetComponent<EnemyPrefab>().spawnY;
			case EnemyType.EnemyPrefab2:
				return GetComponent<EnemyPrefab2>().spawnY;
			default:
				return 0;
		}
	}

    public void TakeDamage(int damageToTake, float inputShakeIntensity, float inputShakeTime, float inputHitFlashDuration, Transform inputHitAttackPoint, GameObject inputHitParticle, bool inputIsCritical)
    {
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._TakeDamage(damageToTake, inputShakeIntensity, inputShakeTime, inputHitFlashDuration, inputHitAttackPoint, inputHitParticle, inputIsCritical);
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._TakeDamage(damageToTake, inputShakeIntensity, inputShakeTime, inputHitFlashDuration, inputHitAttackPoint, inputHitParticle, inputIsCritical);
				break;
			default:
				return;
		}
    }

	public void ResetDirection()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._ResetDirection();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._ResetDirection();
				break;
			default:
				return;
		}
	}

    public void StartMovement()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._StartMovement();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._StartMovement();
				break;
			default:
				return;
		}	
	}

    public void StopMovement()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._StopMovement();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._StopMovement();
				break;
			default:
				return;
		}
	}

	private void Jump()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._Jump();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._Jump();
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
				GetComponent<EnemyPrefab>()._Landed();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._Landed();
				break;
			default:
				return;
		}
	}

	private void BlockOn()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._BlockOn();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._BlockOn();
				break;
			default:
				return;
		}
	}

	private void BlockOff()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._BlockOff();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._BlockOff();
				break;
			default:
				return;
		}
	}

	private void LPunch()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._LPunch();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._LPunch();
				break;
			default:
				return;
		}
	}

	private void RPunch()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._RPunch();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._RPunch();
				break;
			default:
				return;
		}
	}

	private void LKick()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._LKick();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._LKick();
				break;
			default:
				return;
		}
	}

	private void RKick()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._RKick();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._RKick();
				break;
			default:
				return;
		}
	}

	private void JumpLPunch()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._JumpLPunch();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._JumpLPunch();
				break;
			default:
				return;
		}
	}

	private void JumpRPunch()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._JumpRPunch();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._JumpRPunch();
				break;
			default:
				return;
		}
	}

	private void JumpLKick()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._JumpLKick();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._JumpLKick();
				break;
			default:
				return;
		}
	}
	
	private void JumpRKick()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._JumpRKick();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._JumpRKick();
				break;
			default:
				return;
		}
	}

	private void CoAttack(string attackPoint)
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._CoAttack(attackPoint);
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._CoAttack(attackPoint);
				break;
			default:
				return;
		}
	}

	public void PlayerBlock()
	{
		switch(enemyType)
		{
			case EnemyType.EnemyPrefab:
				GetComponent<EnemyPrefab>()._PlayerBlock();
				break;
			case EnemyType.EnemyPrefab2:
				GetComponent<EnemyPrefab2>()._PlayerBlock();
				break;
			default:
				return;
		}
	}
}