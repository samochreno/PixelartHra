using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public int HP;
    public int maxHP;
    public int damage;
    public int xp;
    public int gold;
    public float spawnX;
    public float spawnY;
}
