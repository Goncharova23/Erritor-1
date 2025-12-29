using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SymbioticSpiderAI : MonoBehaviour
{
    [Header("Основные настройки")]
    public float patrolSpeed = 1.5f;
    public float timeBetweenTurns = 3f;

    [Header("Компоненты")]
    public Destructible destructible;
    private Rigidbody2D rb;
    private Animator animator;

    [Header("Атака")]
    public float attackCooldown = 2f;
    public float chargeTime = 0.6f;
    public float shotTime = 0.2f;
    public int beamDamage = 20;

    [Header("Обнаружение")]
    public float detectionRange = 6f;
    public float attackRange = 4f;
    public LayerMask playerLayer;
    public LayerMask groundLayer;
    public Transform eyes;

    [Header("Эффекты")]
    public ParticleSystem eyeChargeParticles;
    public ParticleSystem laserBeamParticles;

    [Header("Визуальные")]
    public SpriteRenderer spriteRenderer;
    public bool useFlipX = false;// true = flipX, false = rotation

    [Header("Настройки scale")]
    public float spriteScaleX = 0.3361f; 
    public float spriteScaleY = 0.3299f;
    public float spriteScaleZ = 1f;

    // Состояния
    private enum SpiderState { Patrolling, Charging, Shooting, Cooldown }
    private SpiderState currentState = SpiderState.Patrolling;

    // Движение
    private bool movingRight = true;
    private bool canAttack = true;
    private float attackTimer = 0f;
    private float turnTimer = 0f;
    private Transform playerTarget;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        destructible = GetComponent<Destructible>();

        if (eyes == null) eyes = transform;

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        
        transform.localScale = new Vector3(spriteScaleX, spriteScaleY, spriteScaleZ);
    }

    void Start()
    {
        UpdateVisualDirection();
    }

    void Update()
    {
        if (destructible != null && !destructible.IsAlive())
        {
            rb.velocity = Vector2.zero;
            return;
        }

        
        if (!canAttack)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f) canAttack = true;
        }

       
        if (currentState == SpiderState.Patrolling)
        {
            
            turnTimer += Time.deltaTime;
            if (turnTimer >= timeBetweenTurns)
            {
                TurnAround();
                turnTimer = 0f;
            }

            
            if (canAttack)
            {
                CheckForPlayer();
            }
        }
        else
        {
            turnTimer = 0f;
        }

        
        UpdateAnimations();

        
        Vector3 currentPos = transform.position;
        if (currentPos.z != 0)
        {
            transform.position = new Vector3(currentPos.x, currentPos.y, 0);
        }
    }

    void FixedUpdate()
    {
        if (destructible != null && !destructible.IsAlive()) return;

        if (currentState == SpiderState.Patrolling)
        {
            float moveDirection = movingRight ? 1f : -1f;
            rb.velocity = new Vector2(moveDirection * patrolSpeed, rb.velocity.y);
        }
        else
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }
    }

   

    void TurnAround()
    {
        //Debug.Log("=== ПАТРУЛИРОВАНИЕ: РАЗВОРОТ ===");

        
        movingRight = !movingRight;

        
        UpdateVisualDirection();

        //Debug.Log($"Теперь movingRight = {movingRight}");
    }

    void UpdateVisualDirection()
    {
        

        Vector3 originalScale = transform.localScale;

       
        float absScaleX = Mathf.Abs(originalScale.x);

        if (movingRight)
        {
           
            transform.localScale = new Vector3(-absScaleX, originalScale.y, originalScale.z);
        }
        else
        {
            
            transform.localScale = new Vector3(absScaleX, originalScale.y, originalScale.z);
        }


        
    }

    void FaceTarget()
    {
        if (playerTarget == null) return;

       

        float playerX = playerTarget.position.x;
        float spiderX = transform.position.x;

        bool needToFaceRight = playerX > spiderX; 

        
        if (needToFaceRight != movingRight)
        {
            //Debug.Log("ПОВОРАЧИВАЕМСЯ К ИГРОКУ!");
            movingRight = needToFaceRight;
            UpdateVisualDirection();
        }
    }

   

   
    void CheckForPlayer()
    {
        Collider2D player = Physics2D.OverlapCircle(transform.position, detectionRange, playerLayer);
        if (player != null)
        {
            playerTarget = player.transform;

            
            Vector2 dir = (playerTarget.position - eyes.position).normalized;
            RaycastHit2D hit = Physics2D.Raycast(eyes.position, dir, detectionRange,
                groundLayer | playerLayer);

            if (hit.collider != null && hit.collider.CompareTag("Player"))
            {
                float dist = Vector2.Distance(transform.position, playerTarget.position);
                if (dist <= attackRange)
                {
                    //Debug.Log("Игрок обнаружен в зоне атаки!");
                    FaceTarget();
                    StartAttack();
                }
            }
        }
    }

    void StartAttack()
    {
        if (currentState != SpiderState.Patrolling || !canAttack) return;

        currentState = SpiderState.Charging;
        StartCoroutine(AttackSequence());
    }

    IEnumerator AttackSequence()
    {
        FaceTarget();
        
        if (animator != null) animator.SetBool("isAiming", true);
        if (eyeChargeParticles != null) eyeChargeParticles.Play();

        yield return new WaitForSeconds(chargeTime);

        
        currentState = SpiderState.Shooting;
        if (laserBeamParticles != null && playerTarget != null)
        {
            Vector2 dir = (playerTarget.position - transform.position).normalized;
            laserBeamParticles.transform.right = dir;
            laserBeamParticles.Play();

            
            RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, attackRange,
                LayerMask.GetMask("Player", "Ground"));

            if (hit.collider != null && hit.collider.CompareTag("Player"))
            {
                Destructible player = hit.collider.GetComponent<Destructible>();
                if (player != null) player.TakeDamage(beamDamage, gameObject);
            }
        }

        yield return new WaitForSeconds(shotTime);

        
        if (eyeChargeParticles != null) eyeChargeParticles.Stop();
        if (laserBeamParticles != null) laserBeamParticles.Stop();
        if (animator != null) animator.SetBool("isAiming", false);

        StartCooldown();
    }

    void StartCooldown()
    {
        currentState = SpiderState.Cooldown;
        canAttack = false;
        attackTimer = attackCooldown;

        Invoke("ReturnToPatrol", attackCooldown);
    }

    void ReturnToPatrol()
    {
        currentState = SpiderState.Patrolling;
        playerTarget = null;
    }

    void UpdateAnimations()
    {
        if (animator == null) return;

        bool isMoving = currentState == SpiderState.Patrolling && Mathf.Abs(rb.velocity.x) > 0.1f;
        animator.SetBool("isWalking", isMoving);
        animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));

        animator.SetBool("isAiming", currentState == SpiderState.Charging ||
                                     currentState == SpiderState.Shooting);
    }

   
    //void OnGUI()
    //{
    //    GUIStyle style = new GUIStyle();
    //    style.fontSize = 16;
    //    style.normal.textColor = Color.white;

    //    string flipInfo = spriteRenderer != null ?
    //        $"flipX={spriteRenderer.flipX}" : "spriteRenderer=null";

    //    string info =
    //        $"Паук:\n" +
    //        $"movingRight: {movingRight}\n" +
    //        $"State: {currentState}\n" +
    //        $"{flipInfo}\n" +
    //        $"Velocity X: {rb.velocity.x:F2}\n" +
    //        $"Player: {(playerTarget != null ? "есть" : "нет")}";

    //    GUI.Label(new Rect(10, 10, 300, 150), info, style);
    //}

    void OnDrawGizmosSelected()
    {
        if (eyes == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        
        Gizmos.color = Color.blue;
        Vector3 lookDir = movingRight ? Vector3.right : Vector3.left;
        Gizmos.DrawRay(transform.position, lookDir * 1f);
    }
}



