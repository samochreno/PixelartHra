using UnityEngine;

public class Parallax : MonoBehaviour
{
    [System.Serializable]
    private class Layer
    {
        public GameObject sprite;
        public float parallaxValue;
        [HideInInspector] public PixelSnapper pixelSnapper;
    }

    [SerializeField] private Layer[] layers;
    private float startPositionX;

    private void Awake()
    {
        startPositionX = layers[0].sprite.transform.position.x;

        Disable();

        foreach(Layer layer in layers)
        {
            layer.pixelSnapper = layer.sprite.AddComponent<PixelSnapper>();
        }
    }

    private void FixedUpdate()
    {
        foreach(Layer layer in layers)
        {
            layer.sprite.transform.position = new Vector3(startPositionX + GetTravel() * layer.parallaxValue, layer.sprite.transform.position.y, 0);
            layer.pixelSnapper.PixelSnap();
        }
    }

    private void Update()
    {
        foreach(Layer layer in layers)
        {
            layer.pixelSnapper.PixelSnap();
        }
    }

    private float GetTravel()
    {
        return Camera.main.transform.position.x - startPositionX;
    }

    public void Disable()
    {
        foreach(Layer layer in layers)
        {
            layer.sprite.SetActive(false);
        }
    }

    public void Enable()
    {
        foreach(Layer layer in layers)
        {
            layer.sprite.SetActive(true);
        }
    }
}
