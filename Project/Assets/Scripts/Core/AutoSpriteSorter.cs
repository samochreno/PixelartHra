using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoSpriteSorter : MonoBehaviour
{
    [SerializeField]
    bool movingObject = false;
    SpriteRenderer spriteRenderer;
    
    void Awake()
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

    void sortBasedOnY()
    {
        var bottom = spriteRenderer.bounds.min.y;
        spriteRenderer.sortingOrder = (int)(bottom * -100);
    }
}
