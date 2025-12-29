using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("Настройки")]
    public Destructible playerDestructible;
    public int healthPerGear = 50; 
    [Header("UI Elements")]
    public Image[] gearImages; 
    public TMP_Text healthText;

    [Header("Эффекты")]
    public Animator damageAnimator;
    public string damageTrigger = "TakeDamage";
    public ParticleSystem gearBreakParticles;
    private float maxHealth;

    void Start()
    {
        if (playerDestructible == null)
        {
            playerDestructible = GameObject.FindGameObjectWithTag("Player")?.GetComponent<Destructible>();
        }

        if (playerDestructible != null)
        {
            playerDestructible.onHealthChanged.AddListener(UpdateHealthUI);
            playerDestructible.onDamageTaken.AddListener(OnDamageTaken);
            UpdateHealthUI();
        }
    }

    void UpdateHealthUI()
    {
        if (playerDestructible == null) return;

        int health = playerDestructible.currentHealth;

        
        if (healthText != null)
        {
            healthText.text = $"{health}/{playerDestructible.maxHealth}";

            
            if (health < playerDestructible.maxHealth * 0.3f)
            {
                healthText.color = Color.yellow;
            }
            else
            {
                healthText.color = Color.white;
            }
        }

        int fullGears = Mathf.CeilToInt((float)health / healthPerGear);

        

        Debug.Log($"HP: {health}, Шестеренок: {fullGears}");

        
        for (int i = 0; i < gearImages.Length; i++)
        {
            if (gearImages[i] == null) continue;

            if (i < fullGears)
            {
               
                gearImages[i].gameObject.SetActive(true);

                
                if (i == fullGears - 1 && health % healthPerGear != 0)
                {
                    
                    float fillPercent = (float)(health % healthPerGear) / healthPerGear;

                    if (fillPercent < 0.3f)
                    {
                       
                        gearImages[i].color = Color.Lerp(Color.red, Color.white, Mathf.PingPong(Time.time * 3f, 1f));
                    }
                    else
                    {
                        
                        Color color = Color.white;
                        color.a = 0.5f + (fillPercent * 0.5f); 
                        gearImages[i].color = color;
                    }
                }
                else
                {
                   
                    gearImages[i].color = Color.white;
                }
            }
            else
            {
                
                gearImages[i].gameObject.SetActive(false);
            }
        }

        if (health < maxHealth * 0.25f && health > 0)
        {
            StartCoroutine(CriticalHealthEffect());
        }
    }

    void OnDamageTaken()
    {
        
        if (damageAnimator != null)
        {
            damageAnimator.SetTrigger(damageTrigger);
        }

        
        if (gearBreakParticles != null)
        {
            int currentGears = playerDestructible.currentHealth / healthPerGear;
            int previousGears = (playerDestructible.currentHealth + 50) / healthPerGear; 

            if (previousGears > currentGears)
            {
                
                int brokenGearIndex = currentGears; 

                if (brokenGearIndex >= 0 && brokenGearIndex < gearImages.Length)
                {
                    
                    Vector3 particlePos = gearImages[brokenGearIndex].transform.position;
                    particlePos.z = -5; 

                    gearBreakParticles.transform.position = particlePos;
                    gearBreakParticles.Play();

                    Debug.Log($"Шестеренка #{brokenGearIndex + 1} потеряна!");
                }
            }
        }
    }

    System.Collections.IEnumerator CriticalHealthEffect()
    {
        
        while (playerDestructible.currentHealth < playerDestructible.maxHealth * 0.25f &&
               playerDestructible.currentHealth > 0)
        {
            foreach (Image gear in gearImages)
            {
                if (gear != null && gear.gameObject.activeSelf)
                {
                    gear.color = Color.Lerp(Color.red, Color.white, Mathf.PingPong(Time.time * 3f, 1f));
                }
            }

            if (healthText != null)
            {
                healthText.color = Color.Lerp(Color.red, Color.white, Mathf.PingPong(Time.time * 3f, 1f));
            }

            yield return null;
        }

        
        foreach (Image gear in gearImages)
        {
            if (gear != null) gear.color = Color.white;
        }
        if (healthText != null) healthText.color = Color.white;
    }
}
