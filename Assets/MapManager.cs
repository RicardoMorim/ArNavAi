using System.Collections.Generic;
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
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private List<int> availableLevels = new List<int> { 1, 2, 3 };


    [Header("Map Configuration")]
    [SerializeField] private MapData mapData;
    [SerializeField] private Transform waypointsParent;
    [SerializeField] private List<Waypoint> waypoints = new List<Waypoint>();
    [SerializeField] private List<Room> rooms = new List<Room>();

    [Header("Auto-Setup")]
    [SerializeField] private bool autoFindWaypoints = true;
    [SerializeField] private bool autoConnectNearbyWaypoints = false;
    [SerializeField] private float autoConnectDistance = 3f;

    [Header("Debug")]
    [SerializeField] private bool showDebugInfo = true;

    void Start()
    {
        LoadMap();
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
        waypoints.Clear();

        // Find waypoints under the parent object
        if (waypointsParent != null)
        {
            waypoints.AddRange(waypointsParent.GetComponentsInChildren<Waypoint>());
        }
        else
        {
            // Find all waypoints in the scene
            waypoints.AddRange(FindObjectsOfType<Waypoint>());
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
            wp.getFloorLevel() == fromLevel &&
            wp.getFloorLevel() == toLevel &&
            (wp.Type == WaypointType.Elevator || wp.Type == WaypointType.Stairs)
        );
    }
}