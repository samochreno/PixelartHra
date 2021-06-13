using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TiredBarAnimation : MonoBehaviour
{
    [SerializeField] Image[] tiredBarImages;

    void TiredBarOff()
    {
        foreach(Image image in tiredBarImages)
        {
            image.enabled = false;
        }
    }

    public void StartAnimation()
    {
        GetComponent<Animator>().SetTrigger("Animation");
    }
}
