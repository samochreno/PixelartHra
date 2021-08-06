using UnityEngine;

public class AutoSpriteSorter : MonoBehaviour
{
    [SerializeField] private bool movingObject = false;
    private SpriteRenderer spriteRenderer;
    
    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        SortBasedOnY();
    }
    
    private void Update()
    {
        if(movingObject == true) SortBasedOnY();
    }

    private void SortBasedOnY()
    {
        var bottom = spriteRenderer.bounds.min.y;
        spriteRenderer.sortingOrder = (int)(bottom * -100);
    }
}
