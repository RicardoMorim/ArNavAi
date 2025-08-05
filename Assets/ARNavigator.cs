using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.UI;
using WaypointNameSpace;

public class ARNavigator : MonoBehaviour
{
    [Header("Debug UI")]
    [SerializeField]
    private Text debugText;

    [SerializeField]
    private bool showDebugInfo = true;

    [Header("AR Arrow")]
    [SerializeField]
    private ARArrow arrowPrefab;

    [SerializeField]
    private float arrowDistance = 1.5f;

    [Header("Graph Reference")]
    [SerializeField]
    private WaypointGraphManager graphManager;

    [Header("Compass Settings")]
    [SerializeField]
    private float compassTimeout = 15f;

    [SerializeField]
    private float compassStabilityTime = 3f;

    // Navigation State
    private string currentWaypointId;
    private string destinationId;
    private bool isNavigating = false;
    private ARArrow activeArrow;

    // Compass State
    private bool compassInitialized = false;
    private bool compassWorking = false;
    private float compassInitStartTime;

    // Events
    public System.Action OnNavigationStarted;
    public System.Action OnNavigationStopped;
    public System.Action<bool> OnCompassStateChanged;

    // Properties
    public bool IsNavigating => isNavigating;
    public bool IsCompassWorking => compassWorking;
    public string CurrentWaypointId => currentWaypointId;
    public string DestinationId => destinationId;

    void Start()
    {
        if (graphManager == null)
            graphManager = FindFirstObjectByType<WaypointGraphManager>();

        StartCompassInitialization();
        LogDebug("ARNavigator started");
    }

    void Update()
    {
        UpdateCompassState();

        if (isNavigating && activeArrow != null)
        {
            UpdateArrowPosition();
        }
    }

    #region Compass Management

    void StartCompassInitialization()
    {
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            LogDebug("Requesting location permission...");
            Permission.RequestUserPermission(Permission.FineLocation);
            StartCoroutine(WaitForLocationPermission());
            return;
        }
#endif
        InitializeCompass();
    }

    System.Collections.IEnumerator WaitForLocationPermission()
    {
        yield return new WaitUntil(() =>
            Permission.HasUserAuthorizedPermission(Permission.FineLocation)
        );
        LogDebug("Location permission granted");
        InitializeCompass();
    }

    void InitializeCompass()
    {
        LogDebug("Initializing compass...");

        if (!Input.location.isEnabledByUser)
        {
            LogDebug("Location services disabled by user");
            SetCompassState(false);
            return;
        }

        Input.location.Start();
        Input.compass.enabled = true;
        compassInitStartTime = Time.time;
        compassInitialized = true;
    }

    void UpdateCompassState()
    {
        if (!compassInitialized)
            return;

        // Check for timeout
        if (!compassWorking && Time.time - compassInitStartTime > compassTimeout)
        {
            LogDebug("Compass initialization timeout");
            SetCompassState(false);
            return;
        }

        // Check if compass is working
        if (Input.compass.enabled && !Mathf.Approximately(Input.compass.trueHeading, 0f))
        {
            if (!compassWorking)
            {
                // Wait for stability before confirming it's working
                if (Time.time - compassInitStartTime > compassStabilityTime)
                {
                    LogDebug($"Compass working! True heading: {Input.compass.trueHeading:F1}°");
                    SetCompassState(true);
                }
            }
        }
    }

    void SetCompassState(bool working)
    {
        if (compassWorking != working)
        {
            compassWorking = working;
            LogDebug($"Compass state changed: {(working ? "Working" : "Not working")}");
            OnCompassStateChanged?.Invoke(working);
        }
    }

    #endregion

    #region Navigation Control

    public void SetCurrentWaypoint(string qrValue)
    {
        LogDebug($"SetCurrentWaypoint called with QR: {qrValue}");

        var node = graphManager.GetNodeByQRCode(qrValue);
        if (node == null)
        {
            LogDebug($"QR code not found: {qrValue}");
            return;
        }

        string previousWaypoint = currentWaypointId;
        currentWaypointId = node.id;
        LogDebug($"Current waypoint changed: {previousWaypoint} → {node.id} ({node.name})");

        // If we're navigating, update the arrow for the new current position
        if (isNavigating && !string.IsNullOrEmpty(destinationId))
        {
            LogDebug("Already navigating - updating arrow from new position");
            UpdateNavigationFromCurrentPosition();
        }
        else
        {
            LogDebug("Not currently navigating - waypoint set for future navigation");
        }
    }

    public void StartNavigation(string targetDestinationId)
    {
        LogDebug($"StartNavigation called with destination: {targetDestinationId}");

        if (string.IsNullOrEmpty(currentWaypointId))
        {
            LogDebug("Error: No current waypoint set");
            return;
        }

        if (currentWaypointId == targetDestinationId)
        {
            LogDebug("Already at destination");
            return;
        }

        destinationId = targetDestinationId;
        isNavigating = true;

        LogDebug($"Starting navigation: {currentWaypointId} → {destinationId}");

        UpdateNavigationFromCurrentPosition();
        OnNavigationStarted?.Invoke();
        LogDebug("Navigation started successfully");
    }

    public void StopNavigation()
    {
        LogDebug("Navigation stopped");

        isNavigating = false;
        destinationId = null;

        DestroyActiveArrow();
        OnNavigationStopped?.Invoke();
    }

    void UpdateNavigationFromCurrentPosition()
    {
        if (
            !isNavigating
            || string.IsNullOrEmpty(currentWaypointId)
            || string.IsNullOrEmpty(destinationId)
        )
            return;

        // Check if we've reached the destination
        if (currentWaypointId == destinationId)
        {
            LogDebug("Destination reached!");
            StopNavigation();
            return;
        }

        // Find the next waypoint in the path
        var nextConnection = GetNextConnectionToDestination();
        if (nextConnection == null)
        {
            LogDebug("No path to destination found");
            StopNavigation();
            return;
        }

        // Create or update arrow
        CreateOrUpdateArrow(nextConnection);
    }

    WaypointConnection GetNextConnectionToDestination()
    {
        var currentNode = graphManager.GetNodeById(currentWaypointId);
        if (currentNode == null)
            return null;

        // Simple approach: find direct connection to destination
        var directConnection = currentNode.GetConnectionTo(destinationId);
        if (directConnection != null)
        {
            LogDebug($"Direct connection found to {destinationId}");
            return directConnection;
        }

        // If no direct connection, find the first connection in a path to destination
        var path = FindPath(currentWaypointId, destinationId);
        if (path.Count > 1)
        {
            string nextWaypointId = path[1].id;
            var connection = currentNode.GetConnectionTo(nextWaypointId);
            LogDebug($"Next waypoint in path: {nextWaypointId}");
            return connection;
        }

        return null;
    }

    void CreateOrUpdateArrow(WaypointConnection connection)
    {
        LogDebug(
            $"CreateOrUpdateArrow called. Connection: {connection?.toWaypointId}, Angle: {connection?.angleFromNorth}"
        );

        // Check if prefab is assigned
        if (arrowPrefab == null)
        {
            LogDebug("ERROR: arrowPrefab is null! Cannot create arrow.");
            return;
        }

        // Create arrow if it doesn't exist
        if (activeArrow == null)
        {
            LogDebug("Creating new arrow...");
            activeArrow = Instantiate(arrowPrefab);

            if (activeArrow == null)
            {
                LogDebug("ERROR: Failed to instantiate arrow!");
                return;
            }

            activeArrow.SetActive(true);

            LogDebug($"Arrow created successfully. GameObject: {activeArrow.gameObject.name}");
        }
        else
        {
            LogDebug("Updating existing arrow");
        }

        // Position arrow in front of camera
        UpdateArrowPosition();
        LogDebug($"Arrow positioned at: {activeArrow.transform.position}");

        if (connection.IsVertical) // Handle Vertical Connections
        {
            bool isGoingUp = Mathf.Approximately(
                connection.angleFromNorth,
                WaypointGraphManager.UP_ANGLE
            );
            Color verticalColor = isGoingUp ? Color.green : Color.red;

            // --- CORRECTED: Set explicit world rotation for up/down ---
            // Assumes arrow's default 'forward' is Z+, and we want to align Z+ with World Y+ or Y-.
            if (isGoingUp)
            {
                // Rotate -90 degrees around the X-axis to make Z+ point towards World Y+
                activeArrow.transform.rotation = Quaternion.Euler(0f, 0f, -90f);
                LogDebug("Vertical arrow set to point UP (World Y+)");
            }
            else
            {
                // Rotate +90 degrees around the X-axis to make Z+ point towards World Y-
                activeArrow.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                LogDebug("Vertical arrow set to point DOWN (World Y-)");
            }
            // --- END OF CORRECTION ---

            // Apply color and set vertical state (optional, for consistency with ARArrow's internal logic if needed)
            // Calling SetVertical AFTER setting rotation ensures flags are set, color is applied,
            // but it shouldn't override the rotation we just set.
            activeArrow.SetVertical(isGoingUp, verticalColor);
            LogDebug($"Vertical arrow configured: {(isGoingUp ? "UP" : "DOWN")}");
        }
        else // Atualiza a lógica para conexões horizontais (CORRIGIDA)
        {
            LogDebug(
                $"Setting horizontal arrow for connection to {connection.toWaypointId} with angle {connection.angleFromNorth}°"
            );

            // 1. Calcular a direção absoluta do mundo com base no angleFromNorth fixo
            // Usa a função CORRIGIDA que calcula direção absoluta, não relativa.
            Vector3 targetWorldDirection = CalculateWorldDirection(connection.angleFromNorth);

            // 2. Aplicar a rotação AO TRANSFORM DA SETA para que ela aponte nessa direção absoluta.
            // Esta é a correção principal: aplicar a rotação calculada diretamente.
            // Usamos 'rotation' em vez de 'localRotation' porque estamos fornecendo uma direção em espaço mundial.
            // Vector3.up é usado como o vetor 'up' para evitar rotação de bancada (roll).
            if (
                Vector3.Angle(targetWorldDirection, Vector3.up) > 5f
                && Vector3.Angle(targetWorldDirection, Vector3.down) > 5f
            )
            {
                // Aplica a rotação imediatamente ao transform da seta.
                // Isso fará com que ela aponte para a direção correta no espaço mundial,
                // e como sua posição é atualizada em relação à câmera, ela apontará corretamente
                // para o destino real.
                activeArrow.transform.rotation = Quaternion.LookRotation(
                    targetWorldDirection,
                    Vector3.up
                );
                LogDebug(
                    $"Horizontal arrow rotated to point towards world direction: ({targetWorldDirection.x:F3}, {targetWorldDirection.y:F3}, {targetWorldDirection.z:F3})"
                );
            }
            else
            {
                // Caso improvável para conexões não verticais planas, mas adicionado para robustez.
                LogDebug(
                    "[CreateOrUpdateArrow] Unexpected: Calculated horizontal direction is nearly vertical. Skipping rotation update for horizontal arrow."
                );
                // Opcionalmente, esconder ou tratar de forma diferente
            }
        }

        activeArrow.SetActive(true);
        LogDebug(
            $"Arrow activated. Active in hierarchy: {activeArrow.gameObject.activeInHierarchy}"
        );
    }

    // Calculates the absolute world-space direction vector based on a compass bearing from True North.
    // targetBearing: The compass bearing (0-360 degrees, clockwise from North) to convert.
    // Returns: A normalized Vector3 representing the direction in world space (Y component is 0).
    Vector3 CalculateWorldDirection(float targetBearing)
    {
        // Esta função agora calcula a direção absoluta correta, independente da câmera/compass no momento do cálculo.
        // O compass é usado em outros lugares (como fallback de UI) mas não para corromper este cálculo.

        if (!compassWorking)
        {
            LogDebug(
                "Warning: Compass not working, but calculating absolute world direction based on targetBearing."
            );
            // Ainda calculamos a direção absoluta correta. O fato do compass não estar funcionando
            // não muda o fato de que o ângulo do ponto de destino é fixo.
        }

        // Garante que o ângulo esteja no intervalo padrão [0, 360)
        float normalizedAngle = ((targetBearing % 360f) + 360f) % 360f;

        // Converte o ângulo (graus) para radianos
        float angleRad = normalizedAngle * Mathf.Deg2Rad;

        // No sistema de coordenadas da Unity (X=Leste, Z=Norte):
        // - Cos(ângulo) dá a componente Z (Norte/Sul)
        // - Sin(ângulo) dá a componente X (Leste/Oeste)
        // Isso mapeia corretamente um azimute de bússola (sentido horário desde o Norte) para um vetor de direção.
        Vector3 direction = new Vector3(Mathf.Sin(angleRad), 0f, Mathf.Cos(angleRad)).normalized;

        LogDebug(
            $"[CalculateWorldDirection] Target Bearing: {targetBearing:F2}°, Normalized: {normalizedAngle:F2}°, "
                + $"Radians: {angleRad:F3}, World Direction Vector: ({direction.x:F3}, {direction.y:F3}, {direction.z:F3})"
        );

        return direction;
    }

    void UpdateArrowPosition()
    {
        if (activeArrow == null)
            return;

        Vector3 safePosition = CalculateSafePosition();
        activeArrow.transform.position = safePosition;
    }

    Vector3 CalculateSafePosition()
    {
        // Position arrow 1.5 meters in front of camera, slightly down (bottom of screen)
        Vector3 basePos = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.3f, arrowDistance));

        // Check for obstacles and adjust position if needed
        if (
            Physics.Raycast(
                Camera.main.transform.position,
                basePos - Camera.main.transform.position,
                out RaycastHit hit,
                arrowDistance + 0.5f
            )
        )
        {
            return hit.point + Vector3.up * 0.3f;
        }

        return basePos;
    }

    void DestroyActiveArrow()
    {
        if (activeArrow != null)
        {
            Destroy(activeArrow.gameObject);
            activeArrow = null;
            LogDebug("Arrow destroyed");
        }
    }

    #endregion

    #region Pathfinding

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
            var lastNode = path[path.Count - 1];

            if (lastNode.id == endId)
                return path;

            if (visited.Contains(lastNode.id))
                continue;

            visited.Add(lastNode.id);

            foreach (var connection in lastNode.connections)
            {
                if (!visited.Contains(connection.toWaypointId))
                {
                    var nextNode = graphManager.GetNodeById(connection.toWaypointId);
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

    #endregion

    #region Debug & Testing

    void LogDebug(string message)
    {
        if (!showDebugInfo)
            return;

        Debug.Log($"[ARNavigator] {message}");

        if (debugText != null)
        {
            string timestamp = System.DateTime.Now.ToString("HH:mm:ss");
            string newLine = $"[{timestamp}] {message}";

            // Keep only last 8 lines
            string[] lines = debugText.text.Split('\n');
            var recentLines = new List<string> { newLine };

            for (int i = 0; i < Mathf.Min(7, lines.Length); i++)
            {
                if (!string.IsNullOrEmpty(lines[i]))
                    recentLines.Add(lines[i]);
            }

            debugText.text = string.Join("\n", recentLines);
        }
    }

    public void TestCompassReading()
    {
        LogDebug("=== COMPASS TEST ===");
        LogDebug($"Enabled: {Input.compass.enabled}");
        LogDebug($"True heading: {Input.compass.trueHeading:F1}°");
        LogDebug($"Magnetic heading: {Input.compass.magneticHeading:F1}°");
        LogDebug($"Accuracy: {Input.compass.headingAccuracy:F1}°");
        LogDebug($"Location status: {Input.location.status}");
        LogDebug($"Compass working: {compassWorking}");
    }

    public void TestNavigation(string fromId, string toId)
    {
        LogDebug($"=== TEST NAVIGATION {fromId} → {toId} ===");
        currentWaypointId = fromId;
        StartNavigation(toId);
    }

    [ContextMenu("Debug Navigation State")]
    public void DebugNavigationState()
    {
        LogDebug("=== NAVIGATION DEBUG STATE ===");
        LogDebug($"Current waypoint: {currentWaypointId}");
        LogDebug($"Destination: {destinationId}");
        LogDebug($"Is navigating: {isNavigating}");
        LogDebug($"Arrow prefab assigned: {arrowPrefab != null}");
        LogDebug($"Active arrow exists: {activeArrow != null}");

        if (activeArrow != null)
        {
            LogDebug($"Arrow position: {activeArrow.transform.position}");
            LogDebug($"Arrow active: {activeArrow.gameObject.activeSelf}");
            LogDebug($"Arrow in hierarchy: {activeArrow.gameObject.activeInHierarchy}");
        }

        LogDebug($"Graph manager assigned: {graphManager != null}");
        if (graphManager != null)
        {
            LogDebug($"Total nodes in graph: {graphManager.nodes?.Count ?? 0}");
        }

        LogDebug($"Compass working: {compassWorking}");
        if (compassWorking)
        {
            LogDebug($"True heading: {Input.compass.trueHeading:F1}°");
        }
    }

    #endregion
}
