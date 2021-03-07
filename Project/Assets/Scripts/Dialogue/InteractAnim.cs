using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractAnim : MonoBehaviour
{
    #region Variables
    public Animator playerAnim;
    private Animator interactAnim;
    private float playerHorizontal, playerVertical, playerSpeed;

    void Start()
    {
        interactAnim = gameObject.GetComponent<Animator>();
    }
    #endregion

    #region Animation
    void Update()
    {
        playerHorizontal = playerAnim.GetFloat("Horizontal");
        interactAnim.SetFloat("Horizontal", playerHorizontal);
        playerVertical = playerAnim.GetFloat("Vertical");
        interactAnim.SetFloat("Vertical", playerVertical);
        playerSpeed = playerAnim.GetFloat("AnimSpeed");
        interactAnim.SetFloat("AnimSpeed", playerSpeed);
    }
    #endregion
}
