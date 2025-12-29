using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnergyPlatform : MonoBehaviour
{
    [Header("Настройки")]
    public float lifetime = 5f;
    public Vector2 colliderSize = new Vector2(1f, 0.3f);

    [Header("Визуальные эффекты")]
    public ParticleSystem appearEffect;
    public ParticleSystem disappearEffect;

    void Start()
    {

        SetupPhysics();

        // Запускаем анимацию появления
        StartCoroutine(AppearAnimation());

        // Автоуничтожение
        if (lifetime > 0)
        {
            Invoke("Disappear", lifetime);
        }


    }

    void SetupPhysics()
    {
        // Добавляем коллайдер
        BoxCollider2D collider = GetComponent<BoxCollider2D>();
        if (collider == null)
        {
            collider = gameObject.AddComponent<BoxCollider2D>();
        }

        collider.size = colliderSize;
        collider.isTrigger = false;

        // Добавляем Rigidbody
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        rb.bodyType = RigidbodyType2D.Static;
        rb.simulated = true;

        // Настраиваем слой
        gameObject.layer = LayerMask.NameToLayer("Platform");
        gameObject.tag = "Platform";
    }

    System.Collections.IEnumerator AppearAnimation()
    {
        // Визуал появления
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color originalColor = sr.color;
            Color transparent = new Color(originalColor.r, originalColor.g, originalColor.b, 0);

            // Плавное появление
            float duration = 0.5f;
            float timer = 0;

            while (timer < duration)
            {
                timer += Time.deltaTime;
                float alpha = timer / duration;
                sr.color = Color.Lerp(transparent, originalColor, alpha);
                yield return null;
            }
        }

        // Эффект появления
        if (appearEffect != null)
        {
            Instantiate(appearEffect, transform.position, Quaternion.identity);
        }
    }

    void Disappear()
    {
        // Эффект исчезновения
        if (disappearEffect != null)
        {
            Instantiate(disappearEffect, transform.position, Quaternion.identity);
        }

        // Уничтожаем объект
        Destroy(gameObject);
    }

    // Визуализация в редакторе
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, colliderSize);
    }


    void Update()
    {
        
    }
}
