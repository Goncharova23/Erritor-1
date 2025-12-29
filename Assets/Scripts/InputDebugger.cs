using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputDebugger : MonoBehaviour
{
    public void OnMove(InputValue value)
    {
        Debug.Log($"MOVE: {value.Get<Vector2>()}");
    }

    public void OnJump(InputValue value)
    {
        Debug.Log($"JUMP: {value.isPressed}");
    }
}
