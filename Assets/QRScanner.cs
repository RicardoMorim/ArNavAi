using System.Collections;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using WaypointNameSpace;
using ZXing;
using ZXing.Common;

public class QRScanner : MonoBehaviour
{
    [Header("AR Camera")]
    [SerializeField]
    private ARCameraManager arCameraManager;

    [Header("UI")]
    [SerializeField]
    private RawImage cameraDisplay;

    [SerializeField]
    private Text resultText;

    [Header("Navigation")]
    [SerializeField]
    private MapManager mapManager;

    [Header("Scanning Settings")]
    [SerializeField]
    private float scanInterval = 0.5f; // Limit scanning frequency

    [SerializeField]
    private bool continuousScanning = false;

    [Header("Debug")]
    [SerializeField]
    private bool showQRDebug = false;

    [SerializeField]
    private GameObject qrDebugPanel;

    private IBarcodeReader barcodeReader;
    private bool isScanning = true;
    private bool isProcessing = false;
    private float lastScanTime = 0f;

    void Start()
    {
        // Hide QR debug UI by default
        if (qrDebugPanel != null)
            qrDebugPanel.SetActive(showQRDebug);

        if (resultText != null)
            resultText.gameObject.SetActive(showQRDebug);

        if (cameraDisplay != null)
            cameraDisplay.gameObject.SetActive(showQRDebug);

        // Get AR Camera Manager if not assigned
        if (arCameraManager == null)
            arCameraManager = FindObjectOfType<ARCameraManager>();

        // Initialize barcode reader
        if (arCameraManager != null)
        {
            barcodeReader = new BarcodeReader();
            arCameraManager.frameReceived += OnCameraFrameReceived;
            Debug.Log("QR Scanner initialized");
        }
        else
        {
            Debug.LogError("AR Camera Manager not found!");
        }
    }

    [ContextMenu("Toggle QR Debug")]
    public void ToggleQRDebug()
    {
        showQRDebug = !showQRDebug;

        if (qrDebugPanel != null)
            qrDebugPanel.SetActive(showQRDebug);

        if (resultText != null)
            resultText.gameObject.SetActive(showQRDebug);

        if (cameraDisplay != null)
            cameraDisplay.gameObject.SetActive(showQRDebug);

        Debug.Log($"QR Debug: {(showQRDebug ? "ON" : "OFF")}");
    }

    void OnCameraFrameReceived(ARCameraFrameEventArgs eventArgs)
    {
        if (!isScanning || isProcessing)
            return;

        // Limit scanning frequency to avoid performance issues
        if (Time.time - lastScanTime < scanInterval)
            return;

        lastScanTime = Time.time;
        TryDecodeFromARCamera();
    }

    void TryDecodeFromARCamera()
    {
        if (arCameraManager.TryAcquireLatestCpuImage(out XRCpuImage image))
        {
            // Convert image to readable format
            StartCoroutine(ProcessImage(image));
            // Note: image.Dispose() is called in the coroutine after processing
        }
    }

    IEnumerator ProcessImage(XRCpuImage image)
    {
        isProcessing = true;

        try
        {
            var conversionParams = new XRCpuImage.ConversionParams
            {
                inputRect = new RectInt(0, 0, image.width, image.height),
                outputDimensions = new Vector2Int(image.width / 2, image.height / 2), // Reduce resolution for performance
                outputFormat = TextureFormat.RGBA32,
                transformation = XRCpuImage.Transformation.MirrorY,
            };

            // Create buffer
            int size = image.GetConvertedDataSize(conversionParams);
            var buffer = new NativeArray<byte>(size, Allocator.Temp);

            try
            {
                // Convert image
                image.Convert(conversionParams, buffer);

                // Create texture
                Texture2D texture = new Texture2D(
                    conversionParams.outputDimensions.x,
                    conversionParams.outputDimensions.y,
                    TextureFormat.RGBA32,
                    false
                );

                texture.LoadRawTextureData(buffer);
                texture.Apply();

                // Decode with ZXing
                var result = barcodeReader.Decode(
                    texture.GetPixels32(),
                    texture.width,
                    texture.height
                );

                if (result != null)
                {
                    Debug.Log("QR Code detected: " + result.Text);

                    // Update UI on main thread
                    if (resultText != null)
                    {
                        resultText.text = "QR: " + result.Text;
                    }

                    // Process the QR code result
                    ProcessQRResult(result.Text);
                }

                // Clean up texture
                if (texture != null)
                {
                    DestroyImmediate(texture);
                }
            }
            finally
            {
                // Always dispose buffer
                if (buffer.IsCreated)
                {
                    buffer.Dispose();
                }
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error processing QR image: " + ex.Message);
        }
        finally
        {
            // Always dispose the image
            image.Dispose();
            isProcessing = false;
        }

        yield return null;
    }

    void ProcessQRResult(string qrText)
    {
        if (mapManager != null)
        {
            var waypoint = mapManager.GetWaypointById(qrText);
            if (waypoint != null)
            {
                Debug.Log($"Found waypoint: {waypoint.WaypointId}");
                OnWaypointFound(waypoint);
            }
            else
            {
                Debug.LogWarning($"No waypoint found with ID: {qrText}");
            }
        }

        // Stop scanning after successful read (unless continuous scanning is enabled)
        if (!continuousScanning)
        {
            isScanning = false;
            Debug.Log("QR scanning stopped after successful detection");
        }
    }

    public void StartScanning()
    {
        isScanning = true;
        Debug.Log("QR scanning started");
    }

    public void StopScanning()
    {
        isScanning = false;
        Debug.Log("QR scanning stopped");
    }

    public void ToggleScanning()
    {
        isScanning = !isScanning;
        Debug.Log($"QR scanning {(isScanning ? "started" : "stopped")}");
    }

    void OnDestroy()
    {
        if (arCameraManager != null)
        {
            arCameraManager.frameReceived -= OnCameraFrameReceived;
        }
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            isScanning = false;
        }
    }

    void OnWaypointFound(Waypoint waypoint)
    {
        Debug.Log($"Waypoint found: {waypoint.WaypointId} at position {waypoint.Position}");

        // Get position tracker and calibrate
        var positionTracker = FindObjectOfType<PositionTracker>();
        if (positionTracker != null)
        {
            positionTracker.CalibrateFromQR(waypoint);
        }

        // Auto-start navigation to a destination
        var arNavigator = FindObjectOfType<ARNavigator>();
        if (arNavigator != null)
        {
            // You can add logic here to start navigation
            Debug.Log("Ready for navigation from calibrated position");
        }
    }
}
