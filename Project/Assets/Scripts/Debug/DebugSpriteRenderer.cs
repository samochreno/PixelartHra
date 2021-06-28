using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugSpriteRenderer : MonoBehaviour
{   
    private void TestOnDebugMode(object sender, EventArgs e)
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
    
    private void OnEnable()
    {
        DebugSwitch.OnDrawHitboxesToggle += TestOnDebugMode;
    }

    private void OnDisable()
    {
        DebugSwitch.OnDrawHitboxesToggle -= TestOnDebugMode;
    }
}
