using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    [Header("Input Actions")]
    public InputActionAsset inputActions;

    public string currentControlScheme { get; private set; }
    public bool isGamepadConnected { get; private set; }

    // События для уведомления о смене устройства
    public delegate void ControlSchemeChanged(string scheme);
    public static event ControlSchemeChanged OnControlSchemeChanged;

    // Действия для журнала
    private InputAction openJournalAction;
    private InputAction closeJournalAction;
    private InputAction interactAction;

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
            return;
        }

        InitializeInput();
    }

    void InitializeInput()
    {
        if (inputActions != null)
        {
            inputActions.Enable();
        }

        
        openJournalAction = new InputAction("OpenJournal", InputActionType.Button);
        openJournalAction.AddBinding("<Gamepad>/buttonNorth"); 
        openJournalAction.AddBinding("<Keyboard>/j");
        openJournalAction.Enable();

        
        closeJournalAction = new InputAction("CloseJournal", InputActionType.Button);
        closeJournalAction.AddBinding("<Gamepad>/buttonEast"); 
        closeJournalAction.AddBinding("<Keyboard>/escape");
        closeJournalAction.Enable();

       
        interactAction = new InputAction("Interact", InputActionType.Button);
        interactAction.AddBinding("<Gamepad>/buttonSouth"); 
        interactAction.AddBinding("<Gamepad>/rightTrigger");
        interactAction.AddBinding("<Keyboard>/e");
        interactAction.Enable();

        
        InputSystem.onActionChange += OnActionChange;

        
        CheckGamepadConnection();
    }

    void OnActionChange(object obj, InputActionChange change)
    {
        if (change == InputActionChange.ActionPerformed)
        {
            var action = obj as InputAction;
            if (action != null)
            {
                string deviceName = action.activeControl?.device?.name ?? "Keyboard";

                if (deviceName.Contains("Gamepad") || deviceName.Contains("Controller"))
                {
                    currentControlScheme = "Gamepad";
                    isGamepadConnected = true;
                }
                else
                {
                    currentControlScheme = "Keyboard";
                    isGamepadConnected = false;
                }

                OnControlSchemeChanged?.Invoke(currentControlScheme);
            }
        }
    }

    void CheckGamepadConnection()
    {
        isGamepadConnected = (Gamepad.current != null);
        currentControlScheme = isGamepadConnected ? "Gamepad" : "Keyboard";
    }

    void Update()
    {
        
        if (Time.frameCount % 60 == 0) 
        {
            bool wasConnected = isGamepadConnected;
            CheckGamepadConnection();

            if (wasConnected != isGamepadConnected)
            {
                OnControlSchemeChanged?.Invoke(currentControlScheme);
            }
        }
    }

    
    void OnGUI()
    {
        //GUILayout.BeginArea(new Rect(10, 10, 300, 200));
        //GUILayout.Label($"=== INPUT DEBUG ===");
        //GUILayout.Label($"Control Scheme: {currentControlScheme}");
        //GUILayout.Label($"Gamepad Connected: {isGamepadConnected}");
        //GUILayout.Label($"OpenJournal Triggered: {openJournalAction.triggered}");
        //GUILayout.Label($"OpenJournal WasPressedThisFrame: {openJournalAction.WasPressedThisFrame()}");
        //GUILayout.Label($"Keyboard J pressed: {Keyboard.current?.jKey.isPressed}");
        //GUILayout.Label($"Keyboard J wasPressed: {Keyboard.current?.jKey.wasPressedThisFrame}");
        //GUILayout.EndArea();
    }

    public string GetPickupPrompt()
    {
        if (isGamepadConnected)
        {
            return "";
        }
        else
        {
            return "";
        }
    }

    public string GetJournalPrompt()
    {
        if (isGamepadConnected)
        {
            return "";
        }
        else
        {
            return "";
        }
    }

    
    public bool IsOpenJournalPressed()
    {
        
        if (openJournalAction != null && openJournalAction.WasPressedThisFrame())
        {
            return true;
        }

        
        if (!isGamepadConnected && Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }

    
    public bool IsCloseJournalPressed()
    {
        if (closeJournalAction != null && closeJournalAction.WasPressedThisFrame())
        {
            return true;
        }

        
        if (!isGamepadConnected && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }

    
    public bool IsInteractPressed()
    {
        if (interactAction != null && interactAction.WasPressedThisFrame())
        {
            return true;
        }

        
        if (!isGamepadConnected && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }

    void OnDestroy()
    {
        InputSystem.onActionChange -= OnActionChange;

        openJournalAction?.Dispose();
        closeJournalAction?.Dispose();
        interactAction?.Dispose();

        if (inputActions != null)
        {
            inputActions.Disable();
        }
    }
}
