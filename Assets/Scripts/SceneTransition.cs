using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [Header("Transition Setting")]
    public string nextSceneName;
    public Vector2 playerSpawnPosition;

    [Header("Visual Feedback")]
    public GameObject interactionPrompt;

    private bool canInteract = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = true;
            if (interactionPrompt != null)
                interactionPrompt.SetActive(true);

            Debug.Log("Игрок у перехода. Нажми E для перехода");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = false;
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
        }
    }


    void Update()
    {
        if (canInteract && Input.GetKeyDown(KeyCode.E))
        {
            TransitionToNextScene();
        }

    }

    void TransitionToNextScene()
    {
        Debug.Log($"Переход на сцену: {nextSceneName}");

        
        PlayerPrefs.SetFloat("SpawnPosX", playerSpawnPosition.x);
        PlayerPrefs.SetFloat("SpawnPosY", playerSpawnPosition.y);
        PlayerPrefs.Save();

       
        SceneManager.LoadScene(nextSceneName);
    }
}
