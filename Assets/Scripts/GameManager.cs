using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Journal System")]
    public List<TabletEntry> collectedTablets = new List<TabletEntry>();

    void Awake()
    {
        if (instance == null) instance = this;
    }

    public void CollectTablet(int id, string title, string content)
    {

        if (!collectedTablets.Any(entry => entry.logID == id))
        {
            collectedTablets.Add(new TabletEntry(id, title, content));


            //UIManager.instance.ShowTabletNotification(title);
        }
    }
}

    [System.Serializable]
    public class TabletEntry
    {
        public int logID;
        public string title;
        public string content;
        public DateTime collectionTime;

        public TabletEntry(int id, string t, string c)
        {
            logID = id;
            title = t;
            content = c;
            collectionTime = DateTime.Now;
        }
    }
