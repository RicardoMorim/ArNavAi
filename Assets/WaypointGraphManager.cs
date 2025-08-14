using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using WaypointNameSpace;

[System.Serializable]
public class WaypointData
{
    public string id;
    public string qrCodeValue;
    public Vector3 position;
    public string name;
    public string description;
}

[System.Serializable]
public class ConnectionData
{
    public string fromWaypointId;
    public string toWaypointId;
    public float distance;
    public float angleFromNorth;
    public string description;
}

[System.Serializable]
public class GraphResponse
{
    public WaypointData[] waypoints;
    public ConnectionData[] connections;
}

public class WaypointGraphManager : MonoBehaviour
{
    public List<WaypointGraphNode> nodes = new();
    public const float UP_ANGLE = -999f;
    public const float DOWN_ANGLE = 999f;

    [Header("Backend Configuration")]
    [SerializeField]
    private string baseUrl = "https://fastapi-app-v1-0.onrender.com/api/graph";

    [SerializeField]
    private float requestTimeout = 10f;

    // Events for loading state
    public System.Action OnGraphLoadStarted;
    public System.Action OnGraphLoadCompleted;
    public System.Action<string> OnGraphLoadError;

    public bool IsLoading { get; private set; } = false;
    public bool IsLoaded { get; private set; } = false;

    void Awake()
    {
        nodes.Clear();
        StartCoroutine(LoadGraphFromServer());
    }

    IEnumerator LoadGraphFromServer()
    {
        IsLoading = true;
        OnGraphLoadStarted?.Invoke();

        Debug.Log("[WaypointGraphManager] Loading graph data from server...");

        // Fix: Don't add /api/graph twice since baseUrl already includes it
        string url = baseUrl;
        Debug.Log($"[WaypointGraphManager] Making request to URL: {url}");

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.timeout = (int)requestTimeout;
            request.SetRequestHeader("Content-Type", "application/json");

            Debug.Log("[WaypointGraphManager] Sending web request...");
            yield return request.SendWebRequest();

            Debug.Log($"[WaypointGraphManager] Request completed. Result: {request.result}");
            Debug.Log($"[WaypointGraphManager] Response Code: {request.responseCode}");
            Debug.Log($"[WaypointGraphManager] Error (if any): {request.error}");

            if (request.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    string jsonResponse = request.downloadHandler.text;
                    Debug.Log(
                        $"[WaypointGraphManager] Received response length: {jsonResponse.Length} characters"
                    );
                    Debug.Log(
                        $"[WaypointGraphManager] First 200 chars: {jsonResponse.Substring(0, Mathf.Min(200, jsonResponse.Length))}..."
                    );

                    GraphResponse graphData = JsonUtility.FromJson<GraphResponse>(jsonResponse);

                    if (
                        graphData != null
                        && graphData.waypoints != null
                        && graphData.waypoints.Length > 0
                    )
                    {
                        Debug.Log(
                            $"[WaypointGraphManager] Successfully parsed {graphData.waypoints.Length} waypoints from server"
                        );
                        BuildGraphFromData(graphData);
                        IsLoaded = true;
                        OnGraphLoadCompleted?.Invoke();
                        Debug.Log(
                            $"[WaypointGraphManager] Successfully loaded {nodes.Count} waypoints from server"
                        );
                    }
                    else
                    {
                        string error = "Failed to parse server response or no waypoints found";
                        Debug.LogError($"[WaypointGraphManager] {error}");
                        Debug.LogError(
                            $"[WaypointGraphManager] GraphData null: {graphData == null}"
                        );
                        if (graphData != null)
                        {
                            Debug.LogError(
                                $"[WaypointGraphManager] Waypoints null: {graphData.waypoints == null}"
                            );
                            if (graphData.waypoints != null)
                            {
                                Debug.LogError(
                                    $"[WaypointGraphManager] Waypoints length: {graphData.waypoints.Length}"
                                );
                            }
                        }
                        LoadFallbackGraph(); // Use hardcoded data as fallback
                    }
                }
                catch (System.Exception ex)
                {
                    string error = $"Error parsing graph data: {ex.Message}";
                    Debug.LogError($"[WaypointGraphManager] {error}");
                    Debug.LogError(
                        $"[WaypointGraphManager] Exception stack trace: {ex.StackTrace}"
                    );
                    OnGraphLoadError?.Invoke(error);
                    LoadFallbackGraph(); // Use hardcoded data as fallback
                }
            }
            else
            {
                string error = $"Failed to load graph data: {request.error}";
                Debug.LogError($"[WaypointGraphManager] {error}");
                Debug.LogError(
                    $"[WaypointGraphManager] Response text: {request.downloadHandler.text}"
                );
                OnGraphLoadError?.Invoke(error);
                LoadFallbackGraph(); // Use hardcoded data as fallback
            }
        }

        IsLoading = false;
    }

    void BuildGraphFromData(GraphResponse graphData)
    {
        nodes.Clear();

        // Create a lookup dictionary for waypoints
        Dictionary<string, WaypointGraphNode> waypointLookup =
            new Dictionary<string, WaypointGraphNode>();

        // First, create all waypoints
        foreach (var waypointData in graphData.waypoints)
        {
            var waypoint = CreateWaypoint(
                waypointData.id,
                waypointData.qrCodeValue,
                waypointData.position,
                waypointData.name,
                waypointData.description
            );

            waypointLookup[waypoint.id] = waypoint;
            nodes.Add(waypoint);
        }

        // Then, add all connections
        foreach (var connectionData in graphData.connections)
        {
            if (
                waypointLookup.TryGetValue(connectionData.fromWaypointId, out var fromWaypoint)
                && waypointLookup.TryGetValue(connectionData.toWaypointId, out var toWaypoint)
            )
            {
                AddConnection(
                    fromWaypoint,
                    toWaypoint,
                    connectionData.distance,
                    connectionData.angleFromNorth,
                    connectionData.description
                );
            }
            else
            {
                Debug.LogWarning(
                    $"[WaypointGraphManager] Connection references unknown waypoint(s): {connectionData.fromWaypointId} -> {connectionData.toWaypointId}"
                );
            }
        }

        // Calculate direction vectors for non-vertical connections
        foreach (var node in nodes)
        {
            foreach (var connection in node.connections)
            {
                if (!connection.IsVertical)
                {
                    float radians = connection.angleFromNorth * Mathf.Deg2Rad;
                    connection.direction = new Vector3(
                        Mathf.Sin(radians),
                        0,
                        Mathf.Cos(radians)
                    ).normalized;
                }
            }
        }

        Debug.Log(
            $"[WaypointGraphManager] Built graph with {nodes.Count} waypoints and {GetTotalConnections()} connections"
        );
    }

    void LoadFallbackGraph()
    {
        Debug.LogWarning("[WaypointGraphManager] Loading fallback hardcoded graph data");

        // Your original hardcoded data as fallback
        var entrance = CreateWaypoint(
            "A",
            "QR_A",
            Vector3.zero,
            "Entrance",
            "Main entrance with glass doors"
        );
        var hall = CreateWaypoint(
            "B",
            "QR_B",
            Vector3.zero,
            "Hall",
            "Central corridor with high ceiling"
        );
        var office = CreateWaypoint(
            "C",
            "QR_C",
            Vector3.zero,
            "Office",
            "Private office with large windows"
        );
        var stairs1 = CreateWaypoint(
            "D",
            "QR_D",
            Vector3.zero,
            "Stairs",
            "Staircase to second floor"
        );
        var landing = CreateWaypoint(
            "E",
            "QR_E",
            Vector3.zero,
            "Landing",
            "Second floor landing area"
        );
        var meeting = CreateWaypoint(
            "F",
            "QR_F",
            Vector3.zero,
            "Meeting Room",
            "Conference room with projector"
        );
        var kitchen = CreateWaypoint(
            "G",
            "QR_G",
            Vector3.zero,
            "Kitchen",
            "Break room with coffee machine"
        );

        // Floor 1 Connections
        AddConnection(
            entrance,
            hall,
            5f,
            270f,
            "through the main corridor past the reception desk"
        );
        AddConnection(hall, entrance, 5f, 180f, "back towards the glass entrance doors");
        AddConnection(hall, office, 5f, 0f, "down the hallway past the water cooler");
        AddConnection(office, hall, 5f, 180f, "back into the main hallway");
        AddConnection(hall, stairs1, 5f, 90f, "towards the stairwell on your right");
        AddConnection(stairs1, hall, 5f, 270f, "back to the main corridor");

        // Stairs
        AddConnection(stairs1, landing, 3.5f, UP_ANGLE, "up the stairs to the second floor");
        AddConnection(landing, stairs1, 3.5f, DOWN_ANGLE, "down the stairs to the ground floor");

        // Floor 2 Connections
        AddConnection(landing, meeting, 5f, 0f, "straight ahead past the elevator");
        AddConnection(meeting, landing, 5f, 180f, "back to the stairway landing");
        AddConnection(landing, kitchen, 5f, 270f, "to your left down the side corridor");
        AddConnection(kitchen, landing, 5f, 90f, "back towards the main landing");
        AddConnection(
            meeting,
            kitchen,
            7f,
            225f,
            "through the connecting hallway past the supply closet"
        );
        AddConnection(kitchen, meeting, 7f, 45f, "via the shortcut corridor past the printer area");

        nodes.AddRange(new[] { entrance, hall, office, stairs1, landing, meeting, kitchen });

        // Calculate direction vectors
        foreach (var node in nodes)
        {
            foreach (var connection in node.connections)
            {
                if (!connection.IsVertical)
                {
                    float radians = connection.angleFromNorth * Mathf.Deg2Rad;
                    connection.direction = new Vector3(
                        Mathf.Sin(radians),
                        0,
                        Mathf.Cos(radians)
                    ).normalized;
                }
            }
        }

        IsLoaded = true;
        OnGraphLoadCompleted?.Invoke();
    }

    WaypointGraphNode CreateWaypoint(
        string id,
        string qrCodeValue,
        Vector3 position,
        string name,
        string description
    )
    {
        return new WaypointGraphNode
        {
            id = id,
            qrCodeValue = qrCodeValue,
            position = position,
            name = name,
            description = description,
        };
    }

    void AddConnection(
        WaypointGraphNode from,
        WaypointGraphNode to,
        float distance,
        float angleDegrees,
        string connectionDescription
    )
    {
        Vector3 dir;
        if (angleDegrees == UP_ANGLE)
        {
            dir = Vector3.up;
        }
        else if (angleDegrees == DOWN_ANGLE)
        {
            dir = Vector3.down;
        }
        else
        {
            dir = Quaternion.Euler(0, angleDegrees, 0) * Vector3.forward;
        }

        from.connections.Add(
            new WaypointConnection
            {
                toWaypointId = to.id,
                distance = distance,
                angleFromNorth = angleDegrees,
                direction = dir.normalized,
                description = connectionDescription,
            }
        );
    }

    public WaypointGraphNode GetNodeByQRCode(string qrValue)
    {
        return nodes.Find(n => n.qrCodeValue == qrValue);
    }

    public WaypointGraphNode GetNodeById(string id)
    {
        return nodes.Find(n => n.id == id);
    }

    int GetTotalConnections()
    {
        int total = 0;
        foreach (var node in nodes)
        {
            total += node.connections.Count;
        }
        return total;
    }

    // Public method to manually reload from server
    public void ReloadFromServer()
    {
        if (!IsLoading)
        {
            StartCoroutine(LoadGraphFromServer());
        }
    }
}
