using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightManager : MonoBehaviour
{
    public int enemyID;
    [SerializeField] GameObject parentEnemyObj;
    [SerializeField] GameObject enemy, enemy2;
    float enemySpawnPos;
    GameManager gameManager;

    void Awake()
    {
        gameManager = gameObject.GetComponent<GameManager>();
        enemySpawnPos = gameManager.fightPlayerSpawnPos * -1;
    }

    public void SpawnEnemy()
    {
        switch(enemyID)
        {
            case 0: // enemy
                Debug.Log("Spawned enemy");
                GameObject enemyInstance = Instantiate(enemy) as GameObject;
                enemyInstance.transform.position = new Vector2(enemySpawnPos, 47.56478f);
                enemyInstance.transform.parent = parentEnemyObj.transform;
                break;
            case 1: // enemy2
                Debug.Log("Spawned enemy2");
                GameObject enemy2Instance = Instantiate(enemy2) as GameObject;
                enemy2Instance.transform.position = new Vector2(enemySpawnPos, 47.48906f);
                enemy2Instance.transform.parent = parentEnemyObj.transform;
                break;
            default:
                Debug.LogError("Incorrect enemyID");
                break;
        }
    }

    public void DestroyEnemies()
    {
        foreach(Transform enemy in parentEnemyObj.transform)
        {
            Destroy(enemy.gameObject);
        }
    }
}
