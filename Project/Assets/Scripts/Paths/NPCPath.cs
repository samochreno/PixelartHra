using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class NPCPath : MonoBehaviour 
{
    Animator anim;
    [SerializeField] GameManager gameManager;
    [SerializeField] PlayerController playerController;
    [SerializeField] float speed;
    [SerializeField] Vector3 target1, target2;
    Vector3 dirNormalized1, dirNormalized2;
    bool point1, point2;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void FixedUpdate() 
    {
        if(point1 == true)
        {
            if(Vector3.Distance(target1, transform.position) <= 0.1)
            {
                point1 = false;
                point2 = true;
                dirNormalized2 = (target2 - transform.position).normalized;
                anim.SetFloat("Horizontal", dirNormalized2.x);
                anim.SetFloat("Vertical", dirNormalized2.y);
            }
            else
            {
                transform.position = transform.position + dirNormalized1 * speed * Time.deltaTime;
            }
        }
        else if(point2 == true)
        {
            if(Vector3.Distance(target2, transform.position) <= 0.1)
            {
                point2 = false;
                EndPath();
            }
            else
            {
                transform.position = transform.position + dirNormalized2 * speed * Time.deltaTime;
            }
        }
    }
    
    [YarnCommand("npcpathstart")]
    public void NPCPathStart()
    {
        point1 = true;
        dirNormalized1 = (target1 - transform.position).normalized;
        anim.SetFloat("Horizontal", dirNormalized1.x);
        anim.SetFloat("Vertical", dirNormalized1.y);
        anim.SetBool("isMoving", true);
        playerController.StopMovement();
        Global.isInCutscene = true;
    }

    void EndPath()
    {
        anim.SetBool("isMoving", false);
        Global.isInCutscene = false;
        playerController.StartMovement();
        GetComponent<NPCScript>().PixelSnap();
    }
}
