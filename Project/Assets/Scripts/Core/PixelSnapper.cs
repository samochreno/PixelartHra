using UnityEngine;

public class PixelSnapper : MonoBehaviour
{
    private void Start()
    {
        PixelSnap();
    }

    public void PixelSnap()
    {
        var newPosX = Mathf.Round(transform.position.x / (float)Global.pixelSnap) * (float)Global.pixelSnap;
        var newPosY = Mathf.Round(transform.position.y / (float)Global.pixelSnap) * (float)Global.pixelSnap;

        transform.position = (new Vector2(newPosX, newPosY));
    }
}
