using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour // Tu treba storovat vsetky picoviny playera
{
    public int level = 3;
    public int health = 40;

    public void SavePlayer () // Callnut savepointom
    {
        SaveSystem.SavePlayer(this);
    }

    public void LoadPlayer ()
    {
        PlayerData data = SaveSystem.LoadPlayer(); // Callnut pri loadnuti "Level" sceny

        level = data.level;
        health = data.health;

        Vector2 position;
        position.x = data.position[0];
        position.y = data.position[1];
        transform.position = position;

    }

}
