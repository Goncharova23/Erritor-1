using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerryAnimation : MonoBehaviour
{
    [Header("Body Parts References")]
    public SpriteRenderer bodyRenderer;
    public SpriteRenderer headRenderer;
    public SpriteRenderer eyesRenderer;
    public SpriteRenderer armLeftRenderer;
    public SpriteRenderer armRightRenderer;
    public SpriteRenderer hipLeftRenderer;
    public SpriteRenderer hipRightRenderer;
    public SpriteRenderer legLeftRenderer;
    public SpriteRenderer legRightRenderer;

    [Header("Idle Sprites")]
    public Sprite bodyIdle;
    public Sprite headIdle;
    public Sprite eyesIdle;
    public Sprite armLeftIdle;
    public Sprite armRightIdle;
    public Sprite hipLeftIdle;
    public Sprite hipRightIdle;
    public Sprite legLeftIdle;
    public Sprite legRightIdle;

    [Header("Idle Animation Settings")]
    public float breatheSpeed = 2f;
    public float breatheAmount = 0.03f;
    public float blinkInterval = 3f;
    public float blinkRandomness = 1f;

    [Header("Direction Settings")]
    public bool isFacingRight = true;

    
    private Animator animator;
    private Vector3 bodyStartPos;
    private Vector3 headStartPos;
    private float blinkTimer;

    void Start()
    {
        
        animator = GetComponent<Animator>();

        SaveStartPositions();
        ResetBlinkTimer();

   
      
    }

    void Update()
    {
      
        if (ShouldPlayIdleAnimation())
        {
            HandleSpriteFlip();
            AnimateBreathing();
            HandleBlinking();
           
        }
        else
        {
           
            ResetBreathing();
        }
    }



    bool ShouldPlayIdleAnimation()
    {
       
        if (animator != null)
        {
           
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            return stateInfo.IsName("Idle") || !animator.enabled;
        }

        
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            return Mathf.Abs(rb.velocity.x) < 0.1f && Mathf.Abs(rb.velocity.y) < 0.1f;
        }

        return true;
    }

    void HandleSpriteFlip()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");

        
        if (horizontal != 0)
        {
            bool shouldFaceRight = horizontal > 0;

            if (shouldFaceRight != isFacingRight)
            {
                FlipAllSprites(!shouldFaceRight);
                isFacingRight = shouldFaceRight;
            }
        }
    }

    void FlipAllSprites(bool flip)
    {
        if (bodyRenderer != null) bodyRenderer.flipX = flip;
        if (headRenderer != null) headRenderer.flipX = flip;
        if (eyesRenderer != null) eyesRenderer.flipX = flip;
        if (armLeftRenderer != null)
        {
            armLeftRenderer.flipX = flip;
            armLeftRenderer.sortingOrder = flip ? 1 : -1;
        }
        if (armRightRenderer != null)
        {
            armRightRenderer.flipX = flip;
            armRightRenderer.sortingOrder = flip ? -1 : 1;
        }
        if (hipLeftRenderer != null) hipLeftRenderer.flipX = flip;
        if (hipRightRenderer != null) hipRightRenderer.flipX = flip;
        if (legLeftRenderer != null) legLeftRenderer.flipX = flip;
        if (legRightRenderer != null) legRightRenderer.flipX = flip;
    }

    

    

    void HandleBlinking()
    {
        blinkTimer -= Time.deltaTime;

        if (blinkTimer <= 0)
        {
            StartCoroutine(BlinkEyes());
            ResetBlinkTimer();
        }
    }

    void ResetBlinkTimer()
    {
        blinkTimer = blinkInterval + Random.Range(-blinkRandomness, blinkRandomness);
    }

    System.Collections.IEnumerator BlinkEyes()
    {
        if (eyesRenderer != null)
        {
            eyesRenderer.enabled = false;
            yield return new WaitForSeconds(0.1f);
            eyesRenderer.enabled = true;
        }
    }

    void AnimateBreathing()
    {
        float breathe = Mathf.Sin(Time.time * breatheSpeed) * breatheAmount;

        if (bodyRenderer != null)
            bodyRenderer.transform.localPosition = bodyStartPos + new Vector3(0, breathe, 0);

        if (headRenderer != null)
            headRenderer.transform.localPosition = headStartPos + new Vector3(0, breathe, 0);
    }

    void ResetBreathing()
    {
        if (bodyRenderer != null)
            bodyRenderer.transform.localPosition = bodyStartPos;
        if (headRenderer != null)
            headRenderer.transform.localPosition = headStartPos;
    }

   

    void SaveStartPositions()
    {
        if (bodyRenderer != null)
            bodyStartPos = bodyRenderer.transform.localPosition;
        if (headRenderer != null)
            headStartPos = headRenderer.transform.localPosition;
    }

    
    //public void ForceIdleState()
    //{
    //    if (bodyRenderer != null)
    //        bodyRenderer.transform.localPosition = bodyStartPos;
    //    if (headRenderer != null)
    //        headRenderer.transform.localPosition = headStartPos;

        
    //    if (eyesRenderer != null)
    //        eyesRenderer.enabled = true;
    //}

    [ContextMenu("Auto Find All Body Parts")]
    void AutoFindAllBodyParts()
    {
        Transform terry = transform.Find("Terry");
        if (terry != null)
        {
            bodyRenderer = terry.Find("Body")?.GetComponent<SpriteRenderer>();
            headRenderer = terry.Find("Head")?.GetComponent<SpriteRenderer>();
            eyesRenderer = terry.Find("Eyes")?.GetComponent<SpriteRenderer>();
            armLeftRenderer = terry.Find("Arm_Left")?.GetComponent<SpriteRenderer>();
            armRightRenderer = terry.Find("Arm_Right")?.GetComponent<SpriteRenderer>();
            hipLeftRenderer = terry.Find("Hip_Left")?.GetComponent<SpriteRenderer>();
            hipRightRenderer = terry.Find("Hip_Right")?.GetComponent<SpriteRenderer>();
            legLeftRenderer = terry.Find("Leg_Left")?.GetComponent<SpriteRenderer>();
            legRightRenderer = terry.Find("Leg_Right")?.GetComponent<SpriteRenderer>();
        }
        Debug.Log("Idle animation body parts auto-assigned!");
    }




}

  
