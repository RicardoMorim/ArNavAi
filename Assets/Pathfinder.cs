using System.Collections.Generic;
using UnityEngine;
using WaypointNameSpace;

[System.Serializable]
public class NavGraph
{
    public List<Waypoint> nodes = new List<Waypoint>();
    public Dictionary<Waypoint, List<Waypoint>> adjacencyList = new Dictionary<Waypoint, List<Waypoint>>();
    
    public void BuildGraph(List<Waypoint> waypoints)
    {
        Debug.Log($"BuildGraph called with {waypoints?.Count ?? 0} waypoints");
        
        nodes = waypoints;
        adjacencyList.Clear();
        
        if (waypoints == null)
        {
            Debug.LogError("Waypoints list is null!");
            return;
        }
        
        foreach (var waypoint in waypoints)
        {
            if (waypoint == null)
            {
                Debug.LogWarning("Found null waypoint in list!");
                continue;
            }
            
            Debug.Log($"Building graph for waypoint: {waypoint.WaypointId} with {waypoint.ConnectedWaypoints.Count} connections");
            adjacencyList[waypoint] = waypoint.ConnectedWaypoints;
        }
        
        Debug.Log($"Graph built with {adjacencyList.Count} nodes");
    }
}

public class Pathfinder : MonoBehaviour
{
    [Header("Pathfinding Configuration")]
    [SerializeField] private NavGraph graph;
    [SerializeField] private List<Waypoint> currentPath = new List<Waypoint>();
    [SerializeField] private int currentPathIndex = 0;
    
    [Header("Debug")]
    [SerializeField] private bool showPath = true;
    [SerializeField] private Color pathColor = Color.blue;
    [SerializeField] private float pathWidth = 0.1f;

    // Properties matching your class diagram
    public NavGraph Graph => graph;
    public List<Waypoint> CurrentPath => currentPath;

    void Start()
    {
        if (graph == null)
            graph = new NavGraph();
    }

    void Update()
    {
        // You can add runtime pathfinding updates here if needed
    }

    public void Initialize(List<Waypoint> waypoints)
    {
        // Initialize graph if it's null
        if (graph == null)
            graph = new NavGraph();
            
        graph.BuildGraph(waypoints);
        Debug.Log($"Pathfinder initialized with {waypoints.Count} waypoints");
        
        // Add debug for graph building
        Debug.Log($"Graph nodes after build: {graph.nodes.Count}");
        Debug.Log($"Graph adjacency list count: {graph.adjacencyList.Count}");
    }

    public List<Waypoint> FindPath(Waypoint start, Waypoint end)
    {
        if (start == null || end == null)
        {
            Debug.LogError("Start or end waypoint is null");
            return new List<Waypoint>();
        }

        if (!graph.adjacencyList.ContainsKey(start) || !graph.adjacencyList.ContainsKey(end))
        {
            Debug.LogError("Start or end waypoint not found in graph");
            return new List<Waypoint>();
        }

        // Use A* pathfinding algorithm
        var path = FindPathAStar(start, end);
        
        if (path.Count > 0)
        {
            currentPath = path;
            currentPathIndex = 0;
            Debug.Log($"Path found with {path.Count} waypoints");
            LogPath(path);
        }
        else
        {
            Debug.LogWarning("No path found between waypoints");
        }

        return path;
    }

    List<Waypoint> FindPathAStar(Waypoint start, Waypoint end)
    {
        var openSet = new List<Waypoint>();
        var closedSet = new HashSet<Waypoint>();
        var cameFrom = new Dictionary<Waypoint, Waypoint>();
        var gScore = new Dictionary<Waypoint, float>();
        var fScore = new Dictionary<Waypoint, float>();

        // Initialize scores
        foreach (var waypoint in graph.nodes)
        {
            gScore[waypoint] = float.MaxValue;
            fScore[waypoint] = float.MaxValue;
        }

        gScore[start] = 0;
        fScore[start] = GetHeuristicDistance(start, end);
        openSet.Add(start);

        while (openSet.Count > 0)
        {
            // Get waypoint with lowest fScore
            var current = GetLowestFScore(openSet, fScore);
            
            if (current == end)
            {
                // Reconstruct path
                return ReconstructPath(cameFrom, current);
            }

            openSet.Remove(current);
            closedSet.Add(current);

            foreach (var neighbor in graph.adjacencyList[current])
            {
                if (neighbor == null || closedSet.Contains(neighbor))
                    continue;

                var tentativeGScore = gScore[current] + current.GetDistanceTo(neighbor);

                if (!openSet.Contains(neighbor))
                    openSet.Add(neighbor);
                else if (tentativeGScore >= gScore[neighbor])
                    continue;

                cameFrom[neighbor] = current;
                gScore[neighbor] = tentativeGScore;
                fScore[neighbor] = gScore[neighbor] + GetHeuristicDistance(neighbor, end);
            }
        }

        return new List<Waypoint>(); // No path found
    }

    Waypoint GetLowestFScore(List<Waypoint> openSet, Dictionary<Waypoint, float> fScore)
    {
        var lowest = openSet[0];
        foreach (var waypoint in openSet)
        {
            if (fScore[waypoint] < fScore[lowest])
                lowest = waypoint;
        }
        return lowest;
    }

    List<Waypoint> ReconstructPath(Dictionary<Waypoint, Waypoint> cameFrom, Waypoint current)
    {
        var path = new List<Waypoint> { current };
        
        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Insert(0, current);
        }
        
        return path;
    }

    float GetHeuristicDistance(Waypoint a, Waypoint b)
    {
        return Vector3.Distance(a.Position, b.Position);
    }

    public Waypoint GetNextStep()
    {
        if (currentPath.Count == 0 || currentPathIndex >= currentPath.Count)
            return null;

        var nextWaypoint = currentPath[currentPathIndex];
        currentPathIndex++;
        
        return nextWaypoint;
    }

    public void ResetPath()
    {
        currentPath.Clear();
        currentPathIndex = 0;
        Debug.Log("Path reset");
    }

    public bool HasPath()
    {
        return currentPath.Count > 0;
    }

    public bool IsPathComplete()
    {
        return currentPathIndex >= currentPath.Count;
    }

    public float GetPathLength()
    {
        if (currentPath.Count < 2)
            return 0f;

        float totalLength = 0f;
        for (int i = 0; i < currentPath.Count - 1; i++)
        {
            totalLength += currentPath[i].GetDistanceTo(currentPath[i + 1]);
        }
        return totalLength;
    }

    public Waypoint GetCurrentTarget()
    {
        if (currentPath.Count == 0 || currentPathIndex >= currentPath.Count)
            return null;
            
        return currentPath[currentPathIndex];
    }

    public int GetRemainingSteps()
    {
        return Mathf.Max(0, currentPath.Count - currentPathIndex);
    }

    void LogPath(List<Waypoint> path)
    {
        if (path.Count == 0)
        {
            Debug.Log("No path to log");
            return;
        }

        string pathString = "Path: ";
        for (int i = 0; i < path.Count; i++)
        {
            pathString += path[i].WaypointId;
            if (i < path.Count - 1)
                pathString += " → ";
        }
        Debug.Log(pathString);
    }

    // Visual debugging
    void OnDrawGizmos()
    {
        if (showPath && currentPath.Count > 1)
        {
            Gizmos.color = pathColor;
            
            for (int i = 0; i < currentPath.Count - 1; i++)
            {
                if (currentPath[i] != null && currentPath[i + 1] != null)
                {
                    Vector3 start = currentPath[i].Position;
                    Vector3 end = currentPath[i + 1].Position;
                    
                    // Draw thick line for path
                    Gizmos.DrawLine(start, end);
                    
                    // Draw arrow at end
                    Vector3 direction = (end - start).normalized;
                    Vector3 arrowLeft = end - direction * 0.3f + Vector3.Cross(direction, Vector3.up) * 0.2f;
                    Vector3 arrowRight = end - direction * 0.3f - Vector3.Cross(direction, Vector3.up) * 0.2f;
                    
                    Gizmos.DrawLine(end, arrowLeft);
                    Gizmos.DrawLine(end, arrowRight);
                }
            }
            
            // Draw current waypoint in different color
            if (currentPathIndex < currentPath.Count && currentPath[currentPathIndex] != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(currentPath[currentPathIndex].Position, 0.8f);
            }
        }
    }

    // Editor helper methods
    [ContextMenu("Clear Path")]
    public void ClearPath()
    {
        ResetPath();
    }

    [ContextMenu("Show Path Info")]
    public void ShowPathInfo()
    {
        if (currentPath.Count > 0)
        {
            Debug.Log($"Current path has {currentPath.Count} waypoints");
            Debug.Log($"Path length: {GetPathLength():F2} units");
            Debug.Log($"Current step: {currentPathIndex}/{currentPath.Count}");
            Debug.Log($"Remaining steps: {GetRemainingSteps()}");
            LogPath(currentPath);
        }
        else
        {
            Debug.Log("No active path");
        }
    }

    [ContextMenu("Test Pathfinding")]
    public void TestPathfinding()
    {
        if (graph.nodes.Count < 2)
        {
            Debug.LogWarning("Need at least 2 waypoints to test pathfinding");
            return;
        }

        var start = graph.nodes[0];
        var end = graph.nodes[graph.nodes.Count - 1];
        
        Debug.Log($"Testing path from {start.WaypointId} to {end.WaypointId}");
        FindPath(start, end);
    }
}