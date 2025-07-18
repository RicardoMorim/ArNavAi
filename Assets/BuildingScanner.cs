using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.XR.ARFoundation;
using WaypointNameSpace;

public class BuildingScanner : MonoBehaviour
{
    [ContextMenu("Set Floor 1")]
    public void SetFloor1() => currentFloor = 1;

    [ContextMenu("Set Floor 2")]
    public void SetFloor2() => currentFloor = 2;

    [ContextMenu("Set Floor 3")]
    public void SetFloor3() => currentFloor = 3;

    [Header("Scanning Configuration")]
    [SerializeField]
    private MapManager mapManager;

    [SerializeField]
    private Transform arCamera;

    [SerializeField]
    private string buildingName = "MyWorkplace";

    [Header("Waypoint Creation")]
    [SerializeField]
    private GameObject waypointPrefab;

    [SerializeField]
    private float minWaypointDistance = 2f;

    [Header("Scanning Session")]
    [SerializeField]
    private bool scanningMode = false;

    [SerializeField]
    private List<Vector3> scannedPositions = new List<Vector3>();

    [Header("Auto-Scanning")]
    [SerializeField]
    private bool autoScanMode = true;

    [SerializeField]
    private float autoScanDistance = 3f;

    [SerializeField]
    private float significantMovementThreshold = 0.5f;

    private Vector3 lastAutoScanPosition;
    private Vector3 lastKnownPosition;
    private float timeAtPosition = 0f;

    [Header("Multi-Floor Support")]
    [SerializeField]
    private int currentFloor = 1;

    [SerializeField]
    private List<int> availableFloors = new List<int> { 1, 2, 3 };

    [SerializeField]
    private bool autoDetectFloorChanges = true;

    [SerializeField]
    private float floorHeight = 3f;

    [Header("Data Persistence")]
    [SerializeField]
    private bool useCloudStorage = false;

    [SerializeField]
    private string backendBaseUrl = "http://192.168.56.1:3000/"; // Set this in Inspector

    [SerializeField]
    private bool autoSaveEnabled = true;

    [SerializeField]
    private float autoSaveInterval = 30f;

    [Header("UI Control")]
    [SerializeField]
    private NavigationUI navigationUI;

    [SerializeField]
    private FloorControlUI floorControlUI;

    private Dictionary<int, List<WaypointData>> floorWaypoints =
        new Dictionary<int, List<WaypointData>>();
    private int waypointCounter = 0;

    void Update()
    {
        if (scanningMode)
        {
            if (autoScanMode)
                AutoScanBasedOnMovement();
            else
                ManualTapScanning();
        }
    }

    void Start()
    {
        scanningMode = false;
    }

    [ContextMenu("Start Building Scan")]
    public void StartBuildingScanning()
    {
        scanningMode = true;
        scannedPositions.Clear();
        floorWaypoints.Clear();
        waypointCounter = 0;
        if (navigationUI != null)
            navigationUI.EnterScanningMode();
        Debug.Log("Building scanning started - UI hidden");
    }

    [ContextMenu("Stop Building Scan")]
    public void StopBuildingScanning()
    {
        scanningMode = false;
        if (navigationUI != null)
            navigationUI.ExitScanningMode();
        Debug.Log($"Building scanning stopped - {scannedPositions.Count} waypoints created");
    }

    public void PlaceWaypointAtCurrentPosition(string description = "Manual")
    {
        if (arCamera == null)
        {
            Debug.LogError("AR Camera not assigned!");
            return;
        }

        Vector3 position = arCamera.position;

        // Auto-detect floor based on Y position
        if (autoDetectFloorChanges)
        {
            int detectedFloor = Mathf.RoundToInt(position.y / floorHeight) + 1;
            if (detectedFloor != currentFloor && availableFloors.Contains(detectedFloor))
            {
                currentFloor = detectedFloor;
                Debug.Log($"Detected floor change to floor {currentFloor}");
            }
        }

        // Check minimum distance from other waypoints on same floor
        if (floorWaypoints.ContainsKey(currentFloor))
        {
            foreach (var existingWp in floorWaypoints[currentFloor])
            {
                if (
                    Vector3.Distance(
                        position,
                        new Vector3(existingWp.x, existingWp.y, existingWp.z)
                    ) < minWaypointDistance
                )
                {
                    Debug.Log("Too close to existing waypoint on same floor");
                    return;
                }
            }
        }

        // Create waypoint
        if (waypointPrefab == null)
        {
            Debug.LogError("Waypoint prefab not assigned!");
            return;
        }

        GameObject newWaypoint = Instantiate(waypointPrefab, position, Quaternion.identity);
        newWaypoint.name = $"Floor{currentFloor}_Waypoint_{waypointCounter}";

        Waypoint waypointScript = newWaypoint.GetComponent<Waypoint>();
        if (waypointScript != null)
        {
            waypointScript.SetWaypointId($"F{currentFloor}_{waypointCounter}");
            waypointScript.SetDescription($"{description} - Floor {currentFloor}");
            waypointScript.SetFloorLevel(currentFloor);
        }

        // Store waypoint by floor
        if (!floorWaypoints.ContainsKey(currentFloor))
            floorWaypoints[currentFloor] = new List<WaypointData>();

        var wpData = new WaypointData
        {
            id = waypointCounter,
            x = position.x,
            y = position.y,
            z = position.z,
            name = "", // Optionally set from UI
            description = description,
        };
        floorWaypoints[currentFloor].Add(wpData);
        scannedPositions.Add(position);
        waypointCounter++;

        Debug.Log($"Waypoint {waypointCounter} placed on floor {currentFloor} at {position}");
    }

    void AutoScanBasedOnMovement()
    {
        Vector3 currentPos = arCamera.position;
        if (Vector3.Distance(currentPos, lastKnownPosition) > significantMovementThreshold)
        {
            lastKnownPosition = currentPos;
            timeAtPosition = 0f;
            if (
                GetTotalWaypoints() == 0
                || Vector3.Distance(currentPos, lastAutoScanPosition) > autoScanDistance
            )
            {
                PlaceWaypointAtCurrentPosition("Auto-scan");
                lastAutoScanPosition = currentPos;
            }
        }
        else
        {
            timeAtPosition += Time.deltaTime;
            if (
                timeAtPosition > 3f
                && (
                    GetTotalWaypoints() == 0
                    || Vector3.Distance(currentPos, lastAutoScanPosition) > minWaypointDistance
                )
            )
            {
                PlaceWaypointAtCurrentPosition("Stationary");
                lastAutoScanPosition = currentPos;
                timeAtPosition = 0f;
            }
        }
    }

    void ManualTapScanning()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                if (
                    EventSystem.current != null
                    && EventSystem.current.IsPointerOverGameObject(touch.fingerId)
                )
                    return; // Ignore UI touches
                PlaceWaypointAtCurrentPosition("Manual");
            }
        }
    }

    int GetTotalWaypoints()
    {
        int total = 0;
        foreach (var floor in floorWaypoints.Values)
            total += floor.Count;
        return total;
    }

    // --- Backend Integration ---

    public void SaveBuildingData()
    {
        BuildingData data = BuildBuildingData();
        Debug.Log(
            $"Saving building data: {data.totalWaypoints} waypoints across {data.floors.Count} floors"
        );
        StartCoroutine(UploadBuildingData(data));
    }

    public void LoadBuildingData()
    {
        StartCoroutine(FetchBuildingData(buildingName));
    }

    BuildingData BuildBuildingData()
    {
        var data = new BuildingData
        {
            buildingName = buildingName,
            scanDate = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"),
            totalWaypoints = GetTotalWaypoints(),
            floors = new List<FloorData>(),
        };

        foreach (var kvp in floorWaypoints)
        {
            var floor = new FloorData
            {
                floorNumber = kvp.Key,
                waypoints = new List<WaypointData>(kvp.Value),
            };
            data.floors.Add(floor);
        }
        return data;
    }

    IEnumerator UploadBuildingData(BuildingData data)
    {
        string url = $"{backendBaseUrl}/api/building/{data.buildingName}";
        string json = JsonUtility.ToJson(data);
        UnityWebRequest req = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success)
            Debug.Log("✅ Building data uploaded to backend!");
        else
            Debug.LogError("Upload failed: " + req.error);
    }

    IEnumerator FetchBuildingData(string buildingName)
    {
        string url = $"{backendBaseUrl}/api/buildings/{buildingName}";
        UnityWebRequest req = UnityWebRequest.Get(url);
        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success)
        {
            string json = req.downloadHandler.text;
            BuildingData data = JsonUtility.FromJson<BuildingData>(json);
            ApplyBuildingData(data);
            Debug.Log("✅ Building data loaded from backend.");
        }
        else
        {
            Debug.LogError("Failed to fetch building data: " + req.error);
        }
    }

    void ApplyBuildingData(BuildingData data)
    {
        ClearExistingWaypoints();
        int counter = 0;
        floorWaypoints.Clear();

        foreach (var floor in data.floors)
        {
            foreach (var wp in floor.waypoints)
            {
                Vector3 pos = new Vector3(wp.x, wp.y, wp.z);
                GameObject waypoint = Instantiate(waypointPrefab, pos, Quaternion.identity);
                waypoint.name = $"Floor{floor.floorNumber}_Waypoint_{wp.id}";

                Waypoint waypointScript = waypoint.GetComponent<Waypoint>();
                if (waypointScript != null)
                {
                    waypointScript.SetWaypointId($"F{floor.floorNumber}_{wp.id}");
                    waypointScript.SetDescription(wp.description);
                    waypointScript.SetFloorLevel(floor.floorNumber);
                }

                if (!floorWaypoints.ContainsKey(floor.floorNumber))
                    floorWaypoints[floor.floorNumber] = new List<WaypointData>();
                floorWaypoints[floor.floorNumber].Add(wp);

                counter++;
            }
        }
        waypointCounter = counter;
        Debug.Log(
            $"✅ Applied building data: {data.totalWaypoints} waypoints across {data.floors.Count} floors"
        );
    }

    void ClearExistingWaypoints()
    {
        Waypoint[] existingWaypoints = FindObjectsOfType<Waypoint>();
        foreach (var waypoint in existingWaypoints)
        {
            if (Application.isPlaying)
                Destroy(waypoint.gameObject);
            else
                DestroyImmediate(waypoint.gameObject);
        }
        scannedPositions.Clear();
        floorWaypoints.Clear();
        waypointCounter = 0;
    }

    public void SetCurrentFloor(int floor)
    {
        if (availableFloors.Contains(floor))
        {
            currentFloor = floor;
            Debug.Log($"Current floor set to: {floor}");
        }
        else
        {
            Debug.LogWarning(
                $"Floor {floor} not available. Available floors: {string.Join(", ", availableFloors)}"
            );
        }
    }

    public int GetCurrentFloor() => currentFloor;
}

// --- Data Classes ---

[System.Serializable]
public class WaypointData
{
    public int id;
    public float x,
        y,
        z;
    public string name;
    public string description;
}

[System.Serializable]
public class FloorData
{
    public int floorNumber;
    public List<WaypointData> waypoints = new List<WaypointData>();
}

[System.Serializable]
public class BuildingData
{
    public string buildingName;
    public string scanDate;
    public int totalWaypoints;
    public List<FloorData> floors = new List<FloorData>();
}
