using UnityEngine;
using UnityEngine.XR.ARFoundation;
using WaypointNameSpace;

public class PositionTracker : MonoBehaviour
{
    [Header("Position Tracking")]
    [SerializeField] private Camera arCamera;
    [SerializeField] private MapManager mapManager;
    [SerializeField] private QRScanner qrScanner;
    
    [Header("Calibration")]
    [SerializeField] private bool isCalibrated = false;
    [SerializeField] private Vector3 calibrationOffset = Vector3.zero;
    [SerializeField] private float calibrationConfidence = 0f;
    
    [Header("Tracking Quality")]
    [SerializeField] private float trackingQuality = 1f;
    [SerializeField] private float maxDriftDistance = 5f;
    
    private Vector3 lastKnownPosition;
    private Waypoint lastNearestWaypoint;
    private float timeSinceLastCalibration;
    
    public Vector3 CurrentPosition => GetCalibratedPosition();
    public bool IsCalibrated => isCalibrated;
    public float TrackingQuality => trackingQuality;
    
    void Start()
    {
        if (arCamera == null)
            arCamera = Camera.main;
    }
    
    void Update()
    {
        UpdateTrackingQuality();
        CheckForRecalibration();
        timeSinceLastCalibration += Time.deltaTime;
    }
    
    Vector3 GetCalibratedPosition()
    {
        Vector3 rawPosition = arCamera.transform.position;
        
        if (isCalibrated)
        {
            return rawPosition + calibrationOffset;
        }
        
        return rawPosition;
    }
    
    public void CalibrateFromQR(Waypoint qrWaypoint)
    {
        Vector3 cameraPosition = arCamera.transform.position;
        Vector3 waypointPosition = qrWaypoint.Position;
        
        // Calculate offset between camera and known waypoint position
        calibrationOffset = waypointPosition - cameraPosition;
        isCalibrated = true;
        calibrationConfidence = 1f;
        timeSinceLastCalibration = 0f;
        
        Debug.Log($"Position calibrated using QR code at waypoint {qrWaypoint.WaypointId}");
        Debug.Log($"Calibration offset: {calibrationOffset}");
    }
    
    void UpdateTrackingQuality()
    {
        // Simple tracking quality based on movement consistency
        Vector3 currentPos = arCamera.transform.position;
        
        if (Vector3.Distance(currentPos, lastKnownPosition) > maxDriftDistance * Time.deltaTime)
        {
            trackingQuality = Mathf.Max(0.1f, trackingQuality - 0.1f);
        }
        else
        {
            trackingQuality = Mathf.Min(1f, trackingQuality + 0.05f);
        }
        
        lastKnownPosition = currentPos;
    }
    
    void CheckForRecalibration()
    {
        // Suggest recalibration if tracking quality is low or time since last calibration is long
        if (timeSinceLastCalibration > 300f || trackingQuality < 0.3f) // 5 minutes or low quality
        {
            if (isCalibrated)
            {
                Debug.LogWarning("Consider recalibrating position using a QR code");
            }
        }
    }
    
    public Waypoint GetNearestWaypoint()
    {
        if (mapManager == null) return null;
        
        return mapManager.GetNearestWaypoint(CurrentPosition);
    }
    
    public float GetDistanceToWaypoint(Waypoint waypoint)
    {
        return Vector3.Distance(CurrentPosition, waypoint.Position);
    }
    
    // Debug methods
    [ContextMenu("Force Recalibration")]
    public void ForceRecalibration()
    {
        isCalibrated = false;
        calibrationOffset = Vector3.zero;
        Debug.Log("Position calibration reset");
    }
    
    [ContextMenu("Debug Position Info")]
    public void DebugPositionInfo()
    {
        Debug.Log($"=== Position Tracker Debug ===");
        Debug.Log($"Raw camera position: {arCamera.transform.position}");
        Debug.Log($"Calibrated position: {CurrentPosition}");
        Debug.Log($"Is calibrated: {isCalibrated}");
        Debug.Log($"Calibration offset: {calibrationOffset}");
        Debug.Log($"Tracking quality: {trackingQuality:F2}");
        Debug.Log($"Time since calibration: {timeSinceLastCalibration:F1}s");
    }
}