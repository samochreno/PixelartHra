using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightPlayerMovement : MonoBehaviour 
{
	FightPlayerController controller;
	float horizontalMove;
	public float runSpeed = 15f;
	public bool jump, crouch;
	public bool swing;
	public bool isMovement;
	void Start()
	{
		controller = gameObject.GetComponent<FightPlayerController>();
	}
	void Update () 
	{
		if(isMovement == true)
		{
			if(crouch == false)
			{
				horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed;
			}
			else
			{
				horizontalMove = 0f;
			}

			if(Input.GetButtonDown("Attack"))
			{
				swing = true;
			}
			else if(Input.GetButtonUp("Attack"))
			{
				swing = false;
			}
		}
	}
	
	public void StopMovement()
	{
		isMovement = false;
		jump = false;
		crouch = false;
		horizontalMove = 0f;
	}
	public void StartMovement()
	{
		isMovement = true;
	}
	void FixedUpdate()
	{
		if(isMovement == true)
		{
			crouch = Input.GetButton("Crouch");
			jump = Input.GetButton("Jump");
			controller.Move(horizontalMove * Time.fixedDeltaTime, crouch, jump, swing);
		}
	}
}