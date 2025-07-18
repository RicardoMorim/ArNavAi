using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WaypointNameSpace;

[System.Serializable]
public class Room
{
    public string roomId;
    public string roomName;
    public List<Waypoint> roomWaypoints = new List<Waypoint>();
}

[System.Serializable]
public class MapData
{
    public string mapName;
    public List<Room> rooms = new List<Room>();
    public List<Waypoint> allWaypoints = new List<Waypoint>();
}

public class MapManager : MonoBehaviour
{
    [Header("Multi-Level Configuration")]
    [SerializeField]
    private int currentLevel = 1;

    [SerializeField]
    private List<int> availableLevels = new List<int> { 1, 2, 3 };

    [Header("Map Configuration")]
    [SerializeField]
    private MapData mapData;

    [SerializeField]
    private Transform waypointsParent;

    [SerializeField]
    private List<Waypoint> waypoints = new List<Waypoint>();

    [SerializeField]
    private List<Room> rooms = new List<Room>();

    [Header("Auto-Setup")]
    [SerializeField]
    private bool autoFindWaypoints = true;

    [SerializeField]
    private bool autoConnectNearbyWaypoints = false;

    [SerializeField]
    private float autoConnectDistance = 3f;

    [Header("Pathfinding")]
    [SerializeField]
    private Pathfinder pathfinder;

    [Header("Debug")]
    [SerializeField]
    private bool showDebugInfo = true;

    [Header("UI Integration")]
    [SerializeField]
    private NavigationUI navigationUI;

    void Start()
    {
        LoadMap();
        InitializePathfinder();

        // Initialize UI if present
        if (navigationUI == null)
            navigationUI = FindObjectOfType<NavigationUI>();
    }

    void InitializePathfinder()
    {
        Debug.Log("=== InitializePathfinder Debug ===");
        Debug.Log($"Waypoints count before pathfinder init: {waypoints.Count}");

        // Try assigned pathfinder first
        if (pathfinder == null)
        {
            Debug.Log("Pathfinder not assigned, searching for one...");
            pathfinder = FindObjectOfType<Pathfinder>();
            Debug.Log($"Found pathfinder: {pathfinder != null}");
        }
        else
        {
            Debug.Log("Pathfinder already assigned");
        }

        if (pathfinder != null)
        {
            Debug.Log($"Initializing pathfinder with {waypoints.Count} waypoints");
            pathfinder.Initialize(waypoints);

            // Verify initialization worked
            Debug.Log($"After init - Graph nodes: {pathfinder.Graph?.nodes?.Count ?? -1}");
            Debug.Log(
                $"After init - Adjacency list: {pathfinder.Graph?.adjacencyList?.Count ?? -1}"
            );
        }
        else
        {
            Debug.LogError(
                "Pathfinder not found! Please add Pathfinder script to a GameObject in the scene."
            );
        }
    }

    void Update()
    {
        // You can add runtime logic here if needed
    }

    public void LoadMap()
    {
        if (autoFindWaypoints)
        {
            FindAllWaypoints();
        }

        if (autoConnectNearbyWaypoints)
        {
            AutoConnectNearbyWaypoints();
        }

        InitializeMapData();

        if (showDebugInfo)
        {
            Debug.Log($"Map loaded with {waypoints.Count} waypoints and {rooms.Count} rooms");
        }
    }

    void FindAllWaypoints()
    {
        // Only auto-find if the list is empty or auto-find is specifically enabled
        if (!autoFindWaypoints && waypoints.Count > 0)
        {
            Debug.Log(
                "Auto-find disabled and waypoints already assigned. Keeping existing waypoints."
            );
            return;
        }

        waypoints.Clear();

        // Find waypoints under the parent object
        if (waypointsParent != null)
        {
            var foundWaypoints = waypointsParent.GetComponentsInChildren<Waypoint>();

            // Sort by waypoint ID to maintain consistent order
            var sortedWaypoints = foundWaypoints.OrderBy(wp => wp.WaypointId).ToList();
            waypoints.AddRange(sortedWaypoints);
        }
        else
        {
            // Find all waypoints in the scene
            var foundWaypoints = FindObjectsOfType<Waypoint>();

            // Sort by waypoint ID to maintain consistent order
            var sortedWaypoints = foundWaypoints.OrderBy(wp => wp.WaypointId).ToList();
            waypoints.AddRange(sortedWaypoints);
        }

        Debug.Log($"Found {waypoints.Count} waypoints");
    }

    void AutoConnectNearbyWaypoints()
    {
        foreach (var waypoint in waypoints)
        {
            foreach (var otherWaypoint in waypoints)
            {
                if (waypoint != otherWaypoint)
                {
                    float distance = Vector3.Distance(waypoint.Position, otherWaypoint.Position);
                    if (distance <= autoConnectDistance)
                    {
                        waypoint.AddConnection(otherWaypoint);
                    }
                }
            }
        }
    }

    void InitializeMapData()
    {
        if (mapData == null)
            mapData = new MapData();

        mapData.allWaypoints = waypoints;
        mapData.rooms = rooms;
    }

    // Public methods for accessing waypoints
    public List<Waypoint> GetWaypoints()
    {
        return waypoints;
    }

    public Room GetRoomData(string roomId)
    {
        return rooms.Find(room => room.roomId == roomId);
    }

    public Waypoint GetWaypointById(string waypointId)
    {
        return waypoints.Find(wp => wp.WaypointId == waypointId);
    }

    public List<Waypoint> GetWaypointsByType(WaypointType type)
    {
        return waypoints.FindAll(wp => wp.Type == type);
    }

    public Waypoint GetNearestWaypoint(Vector3 position)
    {
        Waypoint nearest = null;
        float minDistance = float.MaxValue;

        foreach (var waypoint in waypoints)
        {
            float distance = Vector3.Distance(position, waypoint.Position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = waypoint;
            }
        }

        return nearest;
    }

    // Editor helper methods
    [ContextMenu("Refresh Waypoints")]
    public void RefreshWaypoints()
    {
        LoadMap();
    }

    [ContextMenu("Auto-Connect Nearby Waypoints")]
    public void AutoConnectWaypoints()
    {
        AutoConnectNearbyWaypoints();
        Debug.Log("Auto-connected nearby waypoints");
    }

    [ContextMenu("Clear All Connections")]
    public void ClearAllConnections()
    {
        foreach (var waypoint in waypoints)
        {
            waypoint.ConnectedWaypoints.Clear();
        }
        Debug.Log("Cleared all waypoint connections");
    }

    // Validation method
    public bool ValidateWaypointConnections()
    {
        bool isValid = true;

        foreach (var waypoint in waypoints)
        {
            if (waypoint.ConnectedWaypoints.Count == 0)
            {
                Debug.LogWarning($"Waypoint {waypoint.WaypointId} has no connections!");
                isValid = false;
            }
        }

        return isValid;
    }

    public List<Waypoint> GetWaypointsForLevel(int level)
    {
        return waypoints.FindAll(wp => wp.getFloorLevel() == level);
    }

    public List<Waypoint> GetLevelTransitions(int fromLevel, int toLevel)
    {
        return waypoints.FindAll(wp =>
            wp.getFloorLevel() == fromLevel
            && wp.getTargetLevel() == toLevel
            && (wp.Type == WaypointType.Elevator || wp.Type == WaypointType.Stairs)
        );
    }

    public List<Waypoint> FindPath(string startWaypointId, string endWaypointId)
    {
        var startWaypoint = GetWaypointById(startWaypointId);
        var endWaypoint = GetWaypointById(endWaypointId);

        if (startWaypoint == null || endWaypoint == null)
        {
            Debug.LogError($"Waypoint not found: Start='{startWaypointId}', End='{endWaypointId}'");
            return new List<Waypoint>();
        }

        return pathfinder.FindPath(startWaypoint, endWaypoint);
    }

    [ContextMenu("Test Complete Navigation")]
    public void TestCompleteNavigation()
    {
        // Force refresh first
        LoadMap();

        // Test if pathfinder is connected
        if (pathfinder == null)
        {
            Debug.LogError("Pathfinder not connected to MapManager!");
            return;
        }

        // Test pathfinding with actual waypoints
        if (waypoints.Count >= 2)
        {
            var startWaypoint = waypoints[0];
            var endWaypoint = waypoints[waypoints.Count - 1];

            Debug.Log(
                $"Testing navigation from {startWaypoint.WaypointId} to {endWaypoint.WaypointId}"
            );
            var path = pathfinder.FindPath(startWaypoint, endWaypoint);

            if (path.Count > 0)
            {
                Debug.Log($"✅ Navigation test successful! Path length: {path.Count} waypoints");
            }
            else
            {
                Debug.Log("❌ Navigation test failed - no path found");
            }
        }
        else
        {
            Debug.LogWarning($"Need at least 2 waypoints for testing. Found: {waypoints.Count}");
        }
    }

    [ContextMenu("Debug Waypoint Connections")]
    public void DebugWaypointConnections()
    {
        Debug.Log($"=== Waypoint Connection Debug ===");
        Debug.Log($"Total waypoints: {waypoints.Count}");

        foreach (var waypoint in waypoints)
        {
            Debug.Log(
                $"Waypoint '{waypoint.WaypointId}' has {waypoint.ConnectedWaypoints.Count} connections:"
            );
            foreach (var connected in waypoint.ConnectedWaypoints)
            {
                if (connected != null)
                    Debug.Log($"  → {connected.WaypointId}");
            }
        }

        // Check if pathfinder graph is built
        if (pathfinder?.Graph?.adjacencyList != null)
        {
            Debug.Log($"Pathfinder graph has {pathfinder.Graph.adjacencyList.Count} nodes");
        }
    }

    [ContextMenu("Debug Pathfinder Connection")]
    public void DebugPathfinderConnection()
    {
        Debug.Log($"=== Pathfinder Connection Debug ===");
        Debug.Log($"Pathfinder assigned in inspector: {pathfinder != null}");

        if (pathfinder == null)
        {
            var foundPathfinder = FindObjectOfType<Pathfinder>();
            Debug.Log($"Pathfinder found in scene: {foundPathfinder != null}");

            if (foundPathfinder != null)
            {
                Debug.Log($"Found pathfinder on GameObject: {foundPathfinder.gameObject.name}");
                pathfinder = foundPathfinder; // Auto-assign it
            }
        }
        else
        {
            Debug.Log($"Pathfinder is on GameObject: {pathfinder.gameObject.name}");
            Debug.Log($"Pathfinder graph nodes: {pathfinder.Graph?.nodes?.Count ?? 0}");
        }
    }

    public void StartNavigationFromUI(string destinationId)
    {
        var destination = GetWaypointById(destinationId);
        if (destination != null)
        {
            var arNavigator = FindObjectOfType<ARNavigator>();
            if (arNavigator != null)
            {
                arNavigator.StartNavigation(destination);
            }
        }
    }
}
