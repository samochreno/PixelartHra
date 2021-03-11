using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightPlayerMovement : MonoBehaviour 
{
	FightPlayerController controller;
	public float runSpeed = 40f;
	[HideInInspector] public bool SprintByDef;

	float horizontalMove = 0f;
	bool jump = false;
	bool crouch = false;
	bool isMovement;
	
	// Update is called once per frame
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
			} else if (Input.GetButtonUp("Crouch"))
			{
				crouch = false;
				Debug.Log("crouch");
			}
		}

		if(SprintByDef == false)
        {
            if (Input.GetKeyDown(KeyCode.LeftShift)) // Sprint
            {
                runSpeed = 30;
            }
            if(Input.GetKey(KeyCode.LeftShift) == false) // Walk
            {
                runSpeed = 20;
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.LeftShift)) // Sprint
            {
                runSpeed = 20;
            }
            if(Input.GetKey(KeyCode.LeftShift) == false) // Walk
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
		// Move our character
		controller.Move(horizontalMove * Time.fixedDeltaTime, crouch, jump);
		jump = false;
	}
}
