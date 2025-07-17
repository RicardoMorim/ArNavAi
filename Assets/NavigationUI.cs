using UnityEngine;
using UnityEngine.UI;
using WaypointNameSpace;
using System.Collections.Generic;

public class NavigationUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Text statusText;
    [SerializeField] private Text instructionText;
    [SerializeField] private Button stopNavigationButton;
    [SerializeField] private Dropdown destinationDropdown;
    [SerializeField] private Button startNavigationButton;
    
    [Header("Navigation Info")]
    [SerializeField] private Text distanceText;
    [SerializeField] private Text remainingWaypointsText;
    
    [Header("References")]
    [SerializeField] private ARNavigator arNavigator;
    [SerializeField] private MapManager mapManager;
    
    private List<Waypoint> availableDestinations = new List<Waypoint>();
    
    void Start()
    {
        // Get references if not assigned
        if (arNavigator == null)
            arNavigator = FindObjectOfType<ARNavigator>();
            
        if (mapManager == null)
            mapManager = FindObjectOfType<MapManager>();
        
        SetupUI();
        PopulateDestinations();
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
        if (destinationDropdown == null || mapManager == null) return;
        
        availableDestinations = mapManager.GetWaypoints();
        destinationDropdown.ClearOptions();
        
        List<string> options = new List<string>();
        foreach (var waypoint in availableDestinations)
        {
            string displayName = $"{waypoint.WaypointId}";
            if (!string.IsNullOrEmpty(waypoint.Description))
                displayName += $" - {waypoint.Description}";
            options.Add(displayName);
        }
        
        destinationDropdown.AddOptions(options);
    }
    
    public void StartNavigation()
    {
        if (arNavigator == null || destinationDropdown == null) return;
        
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
        if (arNavigator == null) return;
        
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
        if (arNavigator == null) return;
        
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
}