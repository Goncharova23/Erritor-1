using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JournalEntryButton : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI titleText;
    public Image background;
    public GameObject newIndicator;

    [Header("Colors")]
    public Color normalColor = new Color(0.2f, 0.2f, 0.3f, 1f);
    public Color selectedColor = new Color(0.3f, 0.5f, 0.8f, 1f);

    private JournalManager.JournalEntry _entry;
    private JournalUI _journalUI;

    void Start()
    {
        
        if (titleText == null)
            titleText = GetComponentInChildren<TextMeshProUGUI>();

        if (background == null)
            background = GetComponent<Image>();
    }

    public void Initialize(JournalManager.JournalEntry entry, JournalUI journalUI)
    {
        _entry = entry;
        _journalUI = journalUI;

        if (titleText != null)
            titleText.text = entry.title;

        if (newIndicator != null)
            newIndicator.SetActive(entry.isNew);

        
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
        }

        
        SetSelected(false);
    }

    public void OnClick()
    {
        if (_journalUI != null && _entry != null)
        {
            _journalUI.SelectJournalEntry(_entry);
        }
    }

    public void SetSelected(bool selected)
    {
        if (background != null)
        {
            background.color = selected ? selectedColor : normalColor;
        }

       
        if (selected && newIndicator != null)
        {
            newIndicator.SetActive(false);
        }
    }

    public JournalManager.JournalEntry GetEntry()
    {
        return _entry;
    }
}
