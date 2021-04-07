using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightManager : MonoBehaviour
{
    [SerializeField] GameObject parentEnemyObj;
    GameManager gameManager;
    public GameObject[] enemyList;

    void Awake()
    {
        gameManager = gameObject.GetComponent<GameManager>();
    }

    public void SpawnEnemy(int enemyID)
    {
        GameObject enemyInstance = Instantiate(enemyList[enemyID]) as GameObject;
        enemyInstance.transform.position = new Vector2(enemyInstance.GetComponent<Enemy>().spawnX, 50f + enemyInstance.GetComponent<Enemy>().spawnY);
        enemyInstance.transform.parent = parentEnemyObj.transform;
        Debug.Log("Spawned " + enemyInstance.GetComponent<Enemy>().enemyName);
    }

    public void DestroyEnemies()
    {
        foreach(Transform enemy in parentEnemyObj.transform)
        {
            Destroy(enemy.gameObject);
        }
    }
}
