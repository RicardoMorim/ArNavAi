using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WaypointNameSpace;

public class NavigationUI : MonoBehaviour
{
    public enum UIState
    {
        MainMenu,
        Scanning,
        ChooseLocation,
        Navigating,
        Idle,
    }

    private UIState currentState = UIState.MainMenu;

    [Header("UI Elements")]
    [SerializeField]
    private Text statusText;

    [SerializeField]
    private Text instructionText;

    [SerializeField]
    private Button stopNavigationButton;

    [SerializeField]
    private Button startNavigationButton;

    [SerializeField]
    private Dropdown destinationDropdown;

    [Header("Navigation Info")]
    [SerializeField]
    private Text distanceText;

    [SerializeField]
    private Text remainingWaypointsText;

    [Header("References")]
    [SerializeField]
    private ARNavigator arNavigator;

    [SerializeField]
    private WaypointGraphManager graphManager;

    [Header("UI Panels")]
    [SerializeField]
    private GameObject mainMenuPanel;

    [SerializeField]
    private GameObject chooseLocationPanel;

    [SerializeField]
    private GameObject navigationPanel;

    private List<WaypointGraphNode> availableDestinations = new List<WaypointGraphNode>();

    void Start()
    {
        LogToStatus("NavigationUI Start called");

        // Get references if not assigned
        if (arNavigator == null)
        {
            arNavigator = FindFirstObjectByType<ARNavigator>();
            LogToStatus($"Auto-found ARNavigator: {arNavigator != null}");
        }

        if (graphManager == null)
        {
            graphManager = FindFirstObjectByType<WaypointGraphManager>();
            LogToStatus($"Auto-found WaypointGraphManager: {graphManager != null}");
        }

        PopulateDestinations();
        SetupUI();
        SetUIState(UIState.MainMenu);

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
        {
            startNavigationButton.onClick.AddListener(() =>
            {
                StartNavigation();
                SetUIState(UIState.Navigating);
            });
        }

        if (stopNavigationButton != null)
        {
            stopNavigationButton.onClick.AddListener(() =>
            {
                StopNavigation();
                SetUIState(UIState.MainMenu);
            });
        }

        // Initially hide navigation controls
        if (stopNavigationButton != null)
            stopNavigationButton.gameObject.SetActive(false);
    }

    public void SetUIState(UIState state)
    {
        currentState = state;
        mainMenuPanel.SetActive(state == UIState.MainMenu);
        chooseLocationPanel.SetActive(state == UIState.ChooseLocation);
        navigationPanel.SetActive(state == UIState.Navigating);

        // Hide all panels by default
        if (navigationPanel != null)
            navigationPanel.SetActive(false);
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
        if (chooseLocationPanel != null)
            chooseLocationPanel.SetActive(false);

        // Hide all buttons by default
        if (startNavigationButton != null)
            startNavigationButton.gameObject.SetActive(false);
        if (stopNavigationButton != null)
            stopNavigationButton.gameObject.SetActive(false);
        if (destinationDropdown != null)
            destinationDropdown.gameObject.SetActive(false);

        switch (state)
        {
            case UIState.MainMenu:
                if (mainMenuPanel != null)
                    mainMenuPanel.SetActive(true);
                break;
            case UIState.Scanning:
                // No floor control panel needed
                break;
            case UIState.ChooseLocation:
                if (chooseLocationPanel != null)
                    chooseLocationPanel.SetActive(true);
                break;
            case UIState.Navigating:
                if (navigationPanel != null)
                    navigationPanel.SetActive(true);
                if (stopNavigationButton != null)
                    stopNavigationButton.gameObject.SetActive(true);
                if (destinationDropdown != null)
                    destinationDropdown.gameObject.SetActive(true);
                break;
            case UIState.Idle:
                // All panels hidden
                break;
        }
    }

    public void EnterChooseLocationMode()
    {
        SetUIState(UIState.ChooseLocation);
    }

    public void PopulateDestinations()
    {
        if (destinationDropdown == null || graphManager == null)
            return;

        destinationDropdown.ClearOptions();
        var options = new List<string>();
        availableDestinations.Clear();

        foreach (var node in graphManager.nodes)
        {
            options.Add(node.name);
            availableDestinations.Add(node);
        }
        destinationDropdown.AddOptions(options);
    }

    public void StartNavigation()
    {
        if (arNavigator == null || destinationDropdown == null)
            return;

        int selectedIndex = destinationDropdown.value;
        if (selectedIndex >= 0 && selectedIndex < availableDestinations.Count)
        {
            WaypointGraphNode destination = availableDestinations[selectedIndex];
            arNavigator.StartNavigation(destination.id);

            // UI state is now handled by SetUIState
            if (destinationDropdown != null)
                destinationDropdown.interactable = false;

            UpdateStatusText($"Navigating to {destination.name}");
        }
    }

    public void StopNavigation()
    {
        if (arNavigator == null)
            return;

        arNavigator.StopNavigation();

        // UI state is now handled by SetUIState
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
                instructionText.text = $"Walk to: {arNavigator.CurrentTarget.id}";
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

    public void UpdateStatusText(string message)
    {
        if (statusText != null)
            statusText.text = message;
        LogToStatus($"UI: {message}");
    }

    [ContextMenu("Debug NavigationUI")]
    public void DebugNavigationUI()
    {
        LogToStatus("=== NavigationUI Debug ===");
        // MapManager is obsolete, no longer needed
        LogToStatus($"ARNavigator assigned: {arNavigator != null}");
        LogToStatus($"Dropdown assigned: {destinationDropdown != null}");

        if (graphManager != null)
        {
            var nodes = graphManager.nodes;
            LogToStatus($"WaypointGraphManager has {nodes.Count} waypoints");

            foreach (var node in nodes)
            {
                LogToStatus($"Waypoint: {node.id}");
            }
        }

        if (destinationDropdown != null)
        {
            LogToStatus($"Dropdown options: {destinationDropdown.options.Count}");
        }
    }

    public void EnterScanningMode()
    {
        SetUIState(UIState.Scanning);
        LogToStatus("Entered scanning mode - UI updated");
        // Optionally trigger QRScanner to start scanning
        var qrScanner = FindObjectOfType<QRScanner>();
        if (qrScanner != null)
            qrScanner.StartScanning();
    }

    public void ExitScanningMode()
    {
        SetUIState(UIState.MainMenu);
        LogToStatus("Exited scanning mode - UI updated");
    }

    [ContextMenu("Test Dropdown Population")]
    public void TestDropdownPopulation()
    {
        PopulateDestinations();
    }

    void ShowArrow(WaypointGraphNode from, WaypointGraphNode to)
    {
        Vector3 arrowPos = from.position + Vector3.up * 1.5f;
        Vector3 direction = (to.position - from.position).normalized;
        // Use arrowPrefab from ARNavigator if available
        if (arNavigator != null)
        {
            var prefabField = typeof(ARNavigator).GetField(
                "arrowPrefab",
                System.Reflection.BindingFlags.NonPublic
                    | System.Reflection.BindingFlags.Instance
                    | System.Reflection.BindingFlags.Public
            );
            if (prefabField != null)
            {
                GameObject arrowPrefab = prefabField.GetValue(arNavigator) as GameObject;
                if (arrowPrefab != null)
                {
                    GameObject arrow = Instantiate(
                        arrowPrefab,
                        arrowPos,
                        Quaternion.LookRotation(direction)
                    );
                }
            }
        }
    }

    void LogToStatus(string message)
    {
        if (statusText != null)
            statusText.text += "\n" + message;
        LogToStatus(message);
    }
}
