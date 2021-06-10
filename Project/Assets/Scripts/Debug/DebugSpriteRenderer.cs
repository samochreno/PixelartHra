using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugSpriteRenderer : MonoBehaviour
{
    void OnEnable()
    {
        DebugSwitch.OnDrawHitboxesToggle += TestOnDebugMode;
    }
    
    void TestOnDebugMode(object sender, EventArgs e)
    {
        if(DebugSwitch.doDrawHitboxes == true)
        {
            GetComponent<SpriteRenderer>().enabled = true;
        }
        else if(DebugSwitch.doDrawHitboxes == false)
        {
            GetComponent<SpriteRenderer>().enabled = false;
        }
    }

    void OnDestroy()
    {
        DebugSwitch.OnDrawHitboxesToggle -= TestOnDebugMode;
    }
}
