using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DataTablet : MonoBehaviour
{
    [Header("Запись в журнал")]
    public string entryID = "TABLET_01";
    public string entryTitle = "Тестовая запись";
    [TextArea(3, 10)]
    public string entryText = "Это тестовая запись...";

    [Header("Взаимодействие")]
    public KeyCode pickupKey = KeyCode.E;


    private bool playerInRange = false;
    private bool isCollected = false;

  

    void Start()
    {
        
        if (GetComponent<Collider2D>() == null)
        {
            BoxCollider2D col = gameObject.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1f, 1f);
        }
    }

    void Update()
    {
        if (playerInRange && !isCollected && InputManager.Instance != null)
        {
            if (InputManager.Instance.IsInteractPressed())
            {
                Collect();
            }
        }

        
        if (playerInRange && Input.GetKeyDown(KeyCode.E) && !isCollected)
        {
            Collect();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            string promptText = "Нажмите E";
            if (InputManager.Instance != null)
            {
                promptText = InputManager.Instance.GetPickupPrompt();
            }

            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowPickupPrompt(promptText);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (UIManager.Instance != null)
            {
                UIManager.Instance.HidePickupPrompt();
            }
        }
    }

    void Collect()
    {
        if (isCollected) return;
        isCollected = true;

        if (JournalManager.Instance != null)
        {
            JournalManager.Instance.AddLogEntry(entryID, entryTitle, entryText, null);
        }

        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.HidePickupPrompt();
        }

        Destroy(gameObject, 0.5f);
    }

}
