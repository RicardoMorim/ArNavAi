using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using WaypointNameSpace;

public class ARNavigator : MonoBehaviour
{
    [Header("AR Navigation Configuration")]
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Transform arCamera;
    [SerializeField] private float arrowSpacing = 2f;
    [SerializeField] private float arrowHeight = 1.5f;
    [SerializeField] private int maxArrows = 5;
    
    [Header("Navigation State")]
    [SerializeField] private List<Waypoint> currentPath = new List<Waypoint>();
    [SerializeField] private Waypoint currentTarget;
    [SerializeField] private int currentPathIndex = 0;
    
    [Header("AR Integration")]
    [SerializeField] private MapManager mapManager;
    [SerializeField] private Pathfinder pathfinder;
    
    private List<GameObject> activeArrows = new List<GameObject>();
    private bool navigationActive = false;
    
    void Start()
    {
        // Get references if not assigned
        if (arCamera == null)
            arCamera = Camera.main.transform;
        
        if (mapManager == null)
            mapManager = FindObjectOfType<MapManager>();
            
        if (pathfinder == null)
            pathfinder = FindObjectOfType<Pathfinder>();
    }
    
    void Update()
    {
        if (navigationActive && currentPath.Count > 0)
        {
            UpdateArrowPositions();
            CheckWaypointReached();
        }
    }
    
    public void StartNavigation(Waypoint destination)
    {
        if (mapManager == null || pathfinder == null)
        {
            Debug.LogError("MapManager or Pathfinder not found!");
            return;
        }
        
        // Get current position (for now, use camera position)
        Vector3 currentPosition = arCamera.position;
        Waypoint startWaypoint = mapManager.GetNearestWaypoint(currentPosition);
        
        if (startWaypoint == null)
        {
            Debug.LogError("No waypoint found near current position!");
            return;
        }
        
        // Find path
        currentPath = pathfinder.FindPath(startWaypoint, destination);
        
        if (currentPath.Count > 0)
        {
            currentPathIndex = 0;
            currentTarget = currentPath[0];
            navigationActive = true;
            
            PlaceArrows();
            Debug.Log($"Navigation started to {destination.WaypointId}");
        }
        else
        {
            Debug.LogError($"No path found to {destination.WaypointId}");
        }
    }
    
    public void StopNavigation()
    {
        navigationActive = false;
        ClearArrows();
        currentPath.Clear();
        currentTarget = null;
        Debug.Log("Navigation stopped");
    }
    
    void PlaceArrows()
    {
        ClearArrows();
        
        if (currentPath.Count == 0) return;
        
        // Place arrows along the path
        int arrowsToPlace = Mathf.Min(maxArrows, currentPath.Count - currentPathIndex);
        
        for (int i = 0; i < arrowsToPlace; i++)
        {
            int pathIndex = currentPathIndex + i;
            if (pathIndex >= currentPath.Count) break;
            
            Vector3 arrowPosition = currentPath[pathIndex].Position;
            arrowPosition.y += arrowHeight; // Raise arrows above ground
            
            GameObject arrow = Instantiate(arrowPrefab, arrowPosition, Quaternion.identity);
            
            // Point arrow toward next waypoint
            if (pathIndex < currentPath.Count - 1)
            {
                Vector3 direction = (currentPath[pathIndex + 1].Position - currentPath[pathIndex].Position).normalized;
                arrow.transform.rotation = Quaternion.LookRotation(direction);
            }
            
            // Color the current target arrow differently
            ARArrow arrowScript = arrow.GetComponent<ARArrow>();
            if (arrowScript != null)
            {
                if (pathIndex == currentPathIndex)
                {
                    arrowScript.SetColor(Color.green); // Current target
                }
                else
                {
                    arrowScript.SetColor(Color.blue); // Future waypoints
                }
            }
            
            activeArrows.Add(arrow);
        }
    }
    
    void UpdateArrowPositions()
    {
        // Update arrow visibility based on camera position
        foreach (GameObject arrow in activeArrows)
        {
            if (arrow != null)
            {
                // Check if arrow is visible and within reasonable distance
                float distanceToCamera = Vector3.Distance(arrow.transform.position, arCamera.position);
                bool shouldShow = distanceToCamera < 20f; // Show arrows within 20 meters
                
                arrow.SetActive(shouldShow);
            }
        }
    }
    
    void CheckWaypointReached()
    {
        if (currentTarget == null) return;
        
        float distanceToTarget = Vector3.Distance(arCamera.position, currentTarget.Position);
        
        // If close enough to current target, move to next waypoint
        if (distanceToTarget < 2f) // 2 meter threshold
        {
            currentPathIndex++;
            
            if (currentPathIndex >= currentPath.Count)
            {
                // Reached destination
                OnDestinationReached();
            }
            else
            {
                // Move to next waypoint
                currentTarget = currentPath[currentPathIndex];
                PlaceArrows(); // Update arrow display
                Debug.Log($"Reached waypoint, moving to {currentTarget.WaypointId}");
            }
        }
    }
    
    void OnDestinationReached()
    {
        Debug.Log("🎯 Destination reached!");
        StopNavigation();
        
        // TODO: add celebration effects here
        // Show completion UI
        // Play success sound
    }
    
    void ClearArrows()
    {
        foreach (GameObject arrow in activeArrows)
        {
            if (arrow != null)
            {
                DestroyImmediate(arrow);
            }
        }
        activeArrows.Clear();
    }
    
    // Public methods for UI integration
    public bool IsNavigating => navigationActive;
    public Waypoint CurrentTarget => currentTarget;
    public int RemainingWaypoints => currentPath.Count - currentPathIndex;
    public float DistanceToTarget => currentTarget != null ? 
        Vector3.Distance(arCamera.position, currentTarget.Position) : 0f;
        
    // Editor testing methods
    [ContextMenu("Test Navigation to First Waypoint")]
    public void TestNavigation()
    {
        if (mapManager != null && mapManager.GetWaypoints().Count > 0)
        {
            var destination = mapManager.GetWaypoints()[mapManager.GetWaypoints().Count - 1];
            StartNavigation(destination);
        }
    }
    
    [ContextMenu("Stop Test Navigation")]
    public void StopTestNavigation()
    {
        StopNavigation();
    }
}