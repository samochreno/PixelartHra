using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class NPCPath : MonoBehaviour 
{
    Animator anim;
    [SerializeField] float speed;
    [SerializeField] Vector3 target1, target2;
    Vector3 dirNormalized1, dirNormalized2;
    int point;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void FixedUpdate() 
    {
        if(point == 1)
        {
            if(Vector3.Distance(target1, transform.position) <= 0.2)
            {
                point = 2;
                dirNormalized2 = (target2 - transform.position).normalized;
                anim.SetFloat("Horizontal", dirNormalized2.x);
                anim.SetFloat("Vertical", dirNormalized2.y);
            }
            else
            {
                transform.position = transform.position + dirNormalized1 * speed * Time.deltaTime;
            }
        }
        else if(point == 2)
        {
            if(Vector3.Distance(target2, transform.position) <= 0.2)
            {
                point = 0;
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
        point = 1;
        dirNormalized1 = (target1 - transform.position).normalized;
        anim.SetFloat("Horizontal", dirNormalized1.x);
        anim.SetFloat("Vertical", dirNormalized1.y);
        anim.SetBool("isMoving", true);
        Global.playerController.StopMovement();
        Global.gameState = GameState.Cutscene;
    }

// pixelsnapper pridat, kuknut co su namespacy, wyhonit si

    void EndPath() 
    {
        anim.SetBool("isMoving", false);
        Global.gameState = GameState.Level;
        Global.playerController.StartMovement();
    }
}
