using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combo Settings")]
    public int maxCombo = 2;
    public float comboResetTime = 1.0f;
    public float comboWindow = 0.3f;

    [Header("Attack Settings")]
    public Vector2 attackOffset = new Vector2(0.5f, 0f);
    public LayerMask enemyLayer;
    public LayerMask destructibleLayer;
    public bool canBreakObjects = true;

    [Header("Attack Damage")]
    public int[] attackDamage = { 10, 20 };       
    public int[] objectDamage = { 30, 60 };      
    public float[] attackRange = { 1.0f, 1.5f };  

    [Header("Visual Effects")]
    public GameObject hitEffect1;
    public GameObject hitEffect2;
    public GameObject breakEffect1;
    public GameObject breakEffect2;


    [Header("References")]
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Destructible playerDestructible;
    private CameraShake cameraShake;

    [Header("Input")]
    public PlayerInputAction playerInputAction;


    private int currentCombo = 0;
    private float lastAttackTime = 0f;
    private bool isAttacking = false;
    private bool canCombo = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerDestructible = GetComponent<Destructible>();
        cameraShake = GetComponent<CameraShake>() ?? FindObjectOfType<CameraShake>();
        playerInputAction = new PlayerInputAction();

        playerInputAction.Player.Attack.performed += OnAttackInput;

        if (attackDamage == null || attackDamage.Length == 0)
        {
            attackDamage = new int[] { 10, 20 };
            objectDamage = new int[] { 30, 60 };
            attackRange = new float[] { 1.0f, 1.5f };
        }
    }

    void OnEnable()
    {
        if (playerInputAction != null)
        {
            playerInputAction.Enable();
            playerInputAction.Player.Attack.performed += OnAttackInput;
        }
    }

    void OnDisable()
    {
        if (playerInputAction != null)
        {
            playerInputAction.Player.Attack.performed -= OnAttackInput;
            playerInputAction.Disable();
        }
    }

    void OnAttackInput(InputAction.CallbackContext context)
    {
        Debug.Log($"INPUT SYSTEM: {context.phase}");
        if (context.performed)
        {
           // Debug.Log(" INPUT SYSTEM âûçâàë Attack()");
            //Attack(); 
            

        }
    }

    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.F))
        //{
        //    Debug.Log("F íàæàòà - ïðÿìîé âûçîâ Attack()");
        //    Attack();
        //}

        if (Input.GetKeyDown(KeyCode.F))
        {
            //Debug.Log(" ÊËÀÂÈØÀ F ÍÀÆÀÒÀ!");
            //SimpleTestAttack();
            Attack();
        }


        if (Input.GetKeyDown(KeyCode.JoystickButton2)) // West button
        {
            //Debug.Log(" ÃÅÉÌÏÀÄ ÊÍÎÏÊÀ ÍÀÆÀÒÀ!");
            Attack();
            //SimpleTestAttack();
          
        }
        //DebugAttackState();




        if (Time.time - lastAttackTime > comboResetTime && currentCombo > 0)
        {
            ResetCombo();
        }

        
    }

    
        

    public void Attack()
    {
        
        if (!playerDestructible.IsAlive()) return;


        if (!isAttacking)
        {
            StartCombo();
        }

        else if (canCombo && currentCombo < maxCombo)
        {
            ContinueCombo();
        }

        else
        {
            //Debug.Log("Attack input ignored - not in combo window");
            return;
        }

        lastAttackTime = Time.time;
    }

    void StartCombo()
    {
        currentCombo = 1;
        isAttacking = true;
        canCombo = true;

       
        animator.SetTrigger("Attack1");
        animator.SetBool("IsAttacking", true);

        ///Debug.Log("Combo started: Attack1");

        Invoke("CheckFirstAttackHit", 0.3f);
    }

    void ContinueCombo()
    {
        currentCombo = 2;
        canCombo = false; 

        
        animator.SetTrigger("Attack2");

        //Debug.Log("Combo continued: Attack2");

        Invoke("CheckSecondAttackHit", 0.4f);
    }

    void CheckFirstAttackHit()
    {
        //Debug.Log("CheckFirstAttackHit âûçâàí");
        OnAttackHit();
    }

    void CheckSecondAttackHit()
    {
        //Debug.Log("CheckSecondAttackHit âûçâàí");
        OnAttack2Hit();
    }



    public void OnAttackHit()
    {
        if (currentCombo != 1) return;

        int damage = attackDamage.Length > 0 ? attackDamage[0] : 10;
        int objectDmg = objectDamage.Length > 0 ? objectDamage[0] : 30;
        float range = attackRange.Length > 0 ? attackRange[0] : 1.0f;

        PerformAttack(damage, objectDmg, range, 1);


    }

    public void OnAttack2Hit()
    {
        if (currentCombo != 2) return;

        int damage = attackDamage.Length > 1 ? attackDamage[1] : 20;
        int objectDmg = objectDamage.Length > 1 ? objectDamage[1] : 60;
        float range = attackRange.Length > 1 ? attackRange[1] : 1.5f;

        PerformAttack(damage, objectDmg, range, 2);
    }


    void PerformAttack(int enemyDamage, int objectDamage, float range, int attackNumber)
    {
        Vector2 attackPos = CalculateAttackPosition(range);

        //Debug.Log($"=== ATTACK #{attackNumber} ===");
       // Debug.Log($"Attack Position: {attackPos}");
        //Debug.Log($"Player Position: {transform.position}");
        //Debug.Log($"Facing: {(spriteRenderer.flipX ? "Left" : "Right")}");
        //Debug.Log($"Looking for objects on layer: {destructibleLayer.value}");

        Vector2 direction = GetAttackDirection();

        Debug.DrawRay(attackPos, direction * range, Color.red, 0.5f);

        bool hitSomething = false;

        
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPos, range * 0.7f, enemyLayer);
        
        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject) continue;

            Destructible destructible = hit.GetComponent<Destructible>();
            if (destructible != null && destructible.IsAlive())
            {
                destructible.TakeDamage(enemyDamage, gameObject);
                hitSomething = true;

                
                GameObject hitEffect = attackNumber == 1 ? hitEffect1 : hitEffect2;
                if (hitEffect != null)
                    Instantiate(hitEffect, hit.transform.position, Quaternion.identity);
            }
        }

        
        if (canBreakObjects)
        {
            Collider2D[] objectHits = Physics2D.OverlapCircleAll(attackPos, range, destructibleLayer);
            foreach (Collider2D hit in objectHits)
            {
                if (hit.gameObject == gameObject) continue;

                Destructible destructible = hit.GetComponent<Destructible>();
                if (destructible != null && destructible.IsAlive())
                {
                    destructible.TakeDamage(objectDamage, gameObject);
                    hitSomething = true;

                  
                    GameObject breakEffect = attackNumber == 1 ? breakEffect1 : breakEffect2;
                    if (breakEffect != null)
                        Instantiate(breakEffect, hit.transform.position, Quaternion.identity);
                }
            }
        }

        
        if (hitSomething)
        {
            
            if (cameraShake != null)
            {
                float shakeAmount = attackNumber == 1 ? 0.1f : 0.2f;
                cameraShake.Shake(0.1f, shakeAmount);
            }

            StartCoroutine(HitPause(attackNumber == 1 ? 0.05f : 0.08f));
        }
    }

    public void OnAttack1AnimationEnd()
    {
        if (!isAttacking)
        {
            //Debug.Log("OnAttack1AnimationEnd ïðîèãíîðèðîâàí - íå â ñîñòîÿíèè àòàêè");
            return;
        }
        //Debug.Log("Attack1 finished, waiting for combo input...");
        canCombo = true;

        Invoke("CloseComboWindow", comboWindow);

    }

   
    public void OnAttack2AnimationEnd()
    {
        EndCombo();
    }


    public void OnComboWindowClosed()
    {
        if (currentCombo == 1)
        {
            EndCombo();
        }
    }

    void CloseComboWindow()
    {
        if (currentCombo == 1) 
        {
            canCombo = false;
            //Debug.Log("Combo window closed - no second attack");

           
            Invoke("EndCombo", 0.1f);
        }
    }

    void EndCombo()
    {
        isAttacking = false;
        canCombo = false;

        if (animator != null)
        {
            animator.SetBool("IsAttacking", false);
        }

        //Debug.Log("Combo ended");

        currentCombo = 0;
    }

    void ResetCombo()
    {
        currentCombo = 0;
        isAttacking = false;
        canCombo = false;

        if (animator != null)
        {
            animator.SetBool("IsAttacking", false);
            animator.ResetTrigger("Attack1");
            animator.ResetTrigger("Attack2");
        }
    

        //Debug.Log("Combo reset (timeout)");

        CancelInvoke();
    }

    IEnumerator HitPause(float duration)
    {
        float originalTimeScale = Time.timeScale;
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = originalTimeScale;
    }


    Vector2 CalculateAttackPosition(float range)
    {
        Vector2 pos = (Vector2)transform.position + attackOffset;
        float facing = spriteRenderer.flipX ? -1 : 1;
        pos.x += attackOffset.x * facing * range;
        return pos;
    }

    Vector2 GetAttackDirection()
    {
        return spriteRenderer.flipX ? Vector2.left : Vector2.right;
    }

    public bool IsAttacking()
    {
        return isAttacking;
    }

    public int GetCurrentCombo()
    {
        return currentCombo;
    }

    public bool CanCombo()
    {
        return canCombo;
    }

    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;

        
        Gizmos.color = Color.red;
        for (int i = 0; i < maxCombo; i++)
        {
            float range = i < attackRange.Length ? attackRange[i] : 1f + i * 0.5f;
            Vector2 pos = CalculateAttackPosition(range);
            Gizmos.DrawWireSphere(pos, range * 0.7f);
        }
    }

}
