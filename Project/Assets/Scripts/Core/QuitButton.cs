using UnityEngine;

public class QuitButton : MonoBehaviour
{
    private float startTime;
    private float timer;
    [SerializeField] private Animator quitting;

    private void Update()
    {
        if(Global.inventory != null && Global.inventory.isBindingButton == true) return;

        if(Global.inputManager.GetKeyDown("Quit"))
        {
            startTime = Time.time;
            timer = startTime;
        }

        if(Global.inputManager.GetKey("Quit"))
        {
            timer += Time.deltaTime;

            if(timer > (startTime + Global.appQuitTime))
            {
                Application.Quit();
                Debug.Log("Application was quit");
            }
        }
        
        quitting.SetBool("Holding", Global.inputManager.GetKey("Quit"));
    }
}
