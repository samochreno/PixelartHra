using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractAnim : MonoBehaviour
{
    public Animator playerAnim;
    private Animator interactAnim;
    private float playerHorizontal, playerVertical, playerSpeed;

    private void Start()
    {
        interactAnim = gameObject.GetComponent<Animator>();
    }

    private void Update()
    {
        playerHorizontal = playerAnim.GetFloat("Horizontal");
        interactAnim.SetFloat("Horizontal", playerHorizontal);
        playerVertical = playerAnim.GetFloat("Vertical");
        interactAnim.SetFloat("Vertical", playerVertical);
        playerSpeed = playerAnim.GetFloat("AnimSpeed");
        interactAnim.SetFloat("AnimSpeed", playerSpeed);
    }
}
