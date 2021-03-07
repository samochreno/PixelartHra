using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoSpriteSorter : MonoBehaviour
{
    [SerializeField]
    private bool movingObject = false;
    private SpriteRenderer spriteRenderer;
    
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        sortBasedOnY();
    }
    
    void Update()
    {
        if (movingObject)
            sortBasedOnY();
    }

    private void sortBasedOnY()
    {
        var bottom = spriteRenderer.bounds.min.y;
        spriteRenderer.sortingOrder = (int)(bottom * -100);
    }
}
