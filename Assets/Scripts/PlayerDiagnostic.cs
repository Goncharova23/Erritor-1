using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDiagnostic : MonoBehaviour
{
    [Header("Сравнение")]
    public GameObject testPlayer; // Перетащите ТестИгрока сюда

    void Start()
    {
        Debug.Log("=== ДИАГНОСТИКА ИГРОКА ===");

        // 1. Проверяем основные компоненты
        CheckEssentialComponents();

        // 2. Сравниваем с тестовым игроком
        if (testPlayer != null)
        {
            CompareWithTestPlayer();
        }

        // 3. Проверяем физику
        CheckPhysics();
    }

    void CheckEssentialComponents()
    {
        Debug.Log("1. ОСНОВНЫЕ КОМПОНЕНТЫ:");

        // Rigidbody2D
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        Debug.Log($"- Rigidbody2D: {(rb != null ? "ЕСТЬ" : "НЕТ!")}");
        if (rb != null)
        {
            Debug.Log($"  Type: {rb.bodyType}, Constraints: {rb.constraints}");
            Debug.Log($"  Freeze Position X: {rb.constraints.HasFlag(RigidbodyConstraints2D.FreezePositionX)}");
        }

        // Animator
        Animator anim = GetComponent<Animator>();
        Debug.Log($"- Animator: {(anim != null ? "ЕСТЬ" : "НЕТ")}");
        if (anim != null)
        {
            Debug.Log($"  Controller: {anim.runtimeAnimatorController?.name ?? "None"}");
        }

        // PlayerController скрипт
        PlayerController pc = GetComponent<PlayerController>();
        Debug.Log($"- PlayerController: {(pc != null ? "ЕСТЬ" : "НЕТ!")}");

        // Colliders
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        Debug.Log($"- Colliders: {colliders.Length} шт.");
        foreach (var col in colliders)
        {
            Debug.Log($"  {col.gameObject.name}: {col.GetType().Name}, Enabled: {col.enabled}");
        }
    }

    void CompareWithTestPlayer()
    {
        Debug.Log("\n2. СРАВНЕНИЕ С ТЕСТОВЫМ ИГРОКОМ:");

        // Получаем компоненты
        Rigidbody2D rbMain = GetComponent<Rigidbody2D>();
        Rigidbody2D rbTest = testPlayer.GetComponent<Rigidbody2D>();

        if (rbMain != null && rbTest != null)
        {
            // Сравниваем Constraints (самая частая проблема!)
            if (rbMain.constraints != rbTest.constraints)
            {
                Debug.LogError($"РАЗНЫЕ CONSTRAINTS!");
                Debug.Log($"  Основной: {rbMain.constraints}");
                Debug.Log($"  Тестовый: {rbTest.constraints}");

                // Автоматически исправляем
                rbMain.constraints = rbTest.constraints;
                Debug.Log($"Исправлено! Новые constraints: {rbMain.constraints}");
            }

            // Сравниваем Body Type
            if (rbMain.bodyType != rbTest.bodyType)
            {
                Debug.LogWarning($"Разный Body Type: {rbMain.bodyType} vs {rbTest.bodyType}");
                rbMain.bodyType = rbTest.bodyType;
            }
        }

        // Сравниваем коллайдеры
        BoxCollider2D boxMain = GetComponent<BoxCollider2D>();
        BoxCollider2D boxTest = testPlayer.GetComponent<BoxCollider2D>();

        if (boxMain != null && boxTest != null)
        {
            if (boxMain.size != boxTest.size)
            {
                Debug.LogWarning($"Разный размер коллайдера: {boxMain.size} vs {boxTest.size}");
            }

            if (boxMain.sharedMaterial != boxTest.sharedMaterial)
            {
                Debug.LogWarning("Разные Physics Materials!");
                boxMain.sharedMaterial = boxTest.sharedMaterial;
            }
        }
    }

    void CheckPhysics()
    {
        Debug.Log("\n3. ПРОВЕРКА ФИЗИКИ:");

        // Проверяем Layer
        Debug.Log($"- Layer: {LayerMask.LayerToName(gameObject.layer)}");

        // Проверяем столкновения с Ground
        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer != -1)
        {
            bool ignoreCollision = Physics2D.GetIgnoreLayerCollision(gameObject.layer, groundLayer);
            Debug.Log($"- Столкновение с Ground: {(ignoreCollision ? "ИГНОРИРУЕТСЯ!" : "РАБОТАЕТ")}");

            if (ignoreCollision)
            {
                Debug.LogError("Player игнорирует столкновения с Ground!");
                Physics2D.IgnoreLayerCollision(gameObject.layer, groundLayer, false);
            }
        }

        // Проверяем Transform
        Debug.Log($"- Transform Position: {transform.position}");
        Debug.Log($"- Transform Scale: {transform.localScale}");

        // Проверяем, не заморожен ли Transform
        if (transform.position == Vector3.zero)
        {
            Debug.LogWarning("Transform находится в (0,0,0) - возможно, заморожен");
        }
    }

    void Update()
    {
        // Тестовая функция для принудительного движения
        if (Input.GetKeyDown(KeyCode.F11))
        {
            Debug.Log("=== ТЕСТ ПРИНУДИТЕЛЬНОГО ДВИЖЕНИЯ ===");

            Rigidbody2D rb1 = GetComponent<Rigidbody2D>();
            if (rb1 != null)
            {
                // Вариант 1: Через velocity
                rb1.velocity = new Vector2(5f, rb1.velocity.y);
                Debug.Log($"Установлена velocity: {rb1.velocity}");

                // Вариант 2: Через AddForce
                // rb.AddForce(Vector2.right * 50f, ForceMode2D.Impulse);

                // Вариант 3: Через Transform
                // transform.Translate(Vector3.right * 0.5f);
            }
        }

        // Логирование velocity
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null && Mathf.Abs(rb.velocity.x) > 0.1f)
        {
            Debug.Log($"Current Velocity X: {rb.velocity.x}");
        }
    }
}
