using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using WaypointNameSpace;

public class BuildingScanner : MonoBehaviour
{
    [ContextMenu("Set Floor 1")]
    public void SetFloor1()
    {
        currentFloor = 1;
    }

    [ContextMenu("Set Floor 2")]
    public void SetFloor2()
    {
        currentFloor = 2;
    }

    [ContextMenu("Set Floor 3")]
    public void SetFloor3()
    {
        currentFloor = 3;
    }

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
    private string cloudStorageURL = "";

    [SerializeField]
    private bool autoSaveEnabled = true;

    [SerializeField]
    private float autoSaveInterval = 30f;

    [Header("UI Control")]
    [SerializeField]
    private NavigationUI navigationUI;

    [SerializeField]
    private FloorControlUI floorControlUI;

    private Dictionary<int, List<Vector3>> floorWaypoints = new Dictionary<int, List<Vector3>>();
    private int waypointCounter = 0;

    void Update()
    {
        if (scanningMode)
        {
            if (autoScanMode)
            {
                AutoScanBasedOnMovement();
            }
            else
            {
                ManualTapScanning();
            }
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

        // Hide UI during scanning
        if (navigationUI != null)
            navigationUI.EnterScanningMode();

        Debug.Log("Building scanning started - UI hidden");
    }

    [ContextMenu("Stop Building Scan")]
    public void StopBuildingScanning()
    {
        scanningMode = false;

        // Restore UI after scanning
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
            foreach (Vector3 existingPos in floorWaypoints[currentFloor])
            {
                if (Vector3.Distance(position, existingPos) < minWaypointDistance)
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

        // Configure waypoint with floor information
        Waypoint waypointScript = newWaypoint.GetComponent<Waypoint>();
        if (waypointScript != null)
        {
            waypointScript.SetWaypointId($"F{currentFloor}_{waypointCounter}");
            waypointScript.SetDescription($"{description} - Floor {currentFloor}");
            waypointScript.SetFloorLevel(currentFloor);
        }

        // Store waypoint by floor
        if (!floorWaypoints.ContainsKey(currentFloor))
            floorWaypoints[currentFloor] = new List<Vector3>();

        floorWaypoints[currentFloor].Add(position);
        scannedPositions.Add(position);
        waypointCounter++;

        Debug.Log($"Waypoint {waypointCounter} placed on floor {currentFloor} at {position}");
    }

    void AutoScanBasedOnMovement()
    {
        Vector3 currentPos = arCamera.position;

        // Check if we've moved significantly
        if (Vector3.Distance(currentPos, lastKnownPosition) > significantMovementThreshold)
        {
            lastKnownPosition = currentPos;
            timeAtPosition = 0f;

            // Check if we should place a waypoint based on distance
            if (
                scannedPositions.Count == 0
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

            // If we've been stationary for 3 seconds, place a waypoint
            if (
                timeAtPosition > 3f
                && (
                    scannedPositions.Count == 0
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

    public void SaveBuildingData()
    {
        BuildingData data = new BuildingData
        {
            buildingName = buildingName,
            scanDate = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"),
            totalWaypoints = scannedPositions.Count,
            floorData = floorWaypoints, // This will use the setter to convert Dictionary to List
        };

        Debug.Log(
            $"Saving building data: {data.totalWaypoints} waypoints across {data.floors.Count} floors"
        );

        // Debug what we're actually saving
        foreach (var floor in data.floors)
        {
            Debug.Log($"Floor {floor.floorNumber}: {floor.waypoints.Count} waypoints");
            foreach (var pos in floor.waypoints)
            {
                Debug.Log($"  Position: {pos}");
            }
        }

        // Save to multiple locations for redundancy
        SaveToLocalStorage(data);
        SaveToPlayerPrefs(data);

        if (useCloudStorage)
        {
            SaveToCloudStorage(data);
        }
    }

    void SaveToLocalStorage(BuildingData data)
    {
        try
        {
            string fileName = $"{buildingName}_scan_{data.scanDate}.json";
            string filePath = Path.Combine(Application.persistentDataPath, fileName);

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(filePath, json);

            Debug.Log($"✅ Building data saved to: {filePath}");

            // Also save a "latest" version
            string latestPath = Path.Combine(
                Application.persistentDataPath,
                $"{buildingName}_latest.json"
            );
            File.WriteAllText(latestPath, json);

            Debug.Log($"✅ Latest building data saved to: {latestPath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to save to local storage: {e.Message}");
        }
    }

    void SaveToPlayerPrefs(BuildingData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString($"BuildingData_{buildingName}", json);
            PlayerPrefs.Save();

            Debug.Log($"✅ Building data saved to PlayerPrefs");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to save to PlayerPrefs: {e.Message}");
        }
    }

    void SaveToCloudStorage(BuildingData data)
    {
        // Placeholder for future cloud storage implementation
        Debug.Log("Cloud storage not implemented yet - data saved locally only");

        // TODO: Implement cloud storage integration
        // This could include:
        // - Firebase Realtime Database
        // - AWS S3
        // - Custom web API
        // - Google Drive API
    }

    public void LoadBuildingData()
    {
        // Try to load the new format first
        string latestPath = Path.Combine(
            Application.persistentDataPath,
            $"{buildingName}_latest.json"
        );

        if (File.Exists(latestPath))
        {
            LoadFromLocalStorage(latestPath);
            return;
        }

        // Try loading from PlayerPrefs as fallback
        LoadFromPlayerPrefs();
    }

    void LoadFromLocalStorage(string filePath)
    {
        try
        {
            string json = File.ReadAllText(filePath);
            Debug.Log($"Loading JSON: {json}");

            BuildingData data = JsonUtility.FromJson<BuildingData>(json);

            Debug.Log($"Loaded data: {data.totalWaypoints} waypoints, {data.floors.Count} floors");

            ApplyBuildingData(data);
            Debug.Log($"✅ Building data loaded from: {filePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load from local storage: {e.Message}");
        }
    }

    void LoadFromPlayerPrefs()
    {
        try
        {
            string json = PlayerPrefs.GetString($"BuildingData_{buildingName}", "");
            if (!string.IsNullOrEmpty(json))
            {
                BuildingData data = JsonUtility.FromJson<BuildingData>(json);
                ApplyBuildingData(data);
                Debug.Log($"✅ Building data loaded from PlayerPrefs");
            }
            else
            {
                Debug.LogWarning($"No building data found in PlayerPrefs for {buildingName}");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load from PlayerPrefs: {e.Message}");
        }
    }

    void ApplyBuildingData(BuildingData data)
    {
        // Clear existing waypoints
        ClearExistingWaypoints();

        // Recreate waypoints from data
        int counter = 0;
        foreach (var floorData in data.floorData)
        {
            int floor = floorData.Key;
            foreach (var position in floorData.Value)
            {
                GameObject waypoint = Instantiate(waypointPrefab, position, Quaternion.identity);
                waypoint.name = $"Floor{floor}_Waypoint_{counter}";

                Waypoint waypointScript = waypoint.GetComponent<Waypoint>();
                if (waypointScript != null)
                {
                    waypointScript.SetWaypointId($"F{floor}_{counter}");
                    waypointScript.SetFloorLevel(floor);
                }

                counter++;
            }
        }

        scannedPositions = data.GetAllPositions();
        floorWaypoints = data.floorData;
        waypointCounter = counter;

        Debug.Log(
            $"✅ Applied building data: {data.totalWaypoints} waypoints across {data.floorData.Count} floors"
        );
    }

    void ClearExistingWaypoints()
    {
        Waypoint[] existingWaypoints = FindObjectsOfType<Waypoint>();
        foreach (var waypoint in existingWaypoints)
        {
            if (Application.isPlaying)
            {
                Destroy(waypoint.gameObject);
            }
            else
            {
                DestroyImmediate(waypoint.gameObject);
            }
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

    public int GetCurrentFloor()
    {
        return currentFloor;
    }

    void CreateWaypointFromPosition(Vector3 position)
    {
        GameObject waypointGO = Instantiate(waypointPrefab, position, Quaternion.identity);
        waypointGO.name = $"Waypoint_{waypointCounter}";

        Waypoint waypoint = waypointGO.GetComponent<Waypoint>();
        if (waypoint != null)
        {
            waypoint.SetWaypointId(waypointCounter.ToString());
            waypoint.SetDescription($"Loaded waypoint {waypointCounter}");
        }

        scannedPositions.Add(position);
        waypointCounter++;
    }

    [ContextMenu("Debug Save Data")]
    public void DebugSaveData()
    {
        Debug.Log($"=== Save Data Debug ===");
        Debug.Log($"Building name: {buildingName}");
        Debug.Log($"Scanned positions: {scannedPositions.Count}");
        Debug.Log($"Floor waypoints: {floorWaypoints.Count}");

        foreach (var floor in floorWaypoints)
        {
            Debug.Log($"Floor {floor.Key}: {floor.Value.Count} waypoints");
            foreach (var pos in floor.Value)
            {
                Debug.Log($"  Position: {pos}");
            }
        }

        Debug.Log($"Waypoint counter: {waypointCounter}");
    }

    [ContextMenu("Show Save File Location")]
    public void ShowSaveFileLocation()
    {
        string persistentPath = Application.persistentDataPath;
        string latestFile = Path.Combine(persistentPath, $"{buildingName}_latest.json");

        Debug.Log($"=== Save File Locations ===");
        Debug.Log($"Persistent Data Path: {persistentPath}");
        Debug.Log($"Latest File: {latestFile}");
        Debug.Log($"File exists: {File.Exists(latestFile)}");

        // Show all scan files
        string[] files = Directory.GetFiles(persistentPath, $"{buildingName}_scan_*.json");
        Debug.Log($"Found {files.Length} scan files:");
        foreach (string file in files)
        {
            Debug.Log($"  - {Path.GetFileName(file)}");
        }
    }

    [ContextMenu("Preview Save File")]
    public void PreviewSaveFile()
    {
        string latestFile = Path.Combine(
            Application.persistentDataPath,
            $"{buildingName}_latest.json"
        );

        if (File.Exists(latestFile))
        {
            string content = File.ReadAllText(latestFile);
            Debug.Log($"=== Save File Content ===");
            Debug.Log(content);

            // Also try to parse it
            try
            {
                BuildingData data = JsonUtility.FromJson<BuildingData>(content);
                Debug.Log($"✅ JSON is valid!");
                Debug.Log($"Building: {data.buildingName}");
                Debug.Log($"Total waypoints: {data.totalWaypoints}");
                Debug.Log($"Floors: {data.floorData.Count}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"❌ JSON parsing failed: {e.Message}");
            }
        }
        else
        {
            Debug.LogWarning("No save file found yet. Try scanning some waypoints first.");
        }
    }
}

[System.Serializable]
public class BuildingData
{
    public string buildingName;
    public string scanDate;
    public int totalWaypoints;

    // Unity can't serialize Dictionary, so use Lists instead
    [System.Serializable]
    public class FloorData
    {
        public int floorNumber;
        public List<Vector3> waypoints = new List<Vector3>();
    }

    public List<FloorData> floors = new List<FloorData>();

    // Backward compatibility - convert Dictionary to List format
    public Dictionary<int, List<Vector3>> floorData
    {
        get
        {
            var dict = new Dictionary<int, List<Vector3>>();
            foreach (var floor in floors)
            {
                dict[floor.floorNumber] = floor.waypoints;
            }
            return dict;
        }
        set
        {
            floors.Clear();
            foreach (var kvp in value)
            {
                floors.Add(new FloorData { floorNumber = kvp.Key, waypoints = kvp.Value });
            }
        }
    }

    // Helper method to get all positions
    public List<Vector3> GetAllPositions()
    {
        List<Vector3> allPositions = new List<Vector3>();
        foreach (var floor in floors)
        {
            allPositions.AddRange(floor.waypoints);
        }
        return allPositions;
    }
}
