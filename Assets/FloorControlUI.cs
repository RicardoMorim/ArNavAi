using UnityEngine;
using UnityEngine.UI;

public class FloorControlUI : MonoBehaviour
{
    [Header("Floor Control")]
    [SerializeField]
    private BuildingScanner buildingScanner;

    [SerializeField]
    private Button floor1Button;

    [SerializeField]
    private Button floor2Button;

    [SerializeField]
    private Button floor3Button;

    [SerializeField]
    private Text currentFloorText;

    [Header("Scanning Control")]
    [SerializeField]
    private Button startScanButton;

    [SerializeField]
    private Button stopScanButton;

    [SerializeField]
    private Button saveBuildingButton;

    [SerializeField]
    private Button loadBuildingButton;

    void Start()
    {
        // Find BuildingScanner if not assigned
        if (buildingScanner == null)
            buildingScanner = FindObjectOfType<BuildingScanner>();

        SetupButtons();
        UpdateFloorDisplay();
    }

    void SetupButtons()
    {
        if (floor1Button != null)
            floor1Button.onClick.AddListener(() => SetFloor(1));

        if (floor2Button != null)
            floor2Button.onClick.AddListener(() => SetFloor(2));

        if (floor3Button != null)
            floor3Button.onClick.AddListener(() => SetFloor(3));

        if (startScanButton != null)
            startScanButton.onClick.AddListener(StartScanning);

        if (stopScanButton != null)
            stopScanButton.onClick.AddListener(StopScanning);

        if (saveBuildingButton != null)
            saveBuildingButton.onClick.AddListener(SaveBuilding);

        if (loadBuildingButton != null)
            loadBuildingButton.onClick.AddListener(LoadBuilding);
    }

    void SetFloor(int floor)
    {
        if (buildingScanner != null)
        {
            buildingScanner.SetCurrentFloor(floor);
            UpdateFloorDisplay();
        }
    }

    void UpdateFloorDisplay()
    {
        if (currentFloorText != null && buildingScanner != null)
        {
            int currentFloor = buildingScanner.GetCurrentFloor();
            currentFloorText.text = $"Floor {currentFloor}";
        }
    }

    void StartScanning()
    {
        if (buildingScanner != null)
        {
            buildingScanner.StartBuildingScanning();
            Debug.Log("Building scanning started from UI");
        }
    }

    void StopScanning()
    {
        if (buildingScanner != null)
        {
            buildingScanner.StopBuildingScanning();
            Debug.Log("Building scanning stopped from UI");
        }
    }

    void SaveBuilding()
    {
        if (buildingScanner != null)
        {
            buildingScanner.SaveBuildingData();
            Debug.Log("Building data saved from UI");
        }
    }

    void LoadBuilding()
    {
        if (buildingScanner != null)
        {
            buildingScanner.LoadBuildingData();
            Debug.Log("Building data loaded from UI");
        }
    }
}
