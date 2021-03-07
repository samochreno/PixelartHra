using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractRefresh : MonoBehaviour // Stupid bugfix but works fine for now
{
    [SerializeField] GameObject interact;

    void Start()
    {
        StartCoroutine(Co1());
    }
    IEnumerator Co1()
    {
        yield return new WaitForSeconds(0.001f);
        interact.SetActive(true);
        StartCoroutine(Co2());
    }
    IEnumerator Co2()
    {
        yield return new WaitForSeconds(0.1f);
        interact.SetActive(false);
        StartCoroutine(Co1());
    }
}
