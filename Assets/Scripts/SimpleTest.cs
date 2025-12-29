using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleTest : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isGrounded;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Debug.Log("=== SIMPLE TEST START ===");

        Debug.Log("=== PHYSICS CHECK ===");

        // Проверим гравитацию
        Debug.Log($"Gravity: {Physics2D.gravity}");

        // Проверим все объекты с тегом Ground
        GameObject[] grounds = GameObject.FindGameObjectsWithTag("Ground");
        Debug.Log($"Objects with Ground tag: {grounds.Length}");
        foreach (GameObject obj in grounds)
        {
            Debug.Log($"- {obj.name} at {obj.transform.position}");
            Collider2D col = obj.GetComponent<Collider2D>();
            Debug.Log($"  Collider: {col != null}, Enabled: {col.enabled}");
        }

        CheckGround();
    }


    void Update()
    {
        CheckGround();


        GetComponent<SpriteRenderer>().color = isGrounded ? Color.red : Color.yellow;


        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Debug.Log("JUMP! Grounded: " + isGrounded);
            rb.velocity = new Vector2(rb.velocity.x, 10f);
        }


        float horizontal = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(horizontal * 5f, rb.velocity.y);
    }

    void CheckGround()
    {
        Debug.Log("=== RAYCAST DEBUG ===");
        Debug.Log($"Player Position: {transform.position}");

        // Бросаем луч и смотрим ВСЕ что попадается
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 2f);

        if (hit.collider != null)
        {
            Debug.Log($"HIT: {hit.collider.name}");
            Debug.Log($"TAG: '{hit.collider.tag}'");
            Debug.Log($"Distance: {hit.distance}");
            Debug.Log($"Position: {hit.point}");

            isGrounded = hit.collider.CompareTag("Ground");
            Debug.Log($"isGrounded: {isGrounded}");
        }
        else
        {
            Debug.Log("NO HIT - Raycast didn't find anything!");
            isGrounded = false;

            // Проверим что вообще есть на сцене
            Collider2D[] allColliders = FindObjectsOfType<Collider2D>();
            Debug.Log($"Total Collider2D on scene: {allColliders.Length}");
            foreach (Collider2D col in allColliders)
            {
                Debug.Log($"Collider: {col.name}, Tag: '{col.tag}'");
            }
        }

        Debug.DrawRay(transform.position, Vector2.down * 2f, isGrounded ? Color.green : Color.red);
    }
}
