using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SimpleSaveSystem 
{
    public static void SavePlayerData(Vector3 position, int health)
    {
        PlayerPrefs.SetFloat("PlayerPosX", position.x);
        PlayerPrefs.SetFloat("PlayerPosY", position.y);
        PlayerPrefs.SetFloat("PlayerPosZ", position.z);
        PlayerPrefs.SetInt("PlayerHealth", health);

        PlayerPrefs.Save();
        Debug.Log("Game saved using PlayerPrefs");
    }

   
    public static void SavePointActivated(string saveID, Vector3 position)
    {
        PlayerPrefs.SetString("LastSavePointID", saveID);
        PlayerPrefs.SetFloat("SavePosX", position.x);
        PlayerPrefs.SetFloat("SavePosY", position.y);
        PlayerPrefs.SetFloat("SavePosZ", position.z);

        
        string allPoints = PlayerPrefs.GetString("ActivatedPoints", "");
        if (!allPoints.Contains(saveID))
        {
            allPoints += (string.IsNullOrEmpty(allPoints) ? "" : ",") + saveID;
            PlayerPrefs.SetString("ActivatedPoints", allPoints);
        }

        PlayerPrefs.Save();
    }

    
    public static Vector3 LoadPlayerPosition()
    {
        float x = PlayerPrefs.GetFloat("PlayerPosX", 0f);
        float y = PlayerPrefs.GetFloat("PlayerPosY", 0f);
        float z = PlayerPrefs.GetFloat("PlayerPosZ", 0f);
        return new Vector3(x, y, z);
    }

    
    public static int LoadPlayerHealth()
    {
        return PlayerPrefs.GetInt("PlayerHealth", 100);
    }

   
    public static bool IsPointActivated(string saveID)
    {
        string allPoints = PlayerPrefs.GetString("ActivatedPoints", "");
        return allPoints.Contains(saveID);
    }

    
    public static string GetLastSavePointID()
    {
        return PlayerPrefs.GetString("LastSavePointID", "");
    }

    
    public static Vector3 GetLastSavePosition()
    {
        float x = PlayerPrefs.GetFloat("SavePosX", 0f);
        float y = PlayerPrefs.GetFloat("SavePosY", 0f);
        float z = PlayerPrefs.GetFloat("SavePosZ", 0f);
        return new Vector3(x, y, z);
    }

    
    public static void ResetSave()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("All saves reset");
    }

    
    public static bool HasSaveData()
    {
        return PlayerPrefs.HasKey("LastSavePointID");
    }

    public static void SaveTabletCollected(string tabletID)
    {
        PlayerPrefs.SetInt($"Tablet_{tabletID}", 1);
        PlayerPrefs.Save();
    }

    public static bool IsTabletCollected(string tabletID)
    {
        return PlayerPrefs.GetInt($"Tablet_{tabletID}", 0) == 1;
    }

    public static List<string> GetCollectedTabletIDs()
    {
        List<string> collected = new List<string>();

        

        return collected;
    }
}
