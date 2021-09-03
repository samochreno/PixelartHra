using UnityEngine;

public class LockHPBarsToCamera : MonoBehaviour
{
    [SerializeField] private Transform playerBar;
    [SerializeField] private Transform enemyBar;
    [SerializeField] private Transform dashBar;
    [SerializeField] private Transform cameraFollow;

    private void FixedUpdate()
    {
        playerBar.position = new Vector3(cameraFollow.position.x - 3f, cameraFollow.position.y + 4.22f, 0f);
        enemyBar.position = new Vector3(cameraFollow.position.x + 3f, cameraFollow.position.y + 4.22f, 0f);
        dashBar.position = new Vector3(cameraFollow.position.x + 0.027667f, cameraFollow.position.y - 4.583f, 0f);
    }
}
