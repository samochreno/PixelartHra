using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PixelSnapper : MonoBehaviour
{
    private float newPosX, newPosY;

    private void Start()
    {
        PixelSnap();
    }

    public void PixelSnap()
    {
        newPosX = Mathf.Round(transform.position.x / (float)Global.pixelSnap) * (float)Global.pixelSnap;
        newPosY = Mathf.Round(transform.position.y / (float)Global.pixelSnap) * (float)Global.pixelSnap;

        transform.position = (new Vector2(newPosX, newPosY));
    }
}
