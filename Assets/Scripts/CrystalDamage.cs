using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrystalDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    public int damageAmount = 1;          
    public float damageCooldown = 1f;     
    public bool destroyOnContact = false; 

    [Header("Effects")]
    public GameObject hitEffectPrefab;   
    public AudioClip hitSound;           

    private float lastDamageTime = 0f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && CanDamage())
        {
            DealDamage(other.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && CanDamage())
        {
            DealDamage(collision.gameObject);
        }
    }

    bool CanDamage()
    {
        
        return Time.time - lastDamageTime >= damageCooldown;
    }

    void DealDamage(GameObject player)
    {
        lastDamageTime = Time.time;

       
        Destructible playerHealth = player.GetComponent<Destructible>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damageAmount);
            Debug.Log($"Crystal damaged player for {damageAmount} HP");
        }

        
        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
        }

       
        if (hitSound != null)
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
        }

        
        PushPlayer(player);

       
        if (destroyOnContact)
        {
            Destroy(gameObject);
        }
    }

    void PushPlayer(GameObject player)
    {
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            
            Vector2 pushDirection = (player.transform.position - transform.position).normalized;
            playerRb.AddForce(pushDirection * 5f, ForceMode2D.Impulse);
        }
    }
}
