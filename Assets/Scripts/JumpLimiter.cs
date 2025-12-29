using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpLimiter : MonoBehaviour
{
    public static JumpLimiter Instance;

    private float lastJumpTime = 0f;
    public float minJumpInterval = 0.3f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public bool CanJump()
    {
        if (Time.time - lastJumpTime >= minJumpInterval)
        {
            lastJumpTime = Time.time;
            return true;
        }
        return false;
    }

    void Update()
    {
        
    }
}
