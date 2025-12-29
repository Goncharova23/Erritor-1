using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    public Transform[] layers;
    public float[] parallaxSpeeds;
    private Transform cam;
    private Vector3 lastCamPos;

 
    void Start()
    {
        cam = Camera.main.transform;
        lastCamPos = cam.position;
        
    }

    
    void Update()
    {
        for (int i = 0; i < layers.Length; i++)
        {
            if (layers[i] != null)
            {
                Vector3 delta = cam.position - lastCamPos;
                layers[i].position += new Vector3(delta.x * parallaxSpeeds[i], delta.y * parallaxSpeeds[i], 0);
            }
        }
        lastCamPos = cam.position;

    }
}
