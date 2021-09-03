using UnityEngine;

public class InteractAnim : MonoBehaviour
{
    private Animator playerAnim;
    private Animator interactAnim;

    private void Start()
    {
        playerAnim = Global.playerController.animator;
        interactAnim = GetComponent<Animator>();
    }

    private void Update()
    {
        var playerHorizontal = playerAnim.GetFloat("Horizontal");
        interactAnim.SetFloat("Horizontal", playerHorizontal);
        
        var playerVertical = playerAnim.GetFloat("Vertical");
        interactAnim.SetFloat("Vertical", playerVertical);
    }
}
