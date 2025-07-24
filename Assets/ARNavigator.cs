using System.Collections.Generic;
using UnityEngine;
using WaypointNameSpace;

public class ARNavigator : MonoBehaviour
{
    [Header("AR Navigation Configuration")]
    [SerializeField]
    private RectTransform uiArrow;

    [SerializeField]
    private float arrowHeight = 1.5f;

    [SerializeField]
    private int maxArrows = 5;

    [Header("Navigation State")]
    private List<WaypointGraphNode> currentPath = new List<WaypointGraphNode>();
    private int currentPathIndex = 0;
    private WaypointGraphNode currentTarget;

    [Header("Graph Reference")]
    [SerializeField]
    private WaypointGraphManager graphManager;

    private List<GameObject> activeArrows = new List<GameObject>();
    private bool navigationActive = false;
    private string currentWaypointId = null; // Set by QR scan
    private string lastDestinationId = null; // Store the last destination for path recalculation
    public string CurrentDestinationId => lastDestinationId;

    void Start()
    {
        if (graphManager == null)
            graphManager = FindFirstObjectByType<WaypointGraphManager>();
    }

    void Update()
    {
        if (navigationActive && currentPath.Count > 0 && currentTarget != null)
        {
            UpdateUIArrow();
        }
    }

    // Called by QRScanner when a QR code is scanned
    public void SetCurrentWaypointByQRCode(string qrValue)
    {
        var node = graphManager.GetNodeByQRCode(qrValue);
        if (node != null)
        {
            currentWaypointId = node.id;
            Debug.Log($"Current position set to waypoint {node.id} via QR code.");
        }
        else
        {
            Debug.LogWarning($"No waypoint found for QR code: {qrValue}");
        }
    }

    public void StartNavigation(string destinationId)
    {
        if (graphManager == null || string.IsNullOrEmpty(currentWaypointId))
        {
            Debug.LogError("GraphManager not found or current position not set!");
            return;
        }
        var path = FindPath(currentWaypointId, destinationId);
        if (path.Count > 1)
        {
            currentPath = path;
            // If first node is current position, skip it
            currentPathIndex = (path[0].id == currentWaypointId) ? 1 : 0;
            currentTarget = currentPath[currentPathIndex];
            navigationActive = true;
            Debug.Log($"Navigation started to {destinationId}");
            lastDestinationId = destinationId;
            ClearArrows();
        }
        else if (path.Count == 1 && path[0].id == destinationId)
        {
            // Already at destination
            currentPath.Clear();
            currentTarget = null;
            navigationActive = false;
            Debug.Log("Already at destination.");
        }
        else
        {
            Debug.LogError($"No path found to {destinationId}");
        }
    }

    public void RecalculatePathFromCurrent()
    {
        if (!string.IsNullOrEmpty(lastDestinationId))
        {
            Debug.Log($"Recalculating path from {currentWaypointId} to {lastDestinationId}");
            StartNavigation(lastDestinationId);
        }
        else
        {
            Debug.LogWarning("No destination set for path recalculation.");
        }
    }

    public void StopNavigation()
    {
        navigationActive = false;
        currentPath.Clear();
        currentTarget = null;

        // Destroy all arrows
        foreach (var arrow in activeArrows)
        {
            Destroy(arrow);
        }
        activeArrows.Clear();
    }

    List<WaypointGraphNode> FindPath(string startId, string endId)
    {
        var visited = new HashSet<string>();
        var queue = new Queue<List<WaypointGraphNode>>();
        var startNode = graphManager.GetNodeById(startId);
        if (startNode == null)
            return new List<WaypointGraphNode>();
        queue.Enqueue(new List<WaypointGraphNode> { startNode });
        while (queue.Count > 0)
        {
            var path = queue.Dequeue();
            var last = path[path.Count - 1];
            if (last.id == endId)
                return path;
            visited.Add(last.id);
            foreach (var conn in last.connections)
            {
                if (!visited.Contains(conn.toWaypointId))
                {
                    var nextNode = graphManager.GetNodeById(conn.toWaypointId);
                    if (nextNode != null)
                    {
                        var newPath = new List<WaypointGraphNode>(path) { nextNode };
                        queue.Enqueue(newPath);
                    }
                }
            }
        }
        return new List<WaypointGraphNode>();
    }

    public void UpdateUIArrow()
    {
        if (uiArrow == null || currentTarget == null)
            return;

        // Get direction to target in world space
        Vector3 toTarget = currentTarget.position - Camera.main.transform.position;
        toTarget.y = 0;

        // Get user's forward direction
        Vector3 userForward = Camera.main.transform.forward;
        userForward.y = 0;

        // Calculate angle between user's forward and direction to target
        float angle = Vector3.SignedAngle(userForward, toTarget, Vector3.up);

        // Rotate the UI arrow (z axis for UI)
        uiArrow.localEulerAngles = new Vector3(0, 0, -angle);
    }

    void ClearArrows()
    {
        foreach (var arrow in activeArrows)
        {
            if (arrow != null)
                Destroy(arrow);
        }
        activeArrows.Clear();
    }

    // Public properties for UI integration
    public bool IsNavigating => navigationActive;
    public WaypointGraphNode CurrentTarget => currentTarget;
    public int RemainingWaypoints => currentPath.Count - currentPathIndex - 1;
    public float DistanceToTarget =>
        currentTarget != null && currentPath.Count > currentPathIndex + 1
            ? Vector3.Distance(currentTarget.position, currentPath[currentPathIndex + 1].position)
            : 0f;
}
