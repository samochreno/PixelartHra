using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PixelSnapper : MonoBehaviour
{
    float newPosX, newPosY;

    void Start()
    {
        PixelSnap();
    }

    public void PixelSnap()
    {
        newPosX = Mathf.Round(transform.position.x / Global.pixelSnap) * Global.pixelSnap;
        newPosY = Mathf.Round(transform.position.y / Global.pixelSnap) * Global.pixelSnap;

        transform.position = (new Vector2(newPosX, newPosY));
    }
}
