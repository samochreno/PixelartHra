using UnityEngine;

public class DialogueCollider : MonoBehaviour
{
    [SerializeField] private LockDialogueToCamera lockDialogueToCamera;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("PlayersHitbox")) lockDialogueToCamera.isOnTop = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("PlayersHitbox")) lockDialogueToCamera.isOnTop = false;
    }
}
