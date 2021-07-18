using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject parentEnemyObj;
    public GameObject[] enemyList;

    public void SpawnEnemy(int enemyID)
    {
        GameObject enemyInstance = Instantiate(enemyList[enemyID]) as GameObject;
        enemyInstance.transform.position = new Vector2(enemyInstance.GetComponent<Enemy>().spawnX, enemyInstance.GetComponent<Enemy>().spawnY);
        enemyInstance.transform.parent = parentEnemyObj.transform;
        Global.currentEnemy = enemyInstance;
        Global.enemyFightName.SetText(enemyList[enemyID].GetComponent<Enemy>().enemyName);
    }

    public void DestroyEnemies()
    {
        foreach(Transform enemy in parentEnemyObj.transform)
        {
            Destroy(enemy.gameObject);
        }
    }
}
