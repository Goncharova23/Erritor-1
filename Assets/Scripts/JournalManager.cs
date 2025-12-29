using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JournalManager : MonoBehaviour
{
    public static JournalManager Instance { get; private set; }

    
    [System.Serializable]
    public class JournalEntry
    {
        public string entryID;
        public string title;
        [TextArea(5, 15)]
        public string text;
        public Sprite icon;
        public bool isNew = true;
        public bool hasBeenViewed = false;
    }

    [System.Serializable]
    public class DatabaseEntry
    {
        public string scanID;
        public string name;
        [TextArea(3, 10)]
        public string description;
        [TextArea(2, 5)]
        public string vulnerability;
        public Sprite scanSprite;
        public bool isNew = true;
    }

    
    public List<JournalEntry> journalEntries = new List<JournalEntry>();
    public List<DatabaseEntry> databaseEntries = new List<DatabaseEntry>();

    
    public delegate void JournalUpdated();
    public static event JournalUpdated OnJournalUpdated;

    public delegate void DatabaseUpdated();
    public static event DatabaseUpdated OnDatabaseUpdated;

    void Awake()
    {
        
        InitializeSingleton();
    }

    void InitializeSingleton()
    {
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject); 
            Debug.Log("JournalManager создан");
        }
        else if (Instance != this)
        {
            Debug.LogWarning($"Уничтожаем дубликат JournalManager: {gameObject.name}");
            Destroy(gameObject);
        }
    }

    
    public void AddLogEntry(string id, string title, string text, Sprite icon)
    {
        
        if (string.IsNullOrEmpty(id))
        {
            Debug.LogError("Попытка добавить запись с пустым ID!");
            return;
        }

        if (!journalEntries.Exists(entry => entry.entryID == id))
        {
            JournalEntry newEntry = new JournalEntry
            {
                entryID = id,
                title = title ?? "Без названия",
                text = text ?? "",
                icon = icon,
                isNew = true,
                hasBeenViewed = false
            };

            journalEntries.Add(newEntry);

            
            journalEntries.Sort((a, b) => string.Compare(a.entryID, b.entryID));

            
            SafeInvokeJournalUpdated();

            Debug.Log($"Добавлена запись: '{title}' (ID: {id})");
        }
        else
        {
            Debug.Log($"Запись уже существует: {id}");
        }
    }

    
    public void AddDatabaseEntry(string id, string name, string description, string vulnerability, Sprite sprite)
    {
        if (string.IsNullOrEmpty(id))
        {
            Debug.LogError("Попытка добавить сканирование с пустым ID!");
            return;
        }

        if (!databaseEntries.Exists(entry => entry.scanID == id))
        {
            DatabaseEntry newEntry = new DatabaseEntry
            {
                scanID = id,
                name = name ?? "Неизвестный объект",
                description = description ?? "",
                vulnerability = vulnerability ?? "",
                scanSprite = sprite,
                isNew = true
            };

            databaseEntries.Add(newEntry);

            
            SafeInvokeDatabaseUpdated();

            Debug.Log($"Добавлен объект в БД: '{name}' (ID: {id})");
        }
    }

    
    void SafeInvokeJournalUpdated()
    {
        try
        {
            OnJournalUpdated?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка при вызове JournalUpdated: {e.Message}");
        }
    }

    void SafeInvokeDatabaseUpdated()
    {
        try
        {
            OnDatabaseUpdated?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка при вызове DatabaseUpdated: {e.Message}");
        }
    }

    
    public void MarkEntryAsViewed(string entryID)
    {
        if (string.IsNullOrEmpty(entryID)) return;

        JournalEntry entry = journalEntries.Find(e => e.entryID == entryID);
        if (entry != null && entry.isNew)
        {
            entry.isNew = false;
            entry.hasBeenViewed = true;
            SafeInvokeJournalUpdated();

            Debug.Log($"Запись помечена как прочитанная: {entryID}");
        }
    }

    
    public void MarkScanAsViewed(string scanID)
    {
        if (string.IsNullOrEmpty(scanID)) return;

        DatabaseEntry entry = databaseEntries.Find(e => e.scanID == scanID);
        if (entry != null && entry.isNew)
        {
            entry.isNew = false;
            SafeInvokeDatabaseUpdated();
        }
    }

    
    public JournalEntry GetJournalEntry(string id)
    {
        return journalEntries.Find(entry => entry.entryID == id);
    }

    
    public bool HasEntry(string id)
    {
        return journalEntries.Exists(entry => entry.entryID == id);
    }

    
    [ContextMenu("Очистить все записи")]
    public void ClearAllEntries()
    {
        journalEntries.Clear();
        databaseEntries.Clear();
        SafeInvokeJournalUpdated();
        SafeInvokeDatabaseUpdated();
        Debug.Log("Все записи очищены");
    }

    [ContextMenu("Показать статистику")]
    public void ShowStats()
    {
        Debug.Log($"=== СТАТИСТИКА ЖУРНАЛА ===");
        Debug.Log($"Записей в журнале: {journalEntries.Count}");
        Debug.Log($"Объектов в БД: {databaseEntries.Count}");

        int newEntries = journalEntries.FindAll(e => e.isNew).Count;
        Debug.Log($"Непрочитанных записей: {newEntries}");
    }

    
    void OnDestroy()
    {
        Cleanup();
    }

    void Cleanup()
    {
        Debug.Log("JournalManager очищается...");

        
        journalEntries.Clear();
        databaseEntries.Clear();

        
        OnJournalUpdated = null;
        OnDatabaseUpdated = null;

        
        if (Instance == this)
        {
            Instance = null;
        }
    }

    
    void OnDisable()
    {
        
        // System.GC.Collect();
    }
}
