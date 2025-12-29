using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorDebugger : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        StartCoroutine(FullAnimatorCheck());
    }

    IEnumerator FullAnimatorCheck()
    {
        yield return new WaitForSeconds(1);

        Debug.Log("=== ПОЛНАЯ ПРОВЕРКА ANIMATOR ===");

        
        if (animator == null)
        {
            Debug.LogError(" Animator компонент не найден!");
            yield break;
        }

        Debug.Log($" Animator найден: {animator.name}");

       
        if (animator.runtimeAnimatorController == null)
        {
            Debug.LogError(" Animator Controller не назначен!");
            yield break;
        }

        Debug.Log($" Controller: {animator.runtimeAnimatorController.name}");

        
        Debug.Log($"Параметры ({animator.parameterCount}):");
        bool hasAttack1 = false;
        bool hasAttack2 = false;
        bool hasIsAttacking = false;

        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            Debug.Log($"  - {param.name} ({param.type})");

            if (param.name == "Attack1") hasAttack1 = true;
            if (param.name == "Attack2") hasAttack2 = true;
            if (param.name == "IsAttacking") hasIsAttacking = true;
        }

        Debug.Log($"Attack1: {(hasAttack1 ? "Да" : "Нет")}");
        Debug.Log($"Attack2: {(hasAttack2 ? "Да" : "Нет")}");
        Debug.Log($"IsAttacking: {(hasIsAttacking ? "Да" : "Нет")}");

        
        Debug.Log("Тест: запуск Attack1 триггера...");
        animator.SetTrigger("Attack1");
        animator.SetBool("IsAttacking", true);

        // 5. Проверяем состояние через 0.5 секунды
        yield return new WaitForSeconds(0.5f);

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        Debug.Log($"Состояние через 0.5с: {GetStateName(state.fullPathHash)}");
        Debug.Log($"IsAttacking: {animator.GetBool("IsAttacking")}");

        
        animator.SetBool("IsAttacking", false);
    }

    string GetStateName(int hash)
    {
        
        if (hash == Animator.StringToHash("Base Layer.Idle")) return "Idle";
        if (hash == Animator.StringToHash("Base Layer.Run")) return "Run";
        if (hash == Animator.StringToHash("Base Layer.Jump")) return "Jump";
        if (hash == Animator.StringToHash("Base Layer.Attack1")) return "Attack1";
        if (hash == Animator.StringToHash("Base Layer.Attack2")) return "Attack2";
        return $"Unknown ({hash})";
    }

    void Update()
    {
       
        if (Input.GetKeyDown(KeyCode.F1))
        {
            Debug.Log("F1: Attack1");
            animator.SetTrigger("Attack1");
            animator.SetBool("IsAttacking", true);
        }

        if (Input.GetKeyDown(KeyCode.F2))
        {
            Debug.Log("F2: Attack2");
            animator.SetTrigger("Attack2");
        }

        if (Input.GetKeyDown(KeyCode.F3))
        {
            Debug.Log("F3: Reset");
            animator.SetBool("IsAttacking", false);
            animator.ResetTrigger("Attack1");
            animator.ResetTrigger("Attack2");
        }
    }
}
