using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class Parallax : MonoBehaviour
{
    [System.Serializable]
    class Layer
    {
        public GameObject sprite;
        public float parallaxValue;
    }

    [SerializeField] Layer[] layers;
    [SerializeField] CinemachineVirtualCamera cam;
    [SerializeField] float startPositionX;
    float travel()
    {
        return Camera.main.transform.position.x - startPositionX;
    }

    void Awake()
    {
        Disable();
    }

    void FixedUpdate()
    {
        foreach(Layer layer in layers)
        {
            layer.sprite.transform.position = new Vector3(startPositionX + travel() * layer.parallaxValue, layer.sprite.transform.position.y, 0);
            layer.sprite.GetComponent<PixelSnapper>().PixelSnap();
        }
    }

    void Update()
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
