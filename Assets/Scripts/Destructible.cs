using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Destructible : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;
    public bool isInvulnerable = false;
    public float invulnerabilityTime = 0.5f;
    public bool destroyOnDeath = true;
    public bool respawnOnDeath = false; 

    [Header("Team Settings")]
    public string team = "Player"; 
    public string[] canDamageTeams = { "Enemy", "Destructible" }; 

    [Header("Visual Feedback")]
    public Color damageColor = Color.red;
    public float flashDuration = 0.1f;
    public GameObject damageEffectPrefab;
    public GameObject destructionEffectPrefab;

    [Header("Events")]
    public UnityEvent onDamageTaken;
    public UnityEvent onHealthChanged;
    public UnityEvent onDeath;
    public UnityEvent onRespawn;

    [Header("Respawn Settings")]
    public Vector3 respawnPosition;
    public float respawnDelay = 2f;

    [Header("Отладка")]
    public int lastDamage = 0;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private float invulnerabilityTimer = 0f;
    private Vector3 startPosition;
    private Rigidbody2D rb;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        startPosition = transform.position;
        if (respawnPosition == Vector3.zero)
            respawnPosition = startPosition;
    }

    void Start()
    {
        currentHealth = maxHealth;
        onHealthChanged?.Invoke();
    }

void Update()
    {
        if (isInvulnerable && invulnerabilityTimer > 0)
        {
            invulnerabilityTimer -= Time.deltaTime;
            if (invulnerabilityTimer <= 0)
            {
                isInvulnerable = false;
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = originalColor;
                }
            }
        }
        


    }

    public void TakeDamage(int damage, GameObject attacker = null)
    {
        Debug.Log($"=== TakeDamage вызван на {gameObject.name} ===");
        Debug.Log($"Урон: {damage}, Атакующий: {attacker?.name ?? "None"}");
        if (isInvulnerable || currentHealth <= 0)
        {
            Debug.Log(" Выход: невосприимчив или уже мертв");
            return;

        }

        lastDamage = damage;

        if (attacker != null)
        {
            Destructible attackerDestructible = attacker.GetComponent<Destructible>();
            Debug.Log($"Атакующий Destructible: {attackerDestructible?.team ?? "None"}");

            if (attackerDestructible != null && !CanBeDamagedBy(attackerDestructible.team))
            {
                Debug.Log($" Выход: команда {attackerDestructible.team} не может атаковать {team}");
                return;
 
            }
               
        }

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        onHealthChanged?.Invoke();

       
        if (spriteRenderer != null)
        {
            StartCoroutine(FlashDamage());
        }

        if (damageEffectPrefab != null)
        {
            Instantiate(damageEffectPrefab, transform.position, Quaternion.identity);
        }

        onDamageTaken?.Invoke();
        Debug.Log($"{gameObject.name} took {damage} damage! Health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            
            isInvulnerable = true;
            invulnerabilityTimer = invulnerabilityTime;
        }
    }

    System.Collections.IEnumerator FlashDamage()
    {
        if (spriteRenderer == null) yield break;

        spriteRenderer.color = damageColor;
        yield return new WaitForSeconds(flashDuration);
        if (!isInvulnerable)
        {
            spriteRenderer.color = originalColor;
        }
    }

    public void Die()
    {
        Debug.Log($"{gameObject.name} died!");

        if (destructionEffectPrefab != null)
        {
            Instantiate(destructionEffectPrefab, transform.position, Quaternion.identity);
        }

        onDeath?.Invoke();

        
        if (respawnOnDeath)
        {
            StartCoroutine(RespawnCoroutine());
        }
        
        else if (destroyOnDeath)
        {
            Destroy(gameObject);
        }
        
        else
        {
            gameObject.SetActive(false);
        }
    }

    System.Collections.IEnumerator RespawnCoroutine()
    {
        yield return new WaitForSeconds(respawnDelay);
        Respawn();
    }

    public void Respawn()
    {
        transform.position = respawnPosition;
        currentHealth = maxHealth;
        isInvulnerable = false;

        if (rb != null) rb.simulated = true;
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
            spriteRenderer.color = originalColor;
        }

        Collider2D[] colliders = GetComponents<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            col.enabled = true;
        }

        onHealthChanged?.Invoke();
        onRespawn?.Invoke();
        Debug.Log($"{gameObject.name} respawned!");
    }

    public void ResetLastDamage()
    {
        lastDamage = 0;
    }


    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        onHealthChanged?.Invoke();
    }

    public bool IsAlive()
    {
        return currentHealth > 0;
    }

    bool CanBeDamagedBy(string attackerTeam)
    {
        foreach (string team in canDamageTeams)
        {
            if (team == attackerTeam)
                return true;
        }
        return false;
    }

    public float GetHealthPercentage()
    {
        return (float)currentHealth / maxHealth;
    }

    void OnDrawGizmosSelected()
    {
        
        Gizmos.color = GetTeamColor();
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }

    Color GetTeamColor()
    {
        switch (team)
        {
            case "Player": return Color.green;
            case "Enemy": return Color.red;
            case "Destructible": return Color.yellow;
            case "Neutral": return Color.blue;
            default: return Color.white;
        }
    }

}
