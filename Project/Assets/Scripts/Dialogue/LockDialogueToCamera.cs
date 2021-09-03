using UnityEngine;

public class LockDialogueToCamera : MonoBehaviour
{
    [SerializeField] private Transform dialogue;
    [HideInInspector] public bool isOnTop { get; set; }

    private void LateUpdate()
    {
        if(isOnTop == false) dialogue.position = new Vector2(-20f, -50f);
        else if(isOnTop == true) dialogue.position = new Vector2(-20f, -42.22222f);
    }
}
