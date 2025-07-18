using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WaypointNameSpace;

public class NavigationUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField]
    private Text statusText;

    [SerializeField]
    private Text instructionText;

    [SerializeField]
    private Button stopNavigationButton;

    [SerializeField]
    private Dropdown destinationDropdown;

    [SerializeField]
    private Button startNavigationButton;

    [Header("Navigation Info")]
    [SerializeField]
    private Text distanceText;

    [SerializeField]
    private Text remainingWaypointsText;

    [Header("References")]
    [SerializeField]
    private ARNavigator arNavigator;

    [SerializeField]
    private MapManager mapManager;

    [Header("UI Panels")]
    [SerializeField]
    private GameObject navigationPanel;

    [SerializeField]
    private GameObject scanningPanel;

    [SerializeField]
    private GameObject mainMenuPanel;

    private List<Waypoint> availableDestinations = new List<Waypoint>();

    void Start()
    {
        Debug.Log("NavigationUI Start called");

        // Get references if not assigned
        if (arNavigator == null)
        {
            arNavigator = FindObjectOfType<ARNavigator>();
            Debug.Log($"Auto-found ARNavigator: {arNavigator != null}");
        }

        if (mapManager == null)
        {
            mapManager = FindObjectOfType<MapManager>();
            Debug.Log($"Auto-found MapManager: {mapManager != null}");
        }

        SetupUI();

        // Force population after MapManager has loaded
        Invoke("PopulateDestinations", 1f); // Increased delay
    }

    void Update()
    {
        UpdateNavigationInfo();
    }

    void SetupUI()
    {
        // Setup button listeners
        if (startNavigationButton != null)
            startNavigationButton.onClick.AddListener(StartNavigation);

        if (stopNavigationButton != null)
            stopNavigationButton.onClick.AddListener(StopNavigation);

        // Initially hide navigation controls
        if (stopNavigationButton != null)
            stopNavigationButton.gameObject.SetActive(false);
    }

    void PopulateDestinations()
    {
        Debug.Log("PopulateDestinations called");

        if (destinationDropdown == null)
        {
            Debug.LogError("Destination dropdown is null!");
            return;
        }

        if (mapManager == null)
        {
            Debug.LogError("MapManager is null!");
            return;
        }

        var waypoints = mapManager.GetWaypoints();
        Debug.Log($"Found {waypoints.Count} waypoints");

        if (waypoints.Count == 0)
        {
            Debug.LogWarning("No waypoints found in MapManager!");
            return;
        }

        availableDestinations = waypoints;
        destinationDropdown.ClearOptions();

        List<string> options = new List<string>();
        foreach (var waypoint in availableDestinations)
        {
            string displayName = waypoint.WaypointId;
            options.Add(displayName);
            Debug.Log($"Added option: {displayName}");
        }

        destinationDropdown.AddOptions(options);
        Debug.Log($"Dropdown populated with {options.Count} options");
    }

    public void StartNavigation()
    {
        if (arNavigator == null || destinationDropdown == null)
            return;

        int selectedIndex = destinationDropdown.value;
        if (selectedIndex >= 0 && selectedIndex < availableDestinations.Count)
        {
            Waypoint destination = availableDestinations[selectedIndex];
            arNavigator.StartNavigation(destination);

            // Update UI state
            if (startNavigationButton != null)
                startNavigationButton.gameObject.SetActive(false);
            if (stopNavigationButton != null)
                stopNavigationButton.gameObject.SetActive(true);
            if (destinationDropdown != null)
                destinationDropdown.interactable = false;

            UpdateStatusText($"Navigating to {destination.WaypointId}");
        }
    }

    public void StopNavigation()
    {
        if (arNavigator == null)
            return;

        arNavigator.StopNavigation();

        // Update UI state
        if (startNavigationButton != null)
            startNavigationButton.gameObject.SetActive(true);
        if (stopNavigationButton != null)
            stopNavigationButton.gameObject.SetActive(false);
        if (destinationDropdown != null)
            destinationDropdown.interactable = true;

        UpdateStatusText("Navigation stopped");
        ClearNavigationInfo();
    }

    void UpdateNavigationInfo()
    {
        if (arNavigator == null)
            return;

        if (arNavigator.IsNavigating)
        {
            // Update distance
            if (distanceText != null)
            {
                float distance = arNavigator.DistanceToTarget;
                distanceText.text = $"Distance: {distance:F1}m";
            }

            // Update remaining waypoints
            if (remainingWaypointsText != null)
            {
                int remaining = arNavigator.RemainingWaypoints;
                remainingWaypointsText.text = $"Waypoints left: {remaining}";
            }

            // Update instruction
            if (instructionText != null && arNavigator.CurrentTarget != null)
            {
                instructionText.text = $"Walk to: {arNavigator.CurrentTarget.WaypointId}";
            }
        }
    }

    void ClearNavigationInfo()
    {
        if (distanceText != null)
            distanceText.text = "";
        if (remainingWaypointsText != null)
            remainingWaypointsText.text = "";
        if (instructionText != null)
            instructionText.text = "";
    }

    void UpdateStatusText(string message)
    {
        if (statusText != null)
            statusText.text = message;
        Debug.Log($"UI: {message}");
    }

    [ContextMenu("Debug NavigationUI")]
    public void DebugNavigationUI()
    {
        Debug.Log("=== NavigationUI Debug ===");
        Debug.Log($"MapManager assigned: {mapManager != null}");
        Debug.Log($"ARNavigator assigned: {arNavigator != null}");
        Debug.Log($"Dropdown assigned: {destinationDropdown != null}");

        if (mapManager != null)
        {
            var waypoints = mapManager.GetWaypoints();
            Debug.Log($"MapManager has {waypoints.Count} waypoints");

            foreach (var wp in waypoints)
            {
                Debug.Log($"Waypoint: {wp.WaypointId}");
            }
        }

        if (destinationDropdown != null)
        {
            Debug.Log($"Dropdown options: {destinationDropdown.options.Count}");
        }
    }

    public void EnterScanningMode()
    {
        // Hide navigation UI
        if (navigationPanel != null)
            navigationPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        // Show only scanning UI
        if (scanningPanel != null)
            scanningPanel.SetActive(true);

        Debug.Log("Entered scanning mode - UI hidden");
    }

    public void ExitScanningMode()
    {
        // Show navigation UI
        if (navigationPanel != null)
            navigationPanel.SetActive(true);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        // Hide scanning UI
        if (scanningPanel != null)
            scanningPanel.SetActive(false);

        Debug.Log("Exited scanning mode - UI restored");
    }

    [ContextMenu("Test Dropdown Population")]
    public void TestDropdownPopulation()
    {
        PopulateDestinations();
    }
}
