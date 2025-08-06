using System.Collections;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.UI;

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

    [Header("AR Foundation")]
    [SerializeField]
    private UnityEngine.XR.ARFoundation.ARCameraManager arCameraManager;

    [SerializeField]
    private Text resultText;

    private bool isScanning = false;
    private bool isProcessing = false;
    private ZXing.BarcodeReader barcodeReader = new ZXing.BarcodeReader();

    public System.Action<string> OnQRCodeScanned;

    private string _lastDetectedQRValue = null;
    private float _lastQRDetectionTime = 0f;

    void Start()
    {
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
        {
            Permission.RequestUserPermission(Permission.Camera);
        }
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
        }
#endif

        // ADDITION: Track permission request status
        bool PERMISSION_CAMERA_GRANTED = Permission.HasUserAuthorizedPermission(Permission.Camera);
        bool PERMISSION_LOCATION_GRANTED = Permission.HasUserAuthorizedPermission(
            Permission.FineLocation
        );
        resultText.text = string.Format(
            "Permissions: Camera={0}, Location={1}",
            PERMISSION_CAMERA_GRANTED,
            PERMISSION_LOCATION_GRANTED
        );

        if (arCamera == null)
            arCamera = Camera.main;
        if (graphManager == null)
            graphManager = FindFirstObjectByType<WaypointGraphManager>();
        if (arNavigator == null)
            arNavigator = FindFirstObjectByType<ARNavigator>();
        if (navigationUI == null)
            navigationUI = FindFirstObjectByType<NavigationUI>();
        if (arCameraManager == null)
        {
            var camObj = arCamera != null ? arCamera.gameObject : null;
            if (camObj != null)
                arCameraManager =
                    camObj.GetComponent<UnityEngine.XR.ARFoundation.ARCameraManager>();
        }
    }

    public void StartScanning()
    {
        isScanning = true;
        AppendResultLog("QRScanner: StartScanning called");
    }

    public void StopScanning()
    {
        isScanning = false;
        AppendResultLog("QRScanner: StopScanning called");
    }

    void Update()
    {
        if (isScanning && arCameraManager != null && !isProcessing)
        {
            AppendResultLog("Scanning...");
            TryDecodeFromARCamera();
        }
    }

    void TryDecodeFromARCamera()
    {
        if ((Time.time - _lastQRDetectionTime) < scanInterval)
        {
            AppendResultLog("Skipping scan...");
            return;
        }

        if (
            arCameraManager.TryAcquireLatestCpuImage(
                out UnityEngine.XR.ARSubsystems.XRCpuImage image
            )
        )
        {
            AppendResultLog("Image acquired, processing...");
            StartCoroutine(ProcessImage(image));
            _lastQRDetectionTime = Time.time;
            image.Dispose();
        }
        else
        {
            AppendResultLog("Could not acquire image!");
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
                AppendResultLog("QR Code detected: " + result.Text);
                ProcessQRResult(result.Text);
            }
            else
            {
                AppendResultLog("No QR code detected.");
            }

            UnityEngine.Object.Destroy(texture);
        }
        catch (System.Exception ex)
        {
            AppendResultLog("Error: " + ex.Message);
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
        // Prevent duplicate QR processing
        if (_lastDetectedQRValue == qrText && (Time.time - _lastQRDetectionTime) < 2.0f)
        {
            AppendResultLog("Duplicate QR detected, ignoring...");
            return;
        }

        _lastDetectedQRValue = qrText;
        _lastQRDetectionTime = Time.time;

        var node = graphManager.GetNodeByQRCode(qrText);
        if (node != null)
        {
            AppendResultLog($"Valid QR: {qrText}");
            arNavigator.SetCurrentWaypoint(qrText);

            OnQRCodeScanned?.Invoke(qrText);
        }
        else
        {
            AppendResultLog($"Invalid QR: {qrText}");
        }
    }

    void AppendResultLog(string message)
    {
        if (resultText != null)
            resultText.text += "\n" + message;
    }
}
