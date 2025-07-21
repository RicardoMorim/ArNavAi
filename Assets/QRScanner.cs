using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using WaypointNameSpace;
using ZXing;

public class QRScanner : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Camera arCamera;

    [SerializeField]
    private WaypointGraphManager graphManager;

    [SerializeField]
    private ARNavigator arNavigator;

    [SerializeField]
    private NavigationUI navigationUI;

    [Header("Scan Settings")]
    [SerializeField]
    private float scanInterval = 1.0f;

    private bool isScanning = false;

    void Start()
    {
        if (arCamera == null)
            arCamera = Camera.main;
        if (graphManager == null)
            graphManager = FindFirstObjectByType<WaypointGraphManager>();
        if (arNavigator == null)
            arNavigator = FindFirstObjectByType<ARNavigator>();
        if (navigationUI == null)
            navigationUI = FindFirstObjectByType<NavigationUI>();
    }

    public void StartScanning()
    {
        isScanning = true;
        StartCoroutine(ScanRoutine());
    }

    public void StopScanning()
    {
        isScanning = false;
        StopAllCoroutines();
        navigationUI.ExitScanningMode();
    }

    private IEnumerator ScanRoutine()
    {
        while (isScanning)
        {
            yield return new WaitForSeconds(scanInterval);
        }
    }

    private void OnQRCodeScanned(string qrData)
    {
        // Parse QR data to get waypoint ID
        // Use QR code value directly as string
        WaypointGraphNode node = graphManager.GetNodeByQRCode(qrData);
        if (node != null)
        {
            arNavigator.SetCurrentWaypointByQRCode(qrData);
            navigationUI.UpdateStatusText($"Calibrated to waypoint {node.name}");
        }
        else
        {
            navigationUI.UpdateStatusText($"Waypoint for QR '{qrData}' not found");
        }
    }

    // --- AR Foundation QR decode logic (for real QR scanning) ---
    [Header("AR Foundation")]
    [SerializeField]
    private UnityEngine.XR.ARFoundation.ARCameraManager arCameraManager;
    private bool isProcessing = false;
    private ZXing.BarcodeReader barcodeReader = new ZXing.BarcodeReader();

    [SerializeField]
    private Text resultText;

    // Removed unused continuousScanning field
    private string currentWaypointId = null;

    void Update()
    {
        // Try to decode QR from AR camera if scanning and not already processing
        if (isScanning && arCameraManager != null && !isProcessing)
        {
            TryDecodeFromARCamera();
        }
    }

    void TryDecodeFromARCamera()
    {
        if (
            arCameraManager.TryAcquireLatestCpuImage(
                out UnityEngine.XR.ARSubsystems.XRCpuImage image
            )
        )
        {
            StartCoroutine(ProcessImage(image));
        }
    }

    IEnumerator ProcessImage(UnityEngine.XR.ARSubsystems.XRCpuImage image)
    {
        isProcessing = true;
        var conversionParams = new UnityEngine.XR.ARSubsystems.XRCpuImage.ConversionParams
        {
            inputRect = new UnityEngine.RectInt(0, 0, image.width, image.height),
            outputDimensions = new UnityEngine.Vector2Int(image.width, image.height),
            outputFormat = TextureFormat.RGBA32,
            transformation = UnityEngine.XR.ARSubsystems.XRCpuImage.Transformation.None,
        };

        int size = image.GetConvertedDataSize(conversionParams);
        var buffer = new Unity.Collections.NativeArray<byte>(
            size,
            Unity.Collections.Allocator.Temp
        );

        try
        {
            image.Convert(conversionParams, buffer);
            Texture2D texture = new Texture2D(
                conversionParams.outputDimensions.x,
                conversionParams.outputDimensions.y,
                TextureFormat.RGBA32,
                false
            );
            texture.LoadRawTextureData(buffer);
            texture.Apply();

            var result = barcodeReader.Decode(texture.GetPixels32(), texture.width, texture.height);

            if (result != null)
            {
                Debug.Log("QR Code detected: " + result.Text);
                if (resultText != null)
                    resultText.text = "QR: " + result.Text;
                ProcessQRResult(result.Text);
            }

            UnityEngine.Object.Destroy(texture);
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error processing QR image: " + ex.Message);
        }
        finally
        {
            if (buffer.IsCreated)
                buffer.Dispose();
            image.Dispose();
            isProcessing = false;
        }
        yield return null;
    }

    void ProcessQRResult(string qrText)
    {
        Debug.Log($"Scanned QR: {qrText}");
        if (graphManager != null)
        {
            var node = graphManager.GetNodeByQRCode(qrText);
            if (node != null)
            {
                arNavigator.SetCurrentWaypointByQRCode(qrText);
                navigationUI.UpdateStatusText($"Calibrated to waypoint {node.name}");
                navigationUI.EnterChooseLocationMode(); // <-- Add this line
            }
            else
            {
                navigationUI.UpdateStatusText($"No waypoint found for QR: {qrText}");
            }
        }
    }
}
