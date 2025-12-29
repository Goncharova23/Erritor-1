using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScannableObject : MonoBehaviour
{
    [Header("Scan Info")]
    public string objectID;
    public string objectName;
    [TextArea(3, 5)]
    public string scanDescription;
    public string scanCategory;

    [Header("Visual Feedback")]
    public Color scanColor = Color.blue;
    public ParticleSystem scanEffect;

    void Start()
    {
        if (string.IsNullOrEmpty(objectID))
        {
            objectID = $"{objectName}_{GetInstanceID()}";
        }
    }

    public void OnScanned()
    {
        if (scanEffect != null)
        {
            Instantiate(scanEffect, transform.position, Quaternion.identity);
        }

        StartCoroutine(HighlightObject());
    }

    private System.Collections.IEnumerator HighlightObject()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        Color originalColor = spriteRenderer.color;

        spriteRenderer.color = scanColor;
        yield return new WaitForSeconds(1f);
        spriteRenderer.color = originalColor;
    }


    void Update()
    {
        
    }
}
