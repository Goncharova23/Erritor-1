using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    
    void Start()
    {
        if (PlayerPrefs.HasKey("SpawnPosX"))
        {
            float x = PlayerPrefs.GetFloat("SpawnPosX");
            float y = PlayerPrefs.GetFloat("SpawnPosY");

            
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.position = new Vector2(x, y);
                Debug.Log($"Игрок перемещен в позицию: ({x}, {y})");
            }

            
            PlayerPrefs.DeleteKey("SpawnPosX");
            PlayerPrefs.DeleteKey("SpawnPosY");
        }


    }

  
    void Update()
    {
        
    }
}
