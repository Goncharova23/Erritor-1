using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CrystalEmitterAbility : MonoBehaviour
{
    [Header("Crystal Emitter Settings")]
    public GameObject energyPlatformPrefab;
    public float platformDuration = 3f;
    public float maxCreationDistance = 5f;

    public float minCreationDistance = 1f;

    [Header("Input Settings")]
    public float holdThreshold = 0.25f;

    [Header("Direction Offsets")]
    public Vector2 upOffset = new Vector2(0, 3f);
    public Vector2 downOffset = new Vector2(0, -2f);
    public Vector2 forwardOffset = new Vector2(2f, 0);
    public Vector2 backOffset = new Vector2(-2f, 0);

    [Header("Staircase System")]
    public bool enableStaircaseMode = true;
    public float stairStepHeight = 1.5f; // Высота ступеньки
    public float maxStairLength = 5;     // Максимальное количество платформ в лестнице
    public float stairResetTime = 3f;
    //private bool isInStaircaseMode = false;

    [Header("Platform Size")]
    public Vector2 platformSize = new Vector2(1f, 0.3f);

    [Header("Platform Settings")]
    public Vector2 platformColliderSize = Vector2.one;

    [Header("Raycast Settings")]
    public float raycastSafetyMargin = 0.1f; 
    public bool visualizeRays = true;
    public Color validRayColor = Color.green;
    public Color invalidRayColor = Color.red;


    [Header("Input")]
    public PlayerInputAction playerInputAction;

    

    [Header("References")]
    private SpriteRenderer playerSpriteRenderer;
    private PlayerController playerController;
    private Transform emitterPoint;
    private Camera mainCamera;

    [Header("Layer Masks")]
    public LayerMask groundLayer = 1 << 6;


    private List<Vector2> stairPlatformPositions = new List<Vector2>();
    private float lastStairPlatformTime = 0f;
    private float holdTimer = 0f;
    private bool isHoldingButton = false;
    private Vector2 selectedDirection = Vector2.zero;
    private bool isChoosingDirection = false;
    private Vector2 lastCheckedPosition = Vector2.zero;
    private bool lastPositionWasValid = false;




    void Awake()
    {
        emitterPoint = transform.Find("CrystalEmitter");
        if (emitterPoint == null)
        {
            Debug.LogError("CrystalEmitter not found on Player!");
            return;
        }

        playerSpriteRenderer = GetComponent<SpriteRenderer>();
        if (playerSpriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer not found on Player!");
        }

        mainCamera = Camera.main;
        playerInputAction = new PlayerInputAction();

        playerController = GetComponent<PlayerController>();
        if (playerController == null)
        {
            playerController = GetComponentInParent<PlayerController>();
        }


        if (groundLayer.value == 0)
        {
            groundLayer = LayerMask.GetMask("Default");
        }
        if (energyPlatformPrefab != null)
        {
            Collider2D prefabCollider = energyPlatformPrefab.GetComponent<Collider2D>();
            if (prefabCollider != null)
            {
                platformColliderSize = prefabCollider.bounds.size;
                //Debug.Log($"Platform size: {platformColliderSize}");
            }
        }
    }

    private void OnEnable()
    {
        playerInputAction.Player.Enable();
        playerInputAction.Player.CrystalEmitter.performed += OnCrystalEmitter;
        playerInputAction.Player.CrystalEmitter.canceled += OnCrystalEmitterReleased;
    }

    private void OnDisable()
    {
        playerInputAction.Player.CrystalEmitter.performed -= OnCrystalEmitter;
        playerInputAction.Player.CrystalEmitter.canceled -= OnCrystalEmitterReleased;
        playerInputAction.Player.Disable();
    }

   
    

    void OnCrystalEmitter(InputAction.CallbackContext context)
    {
        if (context.performed && !isHoldingButton)
        {
            isHoldingButton = true;
            holdTimer = 0f;
            selectedDirection = Vector2.zero;
            isChoosingDirection = false;

            //Debug.Log("Platform button pressed - start holding");
        }
    }


    void OnCrystalEmitterReleased(InputAction.CallbackContext context)
    {
        if (context.canceled && isHoldingButton)
        {
            if (selectedDirection != Vector2.zero)
            {
               
                Vector2 createPosition = CalculatePlatformPosition(selectedDirection);

                if (CanCreatePlatformAt(createPosition))
                {
                    CreateDirectionalPlatform(selectedDirection);
                    //Debug.Log($"Created directional platform: {selectedDirection}");
                }
                else
                {
                    //Debug.Log($"Cannot create platform at {createPosition} - position blocked");
                   
                }
            }
            else if (holdTimer > 0 && holdTimer < holdThreshold)
            {
                CreateAutoPlatform();
                //Debug.Log("Quick tap - auto platform");
            }

            isHoldingButton = false;
            selectedDirection = Vector2.zero;
            isChoosingDirection = false;
            HideDirectionPreview();
        }
    }

    void Update()
    {
        if (isHoldingButton)
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= holdThreshold && !isChoosingDirection)
            {
                isChoosingDirection = true;
                //Debug.Log("Hold detected - now choose direction (arrows/right stick/mouse)");
                ShowDirectionPreview(Vector2.zero);
            }

            if (isChoosingDirection)
            {
                Vector2 directionInput = GetDirectionInput();

                if (directionInput != Vector2.zero)
                {
                    Vector2 newDirection = SnapTo4Directions(directionInput);

                    if (newDirection != selectedDirection)
                    {
                        selectedDirection = newDirection;
                        ShowDirectionPreview(selectedDirection);
                        //Debug.Log($"Direction selected: {GetDirectionName(selectedDirection)}");
                    }
                }
            }
        }

        // Визуализация 
        if (isChoosingDirection && selectedDirection != Vector2.zero)
        {
            Vector2 platformPos = CalculatePlatformPosition(selectedDirection);
            lastCheckedPosition = platformPos;
            lastPositionWasValid = CanCreatePlatformAt(platformPos);

            Debug.DrawLine(emitterPoint.position, platformPos, Color.cyan, Time.deltaTime);

            
            Color statusColor = lastPositionWasValid ? Color.green : Color.red;
            Debug.DrawRay(platformPos, Vector2.up * 0.3f, statusColor, Time.deltaTime);

            
            if (visualizeRays)
            {
                VisualizePlatformCheck(platformPos);
            }
        }

        if (stairPlatformPositions.Count > 0 && Time.time - lastStairPlatformTime > stairResetTime)
        {
            stairPlatformPositions.Clear();
            //Debug.Log("Staircase reset (timeout)");
        }

        
        if (playerController != null && playerController.isGrounded)
        {
            Rigidbody2D rb = playerController.GetComponent<Rigidbody2D>();
            if (rb != null && rb.velocity.magnitude > 2f)
            {
                stairPlatformPositions.Clear();
                //Debug.Log("Staircase reset (player moving)");
            }
        }
    }

    bool CanCreatePlatformAt(Vector2 position)
    {
        //Debug.Log($"--- CanCreatePlatformAt at {position} ---");

        
        float distanceToPlayer = Vector2.Distance(position, transform.position);
        //Debug.Log($"   Distance: {distanceToPlayer}");

        if (distanceToPlayer > maxCreationDistance)
        {
            //Debug.Log($"   FAIL: Too far ({distanceToPlayer} > {maxCreationDistance})");
            return false;
        }

        if (distanceToPlayer < minCreationDistance)
        {
           // Debug.Log($"   FAIL: Too close ({distanceToPlayer} < {minCreationDistance})");
            return false;
        }

       
        float checkRadius = 0.5f;
        Collider2D overlap = Physics2D.OverlapCircle(position, checkRadius, groundLayer);

        if (overlap != null)
        {
           // Debug.Log($"   FAIL: Overlap with {overlap.name}");
            //Debug.DrawLine(position, overlap.transform.position, Color.red, 2f);
            return false;
        }

        //Debug.Log($"   SUCCESS: Position is clear");
        return true;

       
    }

    void VisualizePlatformCheck(Vector2 position)
    {
        Vector2 halfSize = platformSize * 0.5f;

        
        Vector2[] rayDirections = {
            Vector2.up,
            Vector2.down,
            Vector2.left,
            Vector2.right,
            new Vector2(0.7f, 0.7f).normalized,
            new Vector2(-0.7f, 0.7f).normalized,
            new Vector2(0.7f, -0.7f).normalized,
            new Vector2(-0.7f, -0.7f).normalized
        };

        foreach (Vector2 dir in rayDirections)
        {
            float rayLength = Mathf.Abs(dir.x * halfSize.x) + Mathf.Abs(dir.y * halfSize.y) + raycastSafetyMargin;
            RaycastHit2D hit = Physics2D.Raycast(position, dir, rayLength, groundLayer);

            Debug.DrawRay(position, dir * rayLength,
                         hit.collider != null ? invalidRayColor : validRayColor,
                         Time.deltaTime);
        }

        // Визуализация 
        Debug.DrawLine(
            position + new Vector2(-halfSize.x, -halfSize.y),
            position + new Vector2(halfSize.x, -halfSize.y),
            lastPositionWasValid ? Color.green : Color.red,
            Time.deltaTime
        );
        Debug.DrawLine(
            position + new Vector2(halfSize.x, -halfSize.y),
            position + new Vector2(halfSize.x, halfSize.y),
            lastPositionWasValid ? Color.green : Color.red,
            Time.deltaTime
        );
        Debug.DrawLine(
            position + new Vector2(halfSize.x, halfSize.y),
            position + new Vector2(-halfSize.x, halfSize.y),
            lastPositionWasValid ? Color.green : Color.red,
            Time.deltaTime
        );
        Debug.DrawLine(
            position + new Vector2(-halfSize.x, halfSize.y),
            position + new Vector2(-halfSize.x, -halfSize.y),
            lastPositionWasValid ? Color.green : Color.red,
            Time.deltaTime
        );
    }
    Vector2 GetDirectionInput()
    {

        Vector2 rightStick = playerInputAction.Player.Aim.ReadValue<Vector2>();
        if (rightStick.magnitude > 0.3f)
        {
            return rightStick.normalized;
        }


        Vector2 arrowInput = Vector2.zero;
        if (Input.GetKey(KeyCode.UpArrow)) arrowInput.y += 1;
        if (Input.GetKey(KeyCode.DownArrow)) arrowInput.y -= 1;
        if (Input.GetKey(KeyCode.LeftArrow)) arrowInput.x -= 1;
        if (Input.GetKey(KeyCode.RightArrow)) arrowInput.x += 1;

        if (arrowInput.magnitude > 0)
        {
            return arrowInput.normalized;
        }


        if (mainCamera != null && (Input.GetAxis("Mouse X") != 0 || Input.GetAxis("Mouse Y") != 0))
        {
            Vector2 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = (mouseWorld - (Vector2)transform.position).normalized;
            return direction;
        }

        return Vector2.zero;
    }

    Vector2 SnapTo4Directions(Vector2 input)
    {

        float angle = Mathf.Atan2(input.y, input.x) * Mathf.Rad2Deg;


        if (angle >= -45 && angle < 45) return Vector2.right;
        if (angle >= 45 && angle < 135) return Vector2.up;
        if (angle >= 135 || angle < -135) return Vector2.left;
        return Vector2.down;
    }

    void CreateDirectionalPlatform(Vector2 direction)
    {
        if (energyPlatformPrefab == null) return;

        Vector2 createPosition;

        if (enableStaircaseMode && direction == Vector2.down)
        {
            createPosition = CalculateStaircasePosition();
            lastStairPlatformTime = Time.time;
        }
        else
        {
            createPosition = CalculatePlatformPosition(direction);
            stairPlatformPositions.Clear();
        }

        
        if (!CanCreatePlatformAt(createPosition))
        {
            //Debug.Log($"Final check failed for position {createPosition}");

            
            Vector2 alternative = FindAlternativePosition(createPosition, direction);
            if (alternative != Vector2.zero && CanCreatePlatformAt(alternative))
            {
                //Debug.Log($"Using alternative position: {alternative}");
                createPosition = alternative;
            }
            else
            {
                //Debug.Log("No valid position found, cancelling platform creation");
                return;
            }
        }

        GameObject platform = Instantiate(energyPlatformPrefab, createPosition, Quaternion.identity);

        
        platform.layer = LayerMask.NameToLayer("Platform");
        platform.tag = "Platform";

        
        Destroy(platform, platformDuration);

        if (direction == Vector2.down)
        {
            stairPlatformPositions.Add(createPosition);
            if (stairPlatformPositions.Count > maxStairLength)
            {
                stairPlatformPositions.RemoveAt(0);
            }
            //Debug.Log($"Created stair step {stairPlatformPositions.Count} at {createPosition}");
        }
        else
        {
            //Debug.Log($"Created {GetDirectionName(direction)} platform at {createPosition}");
        }
    }

    Vector2 FindAlternativePosition(Vector2 originalPos, Vector2 direction)
    {
        
        for (int i = 1; i <= 3; i++)
        {
            Vector2 testPos = originalPos + Vector2.up * (i * 0.3f);
            if (CanCreatePlatformAt(testPos))
            {
                return testPos;
            }
        }

        
        Vector2 toPlayer = ((Vector2)transform.position - originalPos).normalized;
        for (int i = 1; i <= 3; i++)
        {
            Vector2 testPos = originalPos + toPlayer * (i * 0.3f);
            if (CanCreatePlatformAt(testPos))
            {
                return testPos;
            }
        }

        return Vector2.zero;
    }

    Vector2 CalculateStaircasePosition()
    {
        float facingSign = GetPlayerFacingSign(); 

        
        if (stairPlatformPositions.Count == 0 || Time.time - lastStairPlatformTime > stairResetTime)
        {
            stairPlatformPositions.Clear();

            
            Vector2 firstStep = GetPlayerFeetPosition() +
                               (Vector2.down * stairStepHeight) +
                               (Vector2.right * facingSign * 1.5f); 

            //Debug.Log($"Starting new staircase, facing: {(facingSign > 0 ? "right" : "left")}");
            return firstStep;
        }

       
        Vector2 lastPlatform = stairPlatformPositions[stairPlatformPositions.Count - 1];

        
        Vector2 nextStep = lastPlatform +
                          (Vector2.down * stairStepHeight) +
                          (Vector2.right * facingSign * 0.5f); 

        
        RaycastHit2D groundCheck = Physics2D.Raycast(nextStep, Vector2.down, 0.5f, groundLayer);
        if (groundCheck.collider != null)
        {
            
            nextStep.y = groundCheck.point.y + 0.3f;
            //Debug.Log("Adjusting step (ground nearby)");
        }

        return nextStep;

    }

    Vector2 GetPlayerFeetPosition()
    {
        return (Vector2)transform.position + Vector2.down * 0.1f;
    }

    void CreateAutoPlatform()
    {
        if (energyPlatformPrefab == null)
        {
            //Debug.LogWarning("EnergyPlatform prefab not assigned!");
            return;
        }

        Vector2 facingDir = GetPlayerFacingDirection();
        Vector2 autoPos = (Vector2)emitterPoint.position + facingDir * (maxCreationDistance / 2f);

        if (CanCreatePlatformAt(autoPos))
        {
            GameObject platform = Instantiate(energyPlatformPrefab, autoPos, Quaternion.identity);
            platform.layer = LayerMask.NameToLayer("Platform");
            platform.tag = "Platform";
            Destroy(platform, platformDuration);
            //Debug.Log($"Created auto platform at {autoPos}");
        }
        else
        {
            //Debug.Log($"Auto platform position {autoPos} is blocked");
        }
    }
  
    Vector2 CalculatePlatformPosition(Vector2 direction)
    {
        float offsetDistance = 0.7f; // Общее по умолчанию

        if (direction == Vector2.up)
        {
            offsetDistance = 0.8f; // Короче для верха
        }
        else if (direction == Vector2.down)
        {
            offsetDistance = 0.8f; // Еще короче для низа
        }
        else if (direction == Vector2.left || direction == Vector2.right)
        {
            offsetDistance = 0.8f; // Боковые направления
        }

        Vector2 worldDirection = direction;

        
        if (Mathf.Abs(direction.x) > 0.1f)
        {
            float facing = GetPlayerFacingSign();

            if (facing < 0)
            {
                if (direction == Vector2.right)
                    worldDirection = Vector2.left;
                else if (direction == Vector2.left)
                    worldDirection = Vector2.right;
            }
        }

        Vector2 basePos = (Vector2)emitterPoint.position + worldDirection * offsetDistance;

        // Ограничение дистанции
        float distance = Vector2.Distance(emitterPoint.position, basePos);
        if (distance > maxCreationDistance)
        {
            basePos = (Vector2)emitterPoint.position + worldDirection.normalized * maxCreationDistance;
        }

        if (direction == Vector2.up)
            basePos.y += 0.5f;
        else if (direction == Vector2.down)
            basePos.y -= 0.2f;

        return basePos;
    }


    Vector2 GetPlayerFacingDirection()
        {
            float scaleX = transform.localScale.x;
            return scaleX < 0 ? Vector2.right : Vector2.left;
        }

        float GetPlayerFacingSign()
        {
            float scaleX = transform.localScale.x;
            return scaleX < 0 ? 1 : -1;
        }

        string GetDirectionName(Vector2 direction)
        {
            if (direction == Vector2.up) return "UP";
            if (direction == Vector2.down) return "DOWN";
            if (direction == Vector2.right) return "RIGHT";
            if (direction == Vector2.left) return "LEFT";
            return "UNKNOWN";
        }

       
        void ShowDirectionPreview(Vector2 direction)
        {
        if (direction != Vector2.zero)
        {
            Vector2 platformPos = CalculatePlatformPosition(direction);
            Debug.DrawLine(emitterPoint.position, platformPos, Color.cyan, 0.1f);
        }
    }

        void HideDirectionPreview()
        {
            
            // if (directionUI != null) directionUI.Hide();
        }

        void OnGUI()
        {
        if (isChoosingDirection)
        {
            string message = "CHOOSE DIRECTION:\n";
            message += "• Arrows / Right Stick / Mouse\n";
            message += "• Release button to create\n";

            if (selectedDirection != Vector2.zero)
            {
                message += $"\nSelected: {GetDirectionName(selectedDirection)}";
                message += $"\nPosition: {lastCheckedPosition:F2}";
                message += $"\nStatus: {(lastPositionWasValid ? "VALID" : "BLOCKED")}";
            }

            GUI.Box(new Rect(Screen.width / 2 - 150, 50, 300, 120), message);
        }
        else if (isHoldingButton)
        {
            float progress = Mathf.Clamp01(holdTimer / holdThreshold);
            GUI.Box(new Rect(Screen.width / 2 - 100, 50, 200, 30), $"Hold for direction... {progress:P0}");
        }
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = Color.magenta;
        for (int i = 0; i < stairPlatformPositions.Count - 1; i++)
        {
            Gizmos.DrawLine(stairPlatformPositions[i], stairPlatformPositions[i + 1]);
            Gizmos.DrawWireSphere(stairPlatformPositions[i], 0.2f);
        }

        if (stairPlatformPositions.Count > 0)
        {
            Gizmos.DrawWireSphere(stairPlatformPositions[stairPlatformPositions.Count - 1], 0.3f);
        }

        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, maxCreationDistance);

        if (minCreationDistance > 0)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, minCreationDistance);
        }
    }

}


    

