using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class JournalUI : MonoBehaviour
{
    [Header("Main UI")]
    public CanvasGroup journalCanvasGroup;
    public GameObject journalMainPanel;

    [Header("Tabs")]
    public Button tabJournalButton;
    public Button tabDatabaseButton;
    public Button tabObjectivesButton;

    [Header("Content Panels")]
    public GameObject journalContentPanel;
    public GameObject databaseContentPanel;
    public GameObject objectivesContentPanel;

    [Header("Journal Tab UI")]
    public Transform journalEntriesContainer;
    public GameObject journalEntryButtonPrefab;
    public Image selectedEntryIcon;
    public TextMeshProUGUI selectedEntryTitle;
    public TextMeshProUGUI selectedEntryText;

    [Header("Gamepad Navigation")]
    public float gamepadScrollSpeed = 10f;
    public float gamepadRepeatDelay = 0.3f;
    public bool showGamepadPrompts = true;
    public GameObject gamepadPromptsPanel;
    public TextMeshProUGUI gamepadPromptsText;

    [Header("Layout Settings")]
    public float buttonHeight = 40f;
    public float buttonSpacing = 2f;

    [Header("Controls")]
    public KeyCode openKey = KeyCode.J;
    public KeyCode closeKey = KeyCode.Escape;

    [Header("Gamepad Controls")]
    public InputAction openJournalAction;
    public InputAction closeJournalAction;
    public InputAction navigateAction;
    public InputAction selectAction;
    public InputAction tabLeftAction;
    public InputAction tabRightAction;

    private bool isJournalOpen = false;
    private List<GameObject> currentButtons = new List<GameObject>();
    private JournalEntryButton selectedButton;

    private int selectedButtonIndex = 0;
    private float lastNavigateTime = 0f;
    private int currentTabIndex = 0;

    private object currentGamepad;

    void Start()
    {
        InitializeUI();
        SetupTabButtons();
        SubscribeToEvents();
       
    }

    void InitializeUI()
    {
        if (journalCanvasGroup != null)
        {
            journalCanvasGroup.alpha = 0;
            journalCanvasGroup.interactable = false;
            journalCanvasGroup.blocksRaycasts = false;
        }

        if (journalMainPanel != null)
            journalMainPanel.SetActive(false);

      
    }

    void SetupTabButtons()
    {
        if (tabJournalButton != null)
            tabJournalButton.onClick.AddListener(() => ShowTab(0));

        if (tabDatabaseButton != null)
            tabDatabaseButton.onClick.AddListener(() => ShowTab(1));

        if (tabObjectivesButton != null)
            tabObjectivesButton.onClick.AddListener(() => ShowTab(2));
    }

    void SubscribeToEvents()
    {
        if (JournalManager.Instance != null)
        {
            JournalManager.OnJournalUpdated += UpdateJournalUI;
        }
    }

    void Update()
    {
        if (InputManager.Instance != null)
        {
            
            if (InputManager.Instance.IsOpenJournalPressed())
            {
                Debug.Log("Журнал: кнопка открытия нажата через InputManager");
                if (!isJournalOpen)
                {
                    OpenJournal();
                }
            }

            
            if (isJournalOpen && InputManager.Instance.IsCloseJournalPressed())
            {
                Debug.Log("Журнал: кнопка закрытия нажата через InputManager");
                CloseJournal();
            }
        }

        
        if (Input.GetKeyDown(openKey) && !isJournalOpen)
        {
            Debug.Log("Журнал: клавиша J нажата напрямую");
            OpenJournal();
        }

        if (isJournalOpen && Input.GetKeyDown(closeKey))
        {
            Debug.Log("Журнал: клавиша Escape нажата напрямую");
            CloseJournal();
        }

        
        if (isJournalOpen && InputManager.Instance != null &&
            InputManager.Instance.isGamepadConnected && Gamepad.current != null)
        {
            HandleGamepadNavigation(Gamepad.current);
        }

    }

    void HandleGamepadNavigation(Gamepad gamepad)
    {
        float repeatDelay = 0.3f;

        
        Vector2 dpad = gamepad.dpad.ReadValue();
        Vector2 stick = gamepad.leftStick.ReadValue();

        
        if ((dpad.y > 0.5f || stick.y > 0.5f) && Time.time - lastNavigateTime > repeatDelay)
        {
            SelectPreviousEntry();
            lastNavigateTime = Time.time;
        }
        else if ((dpad.y < -0.5f || stick.y < -0.5f) && Time.time - lastNavigateTime > repeatDelay)
        {
            SelectNextEntry();
            lastNavigateTime = Time.time;
        }

        
        if (gamepad.leftShoulder.wasPressedThisFrame)
        {
            SwitchToPreviousTab();
        }
        else if (gamepad.rightShoulder.wasPressedThisFrame)
        {
            SwitchToNextTab();
        }

        
        if (gamepad.buttonSouth.wasPressedThisFrame && selectedButton != null)
        {
            selectedButton.OnClick();
        }
    }

    void OnSelectPressed()
    {
        if (isJournalOpen && selectedButton != null)
        {
            
            selectedButton.OnClick();
        }
    }

    void SelectNextEntry()
    {
        if (currentButtons.Count == 0) return;

        selectedButtonIndex++;
        if (selectedButtonIndex >= currentButtons.Count)
            selectedButtonIndex = 0;

        SelectEntryByIndex(selectedButtonIndex);
    }

    void SelectPreviousEntry()
    {
        if (currentButtons.Count == 0) return;

        selectedButtonIndex--;
        if (selectedButtonIndex < 0)
            selectedButtonIndex = currentButtons.Count - 1;

        SelectEntryByIndex(selectedButtonIndex);
    }

    void SelectEntryByIndex(int index)
    {
        if (index < 0 || index >= currentButtons.Count || currentButtons[index] == null)
            return;

        JournalEntryButton button = currentButtons[index].GetComponent<JournalEntryButton>();
        if (button != null)
        {
            SelectJournalEntry(button.GetEntry());

           
            ScrollToSelectedButton(index);
        }
    }

    void ScrollToSelectedButton(int index)
    {
        RectTransform contentRT = journalEntriesContainer as RectTransform;
        RectTransform buttonRT = currentButtons[index].GetComponent<RectTransform>();

        if (contentRT == null || buttonRT == null) return;

        
        float buttonY = Mathf.Abs(buttonRT.anchoredPosition.y);
        float contentHeight = contentRT.rect.height;
        float viewportHeight = (contentRT.parent as RectTransform)?.rect.height ?? 400f;

       
        if (buttonY < contentRT.anchoredPosition.y ||
            buttonY > contentRT.anchoredPosition.y + viewportHeight)
        {
            
            contentRT.anchoredPosition = new Vector2(
                contentRT.anchoredPosition.x,
                Mathf.Clamp(buttonY - viewportHeight / 2, 0, contentHeight - viewportHeight)
            );
        }
    }

    void SwitchToNextTab()
    {
        currentTabIndex++;
        if (currentTabIndex > 2) currentTabIndex = 0;
        ShowTab(currentTabIndex);
    }

    void SwitchToPreviousTab()
    {
        currentTabIndex--;
        if (currentTabIndex < 0) currentTabIndex = 2;
        ShowTab(currentTabIndex);
    }

    void UpdateGamepadPrompts()
    {
        if (!showGamepadPrompts || gamepadPromptsPanel == null) return;

        bool shouldShow = (currentGamepad != null);
        gamepadPromptsPanel.SetActive(shouldShow);

        if (shouldShow && gamepadPromptsText != null)
        {
            string prompts = "";
            prompts += "<b>Навигация:</b> Левый стик/DPad\n";
            prompts += "<b>Выбрать:</b> A/Cross\n";
            prompts += "<b>Сменить вкладку:</b> LB/RB\n";
            prompts += "<b>Закрыть журнал:</b> B/Circle\n";
            prompts += "<b>Открыть журнал:</b> Y/Triangle";

            gamepadPromptsText.text = prompts;
        }
    }


    void ToggleJournal()
    {
        if (isJournalOpen)
            CloseJournal();
        else
            OpenJournal();
    }

    public void OpenJournal()
    {
        if (isJournalOpen) return;

        isJournalOpen = true;

        if (journalMainPanel != null)
            journalMainPanel.SetActive(true);

        if (journalCanvasGroup != null)
        {
            journalCanvasGroup.alpha = 1;
            journalCanvasGroup.interactable = true;
            journalCanvasGroup.blocksRaycasts = true;
        }

        Time.timeScale = 0f;
        Debug.Log("ЖУРНАЛ ОТКРЫТ");
    }

    public void CloseJournal()
    {
        if (!isJournalOpen) return;

        isJournalOpen = false;

        if (journalCanvasGroup != null)
        {
            journalCanvasGroup.alpha = 0;
            journalCanvasGroup.interactable = false;
            journalCanvasGroup.blocksRaycasts = false;
        }

        if (journalMainPanel != null)
            journalMainPanel.SetActive(false);

        Time.timeScale = 1f;
        Debug.Log("ЖУРНАЛ ЗАКРЫТ");
    }

    void ShowTab(int tabIndex)
    {
        currentTabIndex = tabIndex;

        if (journalContentPanel != null)
            journalContentPanel.SetActive(tabIndex == 0);

        if (databaseContentPanel != null)
            databaseContentPanel.SetActive(tabIndex == 1);

        if (objectivesContentPanel != null)
            objectivesContentPanel.SetActive(tabIndex == 2);

        if (tabIndex == 0)
        {
            UpdateJournalUI();
            if (currentButtons.Count > 0)
            {
                selectedButtonIndex = 0;
                SelectEntryByIndex(0);
            }
        }
    }

    public void SwitchTab(int tabIndex)
    {
        ShowTab(tabIndex);
    }

    void UpdateTabButtons(int activeTabIndex)
    {
        if (tabJournalButton != null)
            tabJournalButton.interactable = (activeTabIndex != 0);

        if (tabDatabaseButton != null)
            tabDatabaseButton.interactable = (activeTabIndex != 1);

        if (tabObjectivesButton != null)
            tabDatabaseButton.interactable = (activeTabIndex != 2);
    }

  
    void UpdateJournalUI()
    {
        ResetContentPosition();
        if (journalEntriesContainer == null)
        {
            Debug.LogError("JournalEntriesContainer не назначен!");
            return;
        }

        if (journalEntryButtonPrefab == null)
        {
            Debug.LogError("JournalEntryButtonPrefab не назначен!");
            return;
        }

        if (JournalManager.Instance == null)
        {
            Debug.LogError("JournalManager не найден!");
            return;
        }

        Debug.Log($"=== ОБНОВЛЕНИЕ ЖУРНАЛА ===");
        Debug.Log($"Записей: {JournalManager.Instance.journalEntries.Count}");

       
        ClearCurrentButtons();

        
        for (int i = 0; i < JournalManager.Instance.journalEntries.Count; i++)
        {
            CreateEntryButton(JournalManager.Instance.journalEntries[i], i);
        }

        
        UpdateContentHeight();

        
        if (JournalManager.Instance.journalEntries.Count > 0)
        {
            SelectJournalEntry(JournalManager.Instance.journalEntries[0]);
        }

        //Debug.Log($"Создано кнопок: {currentButtons.Count}");
    }

    void ResetContentPosition()
    {
        if (journalEntriesContainer == null) return;

        RectTransform contentRT = journalEntriesContainer as RectTransform;
        if (contentRT != null)
        {
            
            contentRT.anchoredPosition = Vector2.zero;

            
            contentRT.anchorMin = new Vector2(0, 1);
            contentRT.anchorMax = new Vector2(1, 1); 
            contentRT.pivot = new Vector2(0.5f, 1f); 

            Debug.Log($"Content позиция сброшена: {contentRT.anchoredPosition}");
        }
    }

        
        void CreateEntryButton(JournalManager.JournalEntry entry, int index)
    {
       
        GameObject buttonObj = Instantiate(journalEntryButtonPrefab, journalEntriesContainer);
        currentButtons.Add(buttonObj);

       
        RectTransform rt = buttonObj.GetComponent<RectTransform>();
        if (rt == null) return;

        
        rt.anchorMin = new Vector2(0, 1);    
        rt.anchorMax = new Vector2(0, 1);    
        rt.pivot = new Vector2(0, 1);        

        
        float buttonWidth = 300f;            
        float buttonHeight = 40f;
        float spacing = 2f;

        
        float xPosition = 210f;                 // отступ слева
        float yPosition = -index * (buttonHeight + spacing) - 5f; 

        
        rt.anchoredPosition = new Vector2(xPosition, yPosition);
        rt.sizeDelta = new Vector2(buttonWidth, buttonHeight); 

        Debug.Log($"Кнопка {index}: Pos=({xPosition}, {yPosition}), Size=({buttonWidth}x{buttonHeight})");
        
        JournalEntryButton buttonScript = buttonObj.GetComponent<JournalEntryButton>();
        if (buttonScript != null)
        {
            buttonScript.Initialize(entry, this);
        }
        else
        {
            Debug.LogWarning("На префабе кнопки нет скрипта JournalEntryButton!");

            
            Button button = buttonObj.GetComponent<Button>();
            if (button != null)
            {
                int capturedIndex = index; 
                button.onClick.AddListener(() =>
                {
                    SelectJournalEntry(JournalManager.Instance.journalEntries[capturedIndex]);
                });
            }
        }
    }

    
    void ClearCurrentButtons()
    {
        foreach (GameObject button in currentButtons)
        {
            if (button != null)
            {
                Destroy(button);
            }
        }
        currentButtons.Clear();
        selectedButton = null;
    }

    
    void UpdateContentHeight()
    {
        RectTransform contentRT = journalEntriesContainer as RectTransform;
        if (contentRT == null) return;

        
        float totalHeight = currentButtons.Count * (buttonHeight + buttonSpacing) + 20f;
        contentRT.sizeDelta = new Vector2(contentRT.sizeDelta.x, totalHeight);

        Debug.Log($"Высота контейнера: {totalHeight} (кнопок: {currentButtons.Count})");
    }

    
    public void SelectJournalEntry(JournalManager.JournalEntry entry)
    {
        if (selectedEntryTitle != null)
            selectedEntryTitle.text = entry.title;

        if (selectedEntryText != null)
            selectedEntryText.text = entry.text;

        if (selectedEntryIcon != null)
        {
            selectedEntryIcon.sprite = entry.icon;
            selectedEntryIcon.enabled = (entry.icon != null);
        }

        
        if (selectedButton != null)
        {
            selectedButton.SetSelected(false);
        }

        
        foreach (GameObject buttonObj in currentButtons)
        {
            if (buttonObj != null)
            {
                JournalEntryButton button = buttonObj.GetComponent<JournalEntryButton>();
                if (button != null && button.GetEntry() == entry)
                {
                    button.SetSelected(true);
                    selectedButton = button;
                    break;
                }
            }
        }

       
        if (entry.isNew && JournalManager.Instance != null)
        {
            JournalManager.Instance.MarkEntryAsViewed(entry.entryID);
        }

        Debug.Log($"Выбрана запись: {entry.title}");
    }

    
    public void SelectEntryByID(string entryID)
    {
        if (JournalManager.Instance == null) return;

        JournalManager.JournalEntry entry = JournalManager.Instance.journalEntries
            .Find(e => e.entryID == entryID);

        if (entry != null)
        {
            SelectJournalEntry(entry);
        }
    }

    void OnDestroy()
    {
        if (JournalManager.Instance != null)
        {
            JournalManager.OnJournalUpdated -= UpdateJournalUI;
        }

        openJournalAction?.Dispose();
        closeJournalAction?.Dispose();
        navigateAction?.Dispose();
        selectAction?.Dispose();
        tabLeftAction?.Dispose();
        tabRightAction?.Dispose();
    }
}
