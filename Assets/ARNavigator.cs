using System.Collections.Generic;
using UnityEngine;
using WaypointNameSpace;

public class ARNavigator : MonoBehaviour
{
    [Header("AR Navigation Configuration")]
    [SerializeField]
    private ARArrow arrowPrefab;

    [SerializeField]
    private float arrowHeight = 1.5f;

    [SerializeField]
    private Color floorChangeColor = Color.magenta;

    [Header("Navigation State")]
    private List<WaypointGraphNode> currentPath = new();
    private int currentPathIndex = 0;
    private WaypointGraphNode currentTarget;
    private ARArrow mainArrow;

    [Header("Graph Reference")]
    [SerializeField]
    private WaypointGraphManager graphManager;
    private readonly List<ARArrow> activeArrows = new();
    private bool navigationActive = false;
    private string currentWaypointId;
    private string lastDestinationId;

    // Sensor fields
    private readonly Quaternion initialCompassHeading;
    private readonly bool hasInitialHeading = false;
    private readonly float? _referenceCompassHeading = null;

    // Coordinate mapping
    private Vector3 arSpaceOffset = Vector3.zero;
    private bool hasEstablishedOrigin = false;

    public string CurrentDestinationId => lastDestinationId;
    public System.Action OnNavigationStarted;
    public System.Action OnNavigationStopped;

    void Start()
    {
        if (graphManager == null)
            graphManager = FindFirstObjectByType<WaypointGraphManager>();

        // Enable compass and location services
        Input.compass.enabled = true;
        Input.location.Start();
    }

    void Update()
    {
        if (navigationActive && mainArrow != null)
        {
            UpdateNavigationArrow();
        }
    }

    // Called by QRScanner when a QR code is scanned
    public void SetCurrentWaypointByQRCode(string qrValue)
    {
        var node = graphManager.GetNodeByQRCode(qrValue);
        if (node != null)
        {
            // Establish coordinate mapping on first QR scan
            if (!hasEstablishedOrigin)
            {
                arSpaceOffset = Camera.main.transform.position - node.position;
                hasEstablishedOrigin = true;
                Debug.Log($"Coordinate origin set with offset: {arSpaceOffset}");
            }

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
            currentPathIndex = (path[0].id == currentWaypointId) ? 1 : 0;
            currentTarget = currentPath[currentPathIndex];
            navigationActive = true;
            Debug.Log($"Navigation started to {destinationId}");
            lastDestinationId = destinationId;
            ClearArrows();

            // Create single navigation arrow
            mainArrow = Instantiate(arrowPrefab);
            activeArrows.Add(mainArrow);

            // Trigger event
            OnNavigationStarted?.Invoke();
        }
        else if (path.Count == 1 && path[0].id == destinationId)
        {
            Debug.Log("Already at destination.");
            navigationActive = false;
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
        ClearArrows();

        // Trigger event
        OnNavigationStopped?.Invoke();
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
            var last = path[^1]; // Simplified indexing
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

    void UpdateNavigationArrow()
    {
        if (currentPath.Count <= currentPathIndex + 1)
            return;

        var connection = currentPath[currentPathIndex]
            .GetConnectionTo(currentPath[currentPathIndex + 1].id);
        if (connection == null)
            return;

        // Position at bottom center of screen, 1.5m in front of camera
        Vector3 screenPosition = new Vector3(0.5f, 0.1f, 1.5f);
        Vector3 worldPosition = Camera.main.ViewportToWorldPoint(screenPosition);
        mainArrow.transform.position = worldPosition;

        if (connection.IsVertical)
        {
            bool goingUp = connection.direction.y > 0;
            mainArrow.SetVertical(goingUp, floorChangeColor);
            mainArrow.transform.rotation = Quaternion.Euler(goingUp ? -90f : 90f, 0, 0);
        }
        else
        {
            mainArrow.SetVertical(false, Color.cyan);

            Vector3 targetPosition = hasEstablishedOrigin
                ? currentPath[currentPathIndex + 1].position + arSpaceOffset
                : currentPath[currentPathIndex + 1].position;

            // Get direction from camera to target
            Vector3 direction = targetPosition - Camera.main.transform.position;
            direction.y = 0; // Keep horizontal

            // Rotate arrow to face target while staying screen-aligned
            mainArrow.transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    float GetCurrentConnectionAngle()
    {
        // Gets the angle of the current path segment (0=north, 90=east, etc)
        Vector3 dir =
            currentPath[currentPathIndex + 1].position - currentPath[currentPathIndex].position;
        return Vector3.SignedAngle(Vector3.forward, dir.normalized, Vector3.up);
    }

    void ClearArrows()
    {
        foreach (var arrow in activeArrows)
        {
            if (arrow != null)
                Destroy(arrow);
        }
        activeArrows.Clear();
        mainArrow = null;
    }

    public bool IsNavigating => navigationActive;
    public WaypointGraphNode CurrentTarget => currentTarget;
    public int RemainingWaypoints => currentPath.Count - currentPathIndex - 1;
    public float DistanceToTarget =>
        currentTarget != null && currentPath.Count > currentPathIndex + 1
            ? Vector3.Distance(
                hasEstablishedOrigin
                    ? currentTarget.position + arSpaceOffset
                    : currentTarget.position,
                hasEstablishedOrigin
                    ? currentPath[currentPathIndex + 1].position + arSpaceOffset
                    : currentPath[currentPathIndex + 1].position
            )
            : 0f;
}
