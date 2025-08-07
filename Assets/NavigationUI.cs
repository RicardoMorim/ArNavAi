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

    [Header("QR Scanner")]
    [SerializeField]
    private QRScanner qrScanner;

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
    public string lastScannedQRCode = null;

    void Start()
    {
        LogToStatus("NavigationUI Start called");

        // Auto-find dependencies if not assigned
        if (arNavigator == null)
            arNavigator = FindFirstObjectByType<ARNavigator>();

        if (graphManager == null)
            graphManager = FindFirstObjectByType<WaypointGraphManager>();

        if (qrScanner == null)
            qrScanner = FindFirstObjectByType<QRScanner>();

        // Subscribe to events
        if (qrScanner != null)
            qrScanner.OnQRCodeScanned += HandleQRCodeScanned;

        if (arNavigator != null)
        {
            arNavigator.OnNavigationStarted += HandleNavigationStarted;
            arNavigator.OnNavigationStopped += HandleNavigationStopped;
        }

        // Initialize UI
        PopulateDestinations();
        SetUIState(UIState.ChooseLocation);
        qrScanner?.StartScanning();
    }

    void Update()
    {
        UpdateNavigationInfo();
    }

    void SetupUI()
    {
        if (stopNavigationButton != null)
            stopNavigationButton.gameObject.SetActive(false);
    }

    public void PopulateStartLocations()
    {
        // This method does not populate the dropdown. It simply populates the available positions so that the user can scan a QR code and be validated
        if (graphManager == null)
            return;

        var options = new List<string>();
        foreach (var node in graphManager.nodes)
        {
            options.Add(node.name);
        }
    }

    void SetUIState(UIState state)
    {
        currentState = state;
        mainMenuPanel?.SetActive(state == UIState.MainMenu);
        chooseLocationPanel?.SetActive(state == UIState.ChooseLocation);
        navigationPanel?.SetActive(state == UIState.Navigating);

        // Hide all panels by default
        if (navigationPanel != null)
            navigationPanel.SetActive(false);
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
        if (chooseLocationPanel != null)
            chooseLocationPanel.SetActive(false);

        // Hide all buttons/dropdowns by default
        if (startNavigationButton != null)
            startNavigationButton.gameObject.SetActive(false);
        if (stopNavigationButton != null)
            stopNavigationButton.gameObject.SetActive(false);
        if (destinationDropdown != null)
            destinationDropdown.gameObject.SetActive(false);

        switch (state)
        {
            case UIState.MainMenu:
                PopulateStartLocations();
                if (mainMenuPanel != null)
                    mainMenuPanel.SetActive(true);
                break;
            case UIState.Scanning:
                // Optionally show a scanning panel or status
                break;
            case UIState.ChooseLocation:
                if (chooseLocationPanel != null)
                    chooseLocationPanel.SetActive(true);
                if (destinationDropdown != null)
                    destinationDropdown.gameObject.SetActive(true);
                if (startNavigationButton != null)
                    startNavigationButton.gameObject.SetActive(true); // <-- Ensure button is visible
                PopulateDestinations();
                break;
            case UIState.Navigating:
                if (navigationPanel != null)
                    navigationPanel.SetActive(true);
                if (stopNavigationButton != null)
                    stopNavigationButton.gameObject.SetActive(true);
                if (destinationDropdown != null)
                    destinationDropdown.gameObject.SetActive(true);

                arNavigator.UpdateNavigationFromCurrentPosition();
                break;
            case UIState.Idle:
                // All panels hidden
                break;
        }
    }

    public void EnterChooseLocationMode()
    {
        SetUIState(UIState.ChooseLocation);
        PopulateDestinations();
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
        LogToStatus($"Populated destination dropdown with {options.Count} options.");
    }

    public void StartNavigation()
    {
        if (destinationDropdown == null || arNavigator == null)
        {
            UpdateStatusText("Navigator or destination dropdown missing!");
            return;
        }

        int selectedIndex = destinationDropdown.value;
        if (selectedIndex >= 0 && selectedIndex < availableDestinations.Count)
        {
            var destinationNode = availableDestinations[selectedIndex];

            // Start navigation without current position
            arNavigator.StartNavigation(destinationNode.id);
            UpdateStatusText(
                $"Navigation to {destinationNode.name} started. Please scan a QR code to set your current location."
            );

            // Switch to scanning mode to get current position
            SetUIState(UIState.Scanning);
            qrScanner?.StartScanning();
        }
        else
        {
            UpdateStatusText("Please select a valid destination.");
        }
    }

    public void StopNavigation()
    {
        if (arNavigator == null)
            return;

        arNavigator.StopNavigation();
        UpdateStatusText("Navigation stopped");

        SetUIState(UIState.MainMenu);

        if (qrScanner != null)
        {
            qrScanner.StopScanning();
            LogToStatus("QR scanning stopped with navigation.");
        }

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
            // TODO: Update distance and remaining waypoints texts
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
        if (qrScanner != null)
        {
            LogToStatus("Starting QR scanning...");
            qrScanner.StartScanning();
        }
        else
        {
            LogToStatus("QRScanner not found!");
        }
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

    void OnDestroy()
    {
        // Unsubscribe from events
        if (qrScanner != null)
            qrScanner.OnQRCodeScanned -= HandleQRCodeScanned;

        if (arNavigator != null)
        {
            arNavigator.OnNavigationStarted -= HandleNavigationStarted;
            arNavigator.OnNavigationStopped -= HandleNavigationStopped;
        }
    }

    System.Collections.IEnumerator DelayedTransition()
    {
        yield return new WaitForSeconds(0.5f);
        SetUIState(UIState.ChooseLocation);
        qrScanner.StopScanning();
    }

    void HandleQRCodeScanned(string qrValue)
    {
        lastScannedQRCode = qrValue;

        if (currentState == UIState.Scanning && arNavigator.IsNavigating)
        {
            // We're in navigation mode waiting for position
            arNavigator.SetCurrentWaypoint(qrValue);
            SetUIState(UIState.Navigating);
            UpdateStatusText("Position set! Navigation active.");
        }
        else if (currentState != UIState.Navigating)
        {
            // Old behavior for other states
            StartCoroutine(DelayedTransition());
        }
        else
        {
            // Just update position during navigation
            arNavigator.SetCurrentWaypoint(qrValue);
        }
    }

    void HandleNavigationStarted()
    {
        // Update UI for navigation state
        SetUIState(UIState.Navigating);
        qrScanner?.StartScanning(); // Resume scanning for updates
    }

    void HandleNavigationStopped()
    {
        // Revert to scanning state
        SetUIState(UIState.Scanning);
        qrScanner?.StartScanning();
    }

    void LogToStatus(string message)
    {
        if (statusText != null)
            statusText.text += "\n" + message;
    }

    // Audio testing methods
    public void TestTTS()
    {
        if (arNavigator != null)
        {
            arNavigator.TestTTS();
        }
        else
        {
            Debug.LogWarning("[NavigationUI] Cannot test TTS: ARNavigator reference is null");
        }
    }

    public void TestS3Audio()
    {
        if (arNavigator != null)
        {
            arNavigator.TestS3Audio();
        }
        else
        {
            Debug.LogWarning("[NavigationUI] Cannot test S3 audio: ARNavigator reference is null");
        }
    }
}
