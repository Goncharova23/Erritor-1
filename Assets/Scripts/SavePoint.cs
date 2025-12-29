using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SavePoint : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public GameObject pressEUI;
    public ParticleSystem saveParticles;
   

    [Header("Save Settings")]
    public string saveID; 
    public bool isActive = false;

    [Header("Events")]
    public UnityEvent onSaveActivated;
    public UnityEvent onPlayerEnter;
    public UnityEvent onPlayerExit;

    private bool playerInRange = false;
    private PlayerController player;

    void Start()
    { 
            
            if (string.IsNullOrEmpty(saveID))
            {
                saveID = "save_" + transform.position.ToString();
            }

            
            CheckIfAlreadyActivated();

           
            if (pressEUI != null)
                pressEUI.SetActive(false);
        }

        void CheckIfAlreadyActivated()
        {
           
            if (SimpleSaveSystem.IsPointActivated(saveID))
            {

                isActive = true;
            }
        }

        void Update()
        {
            if (playerInRange && Input.GetKeyDown(KeyCode.E) && !isActive)
            {
                ActivateSave();
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = true;
                player = other.GetComponent<PlayerController>();

                if (!isActive)
                {
                    if (pressEUI != null)
                        pressEUI.SetActive(true);
                }

                onPlayerEnter?.Invoke();
                animator.SetBool("PlayerNear", true);
            }
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = false;
                player = null;

                if (pressEUI != null)
                    pressEUI.SetActive(false);

                onPlayerExit?.Invoke();
                animator.SetBool("PlayerNear", false);
            }
        }

        void ActivateSave()
        {
       
        if (isActive) return;

        isActive = true;
        Debug.Log("Save point activated: " + saveID);

        
        animator.SetTrigger("Activate");

        
        if (saveParticles != null)
            saveParticles.Play();



        
        if (pressEUI != null)
           pressEUI.SetActive(false);

       
        SaveGame();

        
        onSaveActivated?.Invoke();
    }





        void SaveGame()
        {
        if (player != null)
        {
            
            int playerHealth = 100;
            Destructible playerDestructible = player.GetComponent<Destructible>();
            if (playerDestructible != null)
            {
                playerHealth = playerDestructible.currentHealth;
            }

            
            SimpleSaveSystem.SavePlayerData(player.transform.position, playerHealth);
            SimpleSaveSystem.SavePointActivated(saveID, transform.position);

            Debug.Log("Game saved at: " + saveID);
        }

    }
    
    

  
    public void OnSaveAnimationComplete()
    {
        
    }
}

