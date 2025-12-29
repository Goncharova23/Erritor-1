using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ScannerAbility : MonoBehaviour
{
    [Header("Scanner Settings")]
    public float scanRange = 5f;
    public float scanDuration = 2f;
    public LayerMask scanLayerMask;

    [Header("UI References")]
    public TextMeshProUGUI scanInfoText;
    public GameObject scanPanel;
    public Image scanProgressBar;

    [Header("Input")]
    public PlayerInputAction playerInputAction;

    private HashSet<string> scannedObjects = new HashSet<string>();
    private bool isScanning = false;
    private float scanTimer = 0f;
    private ScannableObject currentTarget;

    void Awake()
    {
        playerInputAction = new PlayerInputAction();
        scanLayerMask = LayerMask.GetMask("Default", "Ground", "Destructible");

        if (scanPanel != null) scanPanel.SetActive(false);
        if (scanInfoText != null) scanInfoText.text = "";
    }

    private void OnEnable()
    {
        playerInputAction.Player.Enable();
        playerInputAction.Player.Scan.performed += OnScan;
    }

    private void OnDisable()
    {
        playerInputAction.Player.Scan.performed -= OnScan;
        playerInputAction.Player.Disable();
    }

    void OnScan(InputAction.CallbackContext context)
    {
        if (isScanning)
        {
            CancelScan();
        }
        else
        {
            StartScan();
        }
    }

    void FindScanTarget()
    {
        Vector2 direction = GetPlayerFacingDirection();
        Vector2 origin = (Vector2)transform.position + direction * 0.5f;

        RaycastHit2D hit = Physics2D.Raycast(origin, direction, scanRange, scanLayerMask);


        Debug.DrawRay(origin, direction * scanRange, Color.cyan, 0.1f);

        if (hit.collider != null)
        {
            ScannableObject scannable = hit.collider.GetComponent<ScannableObject>();
            if (scannable != null && scannable != currentTarget)
            {
                currentTarget = scannable;
                ShowScanPrompt(scannable.objectName);
            }
        }
        else if (currentTarget != null)
        {
            currentTarget = null;
            HideScanPrompt();
        }
    }

    void ShowScanPrompt(string objectName)
    {
        if (scanInfoText != null)
        {
            scanInfoText.text = $"Press C to scan: {objectName}";
        }
    }

    void HideScanPrompt()
    {
        if (scanInfoText != null)
        {
            scanInfoText.text = "";
        }
    }
    void StartScan()
    {
        if (currentTarget == null) return;

        isScanning = true;
        scanTimer = 0f;

        if (scanPanel != null) scanPanel.SetActive(true);
        if (scanProgressBar != null) scanProgressBar.fillAmount = 0f;

        Debug.Log($"Starting scan: {currentTarget.objectName}");
    }

    void UpdateScan()
    {
        scanTimer += Time.deltaTime;


        if (scanProgressBar != null)
        {
            scanProgressBar.fillAmount = scanTimer / scanDuration;
        }

        Vector2 direction = GetPlayerFacingDirection();
        Vector2 origin = (Vector2)transform.position + direction * 0.5f;
        RaycastHit2D hit = Physics2D.Raycast(origin, direction, scanRange, scanLayerMask);

        if (hit.collider == null || hit.collider.GetComponent<ScannableObject>() != currentTarget)
        {
            CancelScan();
            return;
        }


        if (scanTimer >= scanDuration)
        {
            CompleteScan();
        }
    }

    void CompleteScan()
    {
        if (currentTarget != null)
        {

            scannedObjects.Add(currentTarget.objectID);


            ShowScanResult(currentTarget);

            Debug.Log($"Scanned: {currentTarget.objectName}");
            Debug.Log($"Total scanned objects: {scannedObjects.Count}");
        }

        isScanning = false;
        currentTarget = null;


        if (scanPanel != null) scanPanel.SetActive(false);
    }

    void ShowScanResult(ScannableObject scannedObject)
    {
        if (scanInfoText != null)
        {
            string resultText = $"SCANNED: {scannedObject.objectName}\n";
            resultText += $"Category: {scannedObject.scanCategory}\n";
            resultText += $"{scannedObject.scanDescription}";

            scanInfoText.text = resultText;
        }

        
        scannedObject.OnScanned();

        
        StartCoroutine(HideScanResultAfterDelay(3f));
    }

    System.Collections.IEnumerator HideScanResultAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        HideScanPrompt();
    }

    void CancelScan()
    {
        isScanning = false;
        scanTimer = 0f;

        if (scanPanel != null) scanPanel.SetActive(false);
        if (scanProgressBar != null) scanProgressBar.fillAmount = 0f;

        Debug.Log("Scan cancelled");
    }

    Vector2 GetPlayerFacingDirection()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            return spriteRenderer.flipX ? Vector2.left : Vector2.right;
        }



        return Vector2.right;
    }

        void Update()
        {
            if (isScanning)
            {
                UpdateScan();
            }
            else
            {
                FindScanTarget();
            }
        }
    
}
