using UnityEngine;

public class EnableDialogueZones : MonoBehaviour
{
    private void Awake()
    {
        foreach(Transform child in transform)
        {
            child.gameObject.SetActive(true);
        }
    }
}
