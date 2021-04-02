using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightPlayerMovement : MonoBehaviour 
{
	FightPlayerController controller;
	[HideInInspector] public bool SprintByDef;
	float horizontalMove;
	[HideInInspector] public float runSpeed = 15f;
	bool jump, crouch;
	public bool swing;
	public bool isMovement;
	public bool crouching;
	void Start()
	{
		controller = gameObject.GetComponent<FightPlayerController>();
	}
	void Update () 
	{
		runSpeed = 15f;
		RefreshAnim();
		if(isMovement == true)
		{
			if(crouching == false)
			{
				horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed;
			}
			else
			{
				horizontalMove = 0f;
			}

			if (Input.GetButton("Jump"))
			{
				jump = true;
			}

			if (Input.GetButtonDown("Crouch"))
			{
				crouch = true;
			} 
			else if (Input.GetButtonUp("Crouch"))
			{
				crouch = false;
			}

			if (Input.GetButtonDown("Attack"))
			{
				swing = true;
			}
			else if (Input.GetButtonUp("Attack"))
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
	void FixedUpdate ()
	{
		controller.Move(horizontalMove * Time.fixedDeltaTime, crouch, jump, swing);
		jump = false;
	}

	void RefreshAnim()
	{
		controller.Animate(horizontalMove * Time.fixedDeltaTime, crouch, jump, swing);
	}
}