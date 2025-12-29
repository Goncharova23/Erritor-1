using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserProjectile : MonoBehaviour
{
    [Header("Настройки")]
    public float speed = 10f;
    public int damage = 20;
    public float lifetime = 3f;
    public string damageTeam = "Enemy"; 

    [Header("Эффекты")]
    public GameObject hitEffectPrefab;
    public GameObject destroyEffectPrefab;

    private Vector2 direction;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifetime);
    }

    void Start()
    {
        if (rb != null)
        {
            rb.velocity = direction * speed;
        }
    }

    void Update()
    {
        
    }

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;
        if (rb != null)
        {
            rb.velocity = direction * speed;
        }
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
        if (rb != null && direction != Vector2.zero)
        {
            rb.velocity = direction * speed;
        }
    }

    public void SetDamageTeam(string team)
    {
        damageTeam = team;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.isTrigger || other.CompareTag("Projectile"))
            return;

        
        Destructible targetDestructible = other.GetComponent<Destructible>();
        if (targetDestructible != null)
        {
            
            targetDestructible.TakeDamage(damage, gameObject);
        }

        
        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
        }

        
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (destroyEffectPrefab != null)
        {
            Instantiate(destroyEffectPrefab, transform.position, Quaternion.identity);
        }
    }
}
