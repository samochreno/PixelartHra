using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoSpriteSorter : MonoBehaviour
{
    [SerializeField] private bool movingObject = false;
    private SpriteRenderer spriteRenderer;
    
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        SortBasedOnY();
    }
    
    private void Update()
    {
        if(movingObject == true) SortBasedOnY();
    }

    private void SortBasedOnY()
    {
        float bottom = spriteRenderer.bounds.min.y;
        spriteRenderer.sortingOrder = (int)(bottom * -100);
    }
}
