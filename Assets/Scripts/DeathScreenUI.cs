using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeathScreenUI : MonoBehaviour
{
    public static DeathScreenUI Instance;

    [Header("UI Elements")]
    public GameObject deathPanel;
    public TMP_Text deathText;
    public Button respawnButton;
    public Button mainMenuButton;

    [Header("Настройки")]
    public string[] deathMessages = {
        "Шестеренки развалились...",
        "Система повреждена",
        "Требуется перезапуск",
        "Соединение с Создателем потеряно"
    };
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        deathPanel.SetActive(false);
    }

    public static void Show()
    {
        if (Instance == null) return;

        Instance.deathPanel.SetActive(true);
        Time.timeScale = 0f; // Пауза игры

        
        if (Instance.deathText != null)
        {
            int randomIndex = Random.Range(0, Instance.deathMessages.Length);
            Instance.deathText.text = Instance.deathMessages[randomIndex];
        }
    }

    public static void Hide()
    {
        if (Instance == null) return;

        Instance.deathPanel.SetActive(false);
        Time.timeScale = 1f; 
    }

    
    public void OnRespawnClick()
    {
        Hide();

        
        Vector3 respawnPosition = SimpleSaveSystem.LoadPlayerPosition();
        int respawnHealth = SimpleSaveSystem.LoadPlayerHealth();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = respawnPosition;

            Destructible playerHealth = player.GetComponent<Destructible>();
            if (playerHealth != null)
            {
                playerHealth.currentHealth = respawnHealth;
                playerHealth.onHealthChanged?.Invoke();
            }

            Debug.Log($"Возрождение в {respawnPosition} с {respawnHealth} HP");
        }
    }

    
    public void OnMainMenuClick()
    {
        Time.timeScale = 1f;
        // SceneManager.LoadScene("MainMenu");
        Debug.Log("Загрузка главного меню");
    }


    void Update()
    {
        
    }
}
