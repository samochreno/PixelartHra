using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightManager : MonoBehaviour
{
    [SerializeField] private GameObject parentEnemyObj;
    public GameObject[] enemyList;

    public void SpawnEnemy(int enemyID)
    {
        GameObject enemyInstance = Instantiate(enemyList[enemyID]) as GameObject;
        enemyInstance.transform.position = new Vector2(enemyInstance.GetComponent<Enemy>().spawnX(), enemyInstance.GetComponent<Enemy>().spawnY());
        enemyInstance.transform.parent = parentEnemyObj.transform;
        Global.currentEnemy = enemyInstance;
    }

    public void DestroyEnemies()
    {
        foreach(Transform enemy in parentEnemyObj.transform)
        {
            Destroy(enemy.gameObject);
        }
    }

    public void StartEnemyMovement()
    {
        foreach(Transform enemy in parentEnemyObj.transform)
        {
            if(enemy.GetComponent<Enemy>() != null) enemy.GetComponent<Enemy>().StartMovement();
        }
    }
}
