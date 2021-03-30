using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightPlayerMovement : MonoBehaviour 
{
	FightPlayerController controller;
	[HideInInspector] public bool SprintByDef;
	float horizontalMove;
	[HideInInspector] public float runSpeed;
	bool jump, crouch, swing, isMovement;
	
	void Start()
	{
		controller = gameObject.GetComponent<FightPlayerController>();
	}
	void Update () 
	{
		if(isMovement == true)
		{
			horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed;
			
			if (Input.GetButtonDown("Jump"))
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

			if (Input.GetKeyDown(KeyCode.K))
			{
				swing = true;
			} 
			else if (Input.GetKeyUp(KeyCode.K))
			{
				swing = false;
			}
		}

		if(SprintByDef == false)
        {
            if (Input.GetButtonDown("Sprint")) // Sprint
            {
                runSpeed = 30;
            }
            if(Input.GetButton("Sprint") == false) // Walk
            {
                runSpeed = 20;
            }
        }
        else
        {
            if (Input.GetButtonDown("Sprint")) // Sprint
            {
                runSpeed = 20;
            }
            if(Input.GetButton("Sprint") == false) // Walk
            {
                runSpeed = 30;
            }
        }
	}
	public void StopMovement()
	{
		isMovement = false;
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
}