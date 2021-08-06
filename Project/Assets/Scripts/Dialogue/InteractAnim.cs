using UnityEngine;

public class InteractAnim : MonoBehaviour
{
    private Animator playerAnim;
    private Animator interactAnim;
    private float playerHorizontal, playerVertical, playerSpeed;

    private void Start()
    {
        playerAnim = Global.playerController.animator;
        interactAnim = GetComponent<Animator>();
    }

    private void Update()
    {
        playerHorizontal = playerAnim.GetFloat("Horizontal");
        interactAnim.SetFloat("Horizontal", playerHorizontal);
        
        playerVertical = playerAnim.GetFloat("Vertical");
        interactAnim.SetFloat("Vertical", playerVertical);
    }
}
