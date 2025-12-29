using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Jump Settings")]
    public float jumpForce = 10f;
    public float jumpCooldown = 0.5f;
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.15f;

    public float minimumTimeBetweenJumps = 0.3f;

    private float lastJumpTime = 0f;
    private float lastGroundedTime = 0f;
    private float jumpBufferTimer = 0f;

    private float lastSuccessfulJumpTime = 0f;
    private bool jumpInputThisFrame = false;

    [Header("Ground Detection")]
    public float groundCheckDistance = 0.6f;
    public LayerMask groundLayerMask;

    [Header("Animation Parameters")]
    [SerializeField] private string jumpTrigger = "JumpTrigger";
    [SerializeField] private float jumpAnimationHoldFrame = 0.4f;

    [Header("Input")]
    public PlayerInputAction playerInputAction;

    [Header("Sprite Renderers")]
    public SpriteRenderer mainSpriteRenderer;

    [Header("Animator Reference")]
    [SerializeField] private Animator animator;

    
    private readonly string SPEED_PARAM = "Speed";
    private readonly string GROUNDED_PARAM = "IsGrounded";
    private readonly string JUMP_TRIGGER = "JumpTrigger";

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    public bool isGrounded;
    private Vector2 moveInput;
    private bool isFacingRight = true;



    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        animator = GetComponent<Animator>();

        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer not found on Player!");
        }

        if (animator == null)
        {
            animator = GetComponent<Animator>();
            if (animator == null)
            {
                Debug.LogError("Animator не найден! Добавьте компонент Animator к игроку.");
                enabled = false; 
                return;
            }
        }

        //Debug.Log($"Animator готов: {animator.gameObject.name}");

        playerInputAction = new PlayerInputAction();

        if (SimpleSaveSystem.HasSaveData())
        {
            
            Vector3 savedPosition = SimpleSaveSystem.GetLastSavePosition();
            transform.position = savedPosition;

            
            int savedHealth = SimpleSaveSystem.LoadPlayerHealth();
            Destructible destructible = GetComponent<Destructible>();
            if (destructible != null)
            {
                destructible.currentHealth = savedHealth;
            }

            //Debug.Log("Game loaded from save");
        }

    }

    private void OnEnable()
    {
        playerInputAction.Player.Enable();

        playerInputAction.Player.Move.performed += OnMove;
        playerInputAction.Player.Move.canceled += OnMove;
        playerInputAction.Player.Jump.performed += OnJump;


    }

    private void OnDisable()
    {
        playerInputAction.Player.Move.performed -= OnMove;
        playerInputAction.Player.Move.canceled -= OnMove;
        playerInputAction.Player.Jump.performed -= OnJump;


        playerInputAction.Player.Disable();
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        //Debug.Log($"Move input received: {moveInput}");
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, 0);
        rb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);

        isGrounded = false;
        //Debug.Log($"JUMP! Force: {jumpForce}, New Velocity: {rb.velocity}");

        //rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        //isGrounded = false;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            jumpInputThisFrame = true;
            jumpBufferTimer = jumpBufferTime;
            //Debug.Log("Jump input registered");

        }
    }

    void Move()
    {
        Vector2 movement = new Vector2(moveInput.x * moveSpeed, rb.velocity.y);
        rb.velocity = movement;
    }
    void CheckGrounded()
    {

        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            groundCheckDistance,
            groundLayerMask
        );

        //Debug.Log($"GroundCheck - LayerMask: {groundLayerMask.value}, Hit: {hit.collider != null}");

        bool wasGrounded = isGrounded;
        isGrounded = hit.collider != null;


        //Debug.DrawRay(transform.position, Vector2.down * groundCheckDistance,
                     //isGrounded ? Color.green : Color.red);

        if (isGrounded && !wasGrounded)
            Debug.Log("Landed on ground!");
        else if (!isGrounded && wasGrounded)
            Debug.Log("Left ground!");
    }
    void Update()
    {
        CheckGrounded();
        Move();
        //UpdateColor();
        UpdateFacingDirection();


        UpdateAnimations();
        //Debug.Log($"Update - MoveInput: {moveInput}, Grounded: {isGrounded}");

        if (jumpBufferTimer > 0)
        {
            jumpBufferTimer -= Time.deltaTime;
        }

        bool canProcessJump = CanProcessJumpInput();

        if (canProcessJump && (jumpInputThisFrame || jumpBufferTimer > 0))
        {
            TryToJump();
        }

        
        jumpInputThisFrame = false;

        if (isGrounded)
        {
            lastGroundedTime = Time.time;
        }
    }

    bool CanProcessJumpInput()
    {

        if (Time.time - lastSuccessfulJumpTime < minimumTimeBetweenJumps)
        {
            //Debug.Log($"HARD LIMIT: Wait {(minimumTimeBetweenJumps - (Time.time - lastSuccessfulJumpTime)):F2}s");
            return false;
        }


        if (Time.time - lastJumpTime < jumpCooldown)
        {
            //Debug.Log($"Cooldown: Wait {(jumpCooldown - (Time.time - lastJumpTime)):F2}s");
            return false;
        }

        return true;
    }

    void TryToJump()
    {
        bool wasGroundedRecently = Time.time - lastGroundedTime <= coyoteTime;
        bool canJump = (isGrounded || wasGroundedRecently);

        //Debug.Log($"TryToJump: Grounded={isGrounded}, Recently={wasGroundedRecently}, CanJump={canJump}");

        if (canJump)
        {

            lastJumpTime = Time.time;
            lastSuccessfulJumpTime = Time.time;
            jumpBufferTimer = 0f;

            Jump();

            
            if (animator != null)
            {
                animator.SetTrigger(JUMP_TRIGGER);
            }

            //Debug.Log("=== JUMP SUCCESS ===");
        }
        else
        {
            //Debug.Log("Jump failed: not grounded, keeping buffer");

        }


    }

    void UpdateAnimations()
    {
        if (animator != null)
        {
            animator.SetFloat(SPEED_PARAM, Mathf.Abs(moveInput.x));
            animator.SetBool(GROUNDED_PARAM, isGrounded);
            //animator.SetFloat("Speed", Mathf.Abs(moveInput.x));
            //animator.SetBool("IsGrounded", isGrounded);



            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

            if (state.IsName("Jump"))
            {

                if (!isGrounded)
                {
                    float normalizedTime = state.normalizedTime;


                    if (normalizedTime > 0.15f && normalizedTime < 0.8f)
                    {

                        animator.Play("Jump", 0, jumpAnimationHoldFrame);
                        //Debug.Log($"Holding jump animation at frame: {jumpAnimationHoldFrame}");
                    }
                }
            }

        }
    }

    void UpdateFacingDirection()
    {
        if (Mathf.Abs(moveInput.x) > 0.1f)
        {
            bool shouldFaceRight = moveInput.x > 0;
            if (shouldFaceRight != isFacingRight)
            {
                
                float currentYScale = transform.localScale.y;
                float currentZScale = transform.localScale.z;

                transform.localScale = new Vector3(
                    shouldFaceRight ? -0.1476f : 0.1494f, 
                    currentYScale, 
                    currentZScale  
                );

                isFacingRight = shouldFaceRight;
            }
        }



       
    }
}

    






