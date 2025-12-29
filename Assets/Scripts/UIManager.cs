using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    private static UIManager _instance;
    public static UIManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<UIManager>();
                if (_instance == null)
                {
                    GameObject obj = new GameObject("UIManager");
                    _instance = obj.AddComponent<UIManager>();
                }
            }
            return _instance;
        }
    }
    [Header("Interaction UI")]
    public GameObject interactionPanel;
    public TextMeshProUGUI interactionText;

    [Header("Journal UI")]
    public JournalUI journalUI;

    
    // public static UIManager instance;

    void Awake()
    {
       
        // if (instance == null) instance = this;
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeUI();
    }

    void InitializeUI()
    {
        
        if (interactionPanel != null)
        {
            interactionPanel.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Interaction Panel не присвоен в UIManager!");
        }

        //Debug.Log("UIManager инициализирован");
    }

    
    public void ShowPickupPrompt(string promptText)
    {
        if (interactionPanel != null && interactionText != null)
        {
            interactionText.text = promptText;
            interactionPanel.SetActive(true);
            Debug.Log($"ѕоказана подсказка: {promptText}");
        }
        else
        {
            Debug.LogWarning("Ќе удалось показать подсказку: UI элементы не настроены");
        }
    }

   
    public void HidePickupPrompt()
    {
        if (interactionPanel != null)
        {
            interactionPanel.SetActive(false);
        }
    }

    
    public void ShowPrompt(string text)
    {
        ShowPickupPrompt(text);
    }

    public void HidePrompt()
    {
        HidePickupPrompt();
    }
}
