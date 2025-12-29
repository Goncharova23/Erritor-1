using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrapplingHook : MonoBehaviour
{
    [Header("Grappling Hook Settings")]
    public float hookRange = 8f;
    public float hookSpeed = 15f;
    public LayerMask hookLayerMask;

    [Header("References")]
    private Rigidbody2D rb;
    private LineRenderer lineRenderer;
    private Transform playerTransform;

    
    private bool isHookActive = false;
    private Vector2 hookTarget;
    private bool isAbilityReady = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerTransform = transform;
        SetupLineRenderer();
    }

    public void ActivateGrapple()
    {
        if (!isAbilityReady || isHookActive) return;

        Vector2 direction = GetPlayerFacingDirection();
        Vector2 origin = (Vector2)playerTransform.position + direction * 0.5f;

        RaycastHit2D hit = Physics2D.Raycast(origin, direction, hookRange, hookLayerMask);

        if (hit.collider != null)
        {
            StartGrapple(hit.point);
        }
        else
        {
            Debug.Log("No surface found for grappling hook");
        }
    }

    public void CancelGrapple()
    {
        if (isHookActive)
        {
            EndGrapple();
        }
    }

    void StartGrapple(Vector2 target)
    {
        isHookActive = true;
        isAbilityReady = false;
        hookTarget = target;

        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, playerTransform.position);
        lineRenderer.SetPosition(1, hookTarget);

        Debug.Log("Grapple started to: " + target);
        StartCoroutine(GrappleMovement());
    }

    IEnumerator GrappleMovement()
    {
        Vector2 startPosition = playerTransform.position;
        float journey = 0f;

        while (journey < 1f && isHookActive)
        {
            journey += Time.deltaTime * hookSpeed;
            rb.MovePosition(Vector2.Lerp(startPosition, hookTarget, journey));

            lineRenderer.SetPosition(0, playerTransform.position);
            yield return null;
        }

        EndGrapple();
    }

    void EndGrapple()
    {
        isHookActive = false;
        isAbilityReady = true;
        lineRenderer.enabled = false;
        Debug.Log("Grapple ended");
    }

    Vector2 GetPlayerFacingDirection()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        return spriteRenderer != null && spriteRenderer.flipX ? Vector2.left : Vector2.right;
    }

    void SetupLineRenderer()
    {
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.gray;
        lineRenderer.endColor = Color.gray;
        lineRenderer.enabled = false;
    }



void Update()
    {
        
    }
}
