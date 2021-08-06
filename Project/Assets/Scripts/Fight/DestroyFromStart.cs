using UnityEngine;

public class DestroyFromStart : MonoBehaviour
{
    [SerializeField] private float destroyTimer;

    private void Start()
    {
        Destroy(gameObject, destroyTimer);
    }
}
