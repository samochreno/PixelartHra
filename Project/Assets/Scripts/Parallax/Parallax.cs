using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class Parallax : MonoBehaviour
{
    [System.Serializable]
    public class Layer
    {
        public GameObject sprite;
        public float parallaxValue;
    }

    [SerializeField] private Layer[] layers;
    [SerializeField] private CinemachineVirtualCamera cam;
    [SerializeField] private float startPositionX;

    private float travel()
    {
        return Camera.main.transform.position.x - startPositionX;
    }

    private void Awake()
    {
        Disable();
    }

    private void FixedUpdate()
    {
        foreach(Layer layer in layers)
        {
            layer.sprite.transform.position = new Vector3(startPositionX + travel() * layer.parallaxValue, layer.sprite.transform.position.y, 0);
            layer.sprite.GetComponent<PixelSnapper>().PixelSnap();
        }
    }

    private void Update()
    {
        foreach(Layer layer in layers)
        {
            layer.sprite.GetComponent<PixelSnapper>().PixelSnap();
        }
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
