using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakableObject : MonoBehaviour
{
    [Header("Break Settings")]
    public int health = 50;
    public bool requiresStrongAttack = false; // Требуется 2-3 удар комбо
    public GameObject[] breakFragments;
    public GameObject lootPrefab;
    public float lootDropChance = 0.3f;

    [Header("Effects")]
    public GameObject hitEffect;
    public GameObject breakEffect;
    public AudioClip hitSound;
    public AudioClip breakSound;

    [Header("Physics")]
    public bool canBePushed = true;
    public float pushResistance = 1f;

    private Destructible destructible;
    private int currentHealth;
    private Rigidbody2D rb;

    void Start()
    {
        destructible = GetComponent<Destructible>();
        rb = GetComponent<Rigidbody2D>();
        currentHealth = health;

        // Если нет Destructible компонента, создаем упрощенную систему
        if (destructible == null)
        {
            SetupSimpleHealth();
        }
    }

    void SetupSimpleHealth()
    {
        // Простая система здоровья для обратной совместимости
        gameObject.tag = "Destructible";
    }

    public void TakeDamage(int damage, GameObject attacker = null)
    {
        if (destructible != null)
        {
            // Используем Destructible систему
            destructible.TakeDamage(damage, attacker);
            return;
        }

        // Упрощенная система
        currentHealth -= damage;

        // Визуальная обратная связь
        StartCoroutine(HitFlash());

        if (hitEffect != null)
        {
            Instantiate(hitEffect, transform.position, Quaternion.identity);
        }

        // Звук
        // AudioSource.PlayClipAtPoint(hitSound, transform.position);

        if (currentHealth <= 0)
        {
            Break(attacker);
        }
    }

    System.Collections.IEnumerator HitFlash()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) yield break;

        Color original = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = original;
    }

    void Break(GameObject breaker = null)
    {
        Debug.Log($"Object broken by: {(breaker != null ? breaker.name : "unknown")}");

        // Эффект разрушения
        if (breakEffect != null)
        {
            Instantiate(breakEffect, transform.position, Quaternion.identity);
        }

        // Осколки
        if (breakFragments != null && breakFragments.Length > 0)
        {
            SpawnFragments();
        }

        // Лут
        if (lootPrefab != null && Random.value < lootDropChance)
        {
            Instantiate(lootPrefab, transform.position, Quaternion.identity);
        }

        // Звук
        // AudioSource.PlayClipAtPoint(breakSound, transform.position);

        // Уничтожаем объект
        Destroy(gameObject);
    }

    void SpawnFragments()
    {
        foreach (GameObject fragmentPrefab in breakFragments)
        {
            GameObject fragment = Instantiate(fragmentPrefab, transform.position, Quaternion.identity);

            Rigidbody2D fragRb = fragment.GetComponent<Rigidbody2D>();
            if (fragRb != null)
            {
                Vector2 force = Random.insideUnitCircle.normalized * Random.Range(2f, 6f);
                fragRb.AddForce(force, ForceMode2D.Impulse);
                fragRb.AddTorque(Random.Range(-5f, 5f));
            }

            Destroy(fragment, Random.Range(2f, 4f));
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Можно добавить разрушение при сильных столкновениях
        if (collision.relativeVelocity.magnitude > 10f)
        {
            TakeDamage((int)(collision.relativeVelocity.magnitude * 2));
        }
    }




}
