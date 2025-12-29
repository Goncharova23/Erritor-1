using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class JournalLayoutFixer : MonoBehaviour
{
    [ContextMenu("Автонастройка Layout журнала")]
    void AutoFixLayout()
    {
        JournalUI journalUI = GetComponent<JournalUI>();

        if (journalUI == null)
        {
            Debug.LogError("JournalUI не найден!");
            return;
        }

        if (journalUI.journalEntriesContainer == null)
        {
            Debug.LogError("Контейнер не назначен в JournalUI!");
            return;
        }

        
        RectTransform contentRT = journalUI.journalEntriesContainer as RectTransform;
        if (contentRT != null)
        {
            contentRT.anchorMin = new Vector2(0, 1);
            contentRT.anchorMax = new Vector2(1, 1);
            contentRT.pivot = new Vector2(0.5f, 1f);
            contentRT.anchoredPosition = Vector2.zero;
            contentRT.sizeDelta = new Vector2(0, 0);

            Debug.Log("Content RectTransform настроен");
        }

        
        VerticalLayoutGroup layoutGroup = journalUI.journalEntriesContainer.GetComponent<VerticalLayoutGroup>();
        if (layoutGroup == null)
        {
            layoutGroup = journalUI.journalEntriesContainer.AddComponent<VerticalLayoutGroup>();
            Debug.Log("Добавлен VerticalLayoutGroup");
        }

        layoutGroup.spacing = 2f;
        layoutGroup.padding = new RectOffset(5, 5, 5, 5);
        layoutGroup.childAlignment = TextAnchor.UpperLeft;
        layoutGroup.childControlWidth = true;
        layoutGroup.childControlHeight = false;
        layoutGroup.childForceExpandWidth = true;
        layoutGroup.childForceExpandHeight = false;

       
        ContentSizeFitter sizeFitter = journalUI.journalEntriesContainer.GetComponent<ContentSizeFitter>();
        if (sizeFitter == null)
        {
            sizeFitter = journalUI.journalEntriesContainer.AddComponent<ContentSizeFitter>();
            Debug.Log("Добавлен ContentSizeFitter");
        }

        sizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        sizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Debug.Log("Layout журнала автоматически настроен!");
    }

    [ContextMenu("Исправить префаб кнопки")]
    void FixButtonPrefab()
    {
        if (GetComponent<JournalUI>().journalEntryButtonPrefab == null)
        {
            Debug.LogError("Префаб кнопки не назначен!");
            return;
        }

        
        Debug.Log("Откройте префаб кнопки и настройте:");
        Debug.Log("1. Anchor: Top Stretch");
        Debug.Log("2. Height: 40");
        Debug.Log("3. Pos Y: 0");
    }
}
