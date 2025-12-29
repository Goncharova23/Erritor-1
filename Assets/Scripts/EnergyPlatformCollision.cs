using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnergyPlatformCollision : MonoBehaviour
{
    public float lifetime = 3f;
    public LayerMask groundLayer;

    private bool isValidPosition = true;

    void Start()
    {
        CheckCollision();

        if (!isValidPosition)
        {
            Debug.Log("Platform spawned inside terrain - destroying");
            Destroy(gameObject);
            return;
        }

        // Уничтожаем через время
        Destroy(gameObject, lifetime);

    }

    void CheckCollision()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            transform.position,
            GetComponent<Collider2D>().bounds.size,
            0f,
            groundLayer
        );

        foreach (Collider2D hit in hits)
        {
            // Игнорируем самого себя
            if (hit.gameObject == gameObject) continue;

            // Если нашли коллайдер земли
            if (((1 << hit.gameObject.layer) & groundLayer) != 0)
            {
                isValidPosition = false;
                break;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Дополнительная проверка при коллизии
        if (((1 << other.gameObject.layer) & groundLayer) != 0)
        {
            Debug.Log($"Platform collided with {other.name} - destroying");
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
