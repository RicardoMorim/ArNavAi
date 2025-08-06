using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.UI;
using WaypointNameSpace;

public class ARNavigator : MonoBehaviour
{
    [Header("Unreal Speech TTS")]
    [Tooltip("Your Unreal Speech API Key. KEEP THIS SECRET! Do not commit to version control.")]
    [SerializeField]
    private string unrealSpeechAPIKey = "";

    [SerializeField]
    private UnrealSpeechTTS ttsManager;

    private float lastTTSAnnouncementTime = 0f;

    [SerializeField]
    private float minTTSInterval = 1f; // segundos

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

    private Quaternion targetArrowRotation = Quaternion.identity; // A rotação que queremos alcançar

    [SerializeField]
    [Tooltip(
        "Velocidade de suavização da rotação da seta. Valores maiores = transições mais rápidas."
    )]
    private float rotationSmoothSpeed = 5.0f;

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

    private bool isTTSActive = false;

    // --- TTS Instruction Templates ---
    // Templates for the directional part of the instruction.
    // {0} will be replaced by the relative direction word (e.g., "slightly to your right")
    // Ensure templates end grammatically to connect with "towards [Destination Name]".
    private string[] _directionTemplates = new string[]
    {
        "Now, head {0} towards", // e.g., "Now, head slightly to your right towards"
        "In a moment, go {0} to reach", // e.g., "In a moment, go sharply left to reach"
        "You'll want to go {0} and proceed to", // e.g., "You'll want to go straight ahead and proceed to"
        "Next, take the path {0} leading to", // e.g., "Next, take the path behind you leading to"
        "Turn {0} and continue on to", // e.g., "Turn sharply right and continue on to"
        "Proceed {0} to get to", // e.g., "Proceed forward to get to"
    };

    // Templates for connecting the destination name to its description.
    // {0} will be replaced by the destination name.
    // {1} will be replaced by the description (if available).
    // Ensure templates correctly place the name and can handle the description.
    private string[] _descriptionTemplates = new string[]
    {
        "{0}, {1}.", // e.g., "Meeting Room, the one with the large window."
        "{0}. It's {1}.", // e.g., "Kitchen. It's the area near the elevators."
        "{0}, which is {1}.", // e.g., "Entrance Lobby, which is clearly marked."
        "{0} - {1}.", // e.g., "Conference Hall - look for the signs."
    };

    // Fallback template if no description is available.
    // {0} will be replaced by the destination name.
    private string _noDescriptionTemplate = "{0}."; // e.g., "Restrooms."

    void Start()
    {
        if (graphManager == null)
            graphManager = FindFirstObjectByType<WaypointGraphManager>();

        StartCompassInitialization();
        LogDebug("ARNavigator started");

        // Garantir que a referência ao TTSManager esteja correta
        if (ttsManager == null)
        {
            ttsManager = GetComponent<UnrealSpeechTTS>();
            if (ttsManager == null)
            {
                LogDebug("Warning: UnrealSpeechTTS component not found!");
            }
            else
            {
                // Inscrever-se nos eventos do TTS Manager
                ttsManager.OnClipReceived += OnTTSCompleted;
                ttsManager.OnError += OnTTSError;

                Debug.Log("[ARNavigator] Triggering AudioSource test...");
                ttsManager.TestAudioSource();
            }

            lastTTSAnnouncementTime = Time.time - minTTSInterval;
        }

        UpdateNavigationFromCurrentPosition();
        LogDebug("ARNavigator started");
    }

    private void OnTTSCompleted(AudioClip clip)
    {
        LogDebug($"TTS AudioClip received. Length: {clip?.length}s");
        isTTSActive = false; // Reset flag when TTS completes

        if (ttsManager?.audioSource != null && clip != null)
        {
            ttsManager.audioSource.PlayOneShot(clip);
            LogDebug($"PlayOneShot called. Volume: {ttsManager.audioSource.volume}");
        }
    }

    private void OnTTSError(string errorMsg)
    {
        LogDebug($"TTS Error: {errorMsg}");
        isTTSActive = false; // Reset flag on error too
    }

    void AnnounceWithTTS(string message)
    {
        if (ttsManager == null)
        {
            LogDebug("TTS Manager not available for announcement.");
            return;
        }

        if (isTTSActive)
        {
            LogDebug($"TTS announcement skipped (already playing): {message}");
            return;
        }

        if (Time.time - lastTTSAnnouncementTime < minTTSInterval)
        {
            LogDebug($"TTS announcement skipped (too soon): {message}");
            return; // Evita spam
        }

        LogDebug($"Sending TTS request: {message}");
        isTTSActive = true;
        ttsManager.Speak(message);
        lastTTSAnnouncementTime = Time.time;
    }

    void Update()
    {
        UpdateCompassState();

        if (isNavigating && activeArrow != null)
        {
            UpdateArrowPosition();
            SmoothArrowRotation();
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

    /// <summary>
    /// Interpola suavemente a rotação da seta ativa em direção à rotação alvo.
    /// </summary>
    void SmoothArrowRotation()
    {
        if (activeArrow == null)
            return;

        // Quaternion.Slerp realiza uma interpolação esférica suave entre duas rotações.
        // Time.deltaTime * rotationSmoothSpeed controla a velocidade da interpolação.
        // Um valor de 'factor' próximo de 0 muda lentamente, próximo de 1 muda rapidamente.
        float factor = Time.deltaTime * rotationSmoothSpeed;

        // Se o valor calculado for >= 1, aplicamos a rotação alvo diretamente para terminar a transição.
        if (factor >= 1.0f)
        {
            activeArrow.transform.rotation = targetArrowRotation;
        }
        else
        {
            activeArrow.transform.rotation = Quaternion.Slerp(
                activeArrow.transform.rotation,
                targetArrowRotation,
                factor
            );
        }
    }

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

    public void UpdateNavigationFromCurrentPosition()
    {
        if (
            !isNavigating
            || string.IsNullOrEmpty(currentWaypointId)
            || string.IsNullOrEmpty(destinationId)
        )
        {
            LogDebug(
                "ARNAVIGATOR UpdateNavigationFromCurrentPosition called but not navigating or missing waypoints"
            );
            return;
        }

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
        if (connection.IsVertical)
        {
            bool isGoingUp = Mathf.Approximately(
                connection.angleFromNorth,
                WaypointGraphManager.UP_ANGLE
            );
            Color verticalColor = isGoingUp ? Color.green : Color.red;

            // --- Definir a rotação alvo para apontar para cima ou para baixo ---
            // Usando Quaternion.LookRotation com o terceiro parâmetro, como você descobriu.
            // Vector3.forward como direção "forward" alvo (eixo Z+ do mundo)
            // Vector3.up ou Vector3.down como direção "up" do objeto (eixo Y+ ou Y- do objeto)
            if (isGoingUp)
            {
                // Rotaciona -90 graus em torno do eixo X para alinhar Z+ com Y+ (apontar para cima)
                targetArrowRotation = Quaternion.Euler(0f, 0f, -90f);
                LogDebug("Vertical arrow target rotation set to point UP (World Y+)");
            }
            else
            {
                // Rotaciona +90 graus em torno do eixo X para alinhar Z+ com Y- (apontar para baixo)
                targetArrowRotation = Quaternion.Euler(0f, 0f, 90f);
                LogDebug("Vertical arrow target rotation set to point DOWN (World Y-)");
            }
            // --- Fim da definição da rotação alvo ---

            activeArrow.SetVertical(isGoingUp, verticalColor);
            LogDebug($"Vertical arrow target rotation set: {(isGoingUp ? "UP" : "DOWN")}");
        }
        else // Atualiza a lógica para conexões horizontais (mantém a correção)
        {
            LogDebug(
                $"Setting horizontal arrow target rotation for connection to {connection.toWaypointId} with angle {connection.angleFromNorth}°"
            );

            // 1. Calcular a direção absoluta do mundo com base no angleFromNorth fixo
            Vector3 targetWorldDirection = CalculateWorldDirection(connection.angleFromNorth);

            if (
                Vector3.Angle(targetWorldDirection, Vector3.up) > 5f
                && Vector3.Angle(targetWorldDirection, Vector3.down) > 5f
            )
            {
                // 2. --- Definir a rotação alvo para apontar na direção horizontal calculada ---
                // Esta é a correção principal: definir a rotação alvo calculada.
                // Vector3.up é usado como o vetor 'up' padrão para evitar rotação de bancada (roll).
                targetArrowRotation = Quaternion.LookRotation(targetWorldDirection, Vector3.up);

                // --- TTS APRIMORADO: Anunciar destino dinamicamente com instrução variada ---
                // Obter o nó de destino para obter o nome e descrição
                var targetNode = graphManager.GetNodeById(connection.toWaypointId);
                string targetName = targetNode?.name ?? "destination";
                string targetDescription = targetNode?.description; // Obter a descrição

                // Gerar a instrução descritiva variada, incluindo a descrição se existir
                string dynamicInstruction = GenerateDirectionInstruction(
                    connection.angleFromNorth,
                    targetName,
                    targetDescription // Passar a descrição
                );

                if (Time.time - lastTTSAnnouncementTime >= minTTSInterval)
                {
                    // Anunciar usando TTS
                    AnnounceWithTTS(dynamicInstruction);
                }
                // --- FIM DO TTS APRIMORADO ---
                // --- Fim da definição da rotação alvo ---
                LogDebug(
                    $"Horizontal arrow target rotation set to point towards world direction: ({targetWorldDirection.x:F3}, {targetWorldDirection.y:F3}, {targetWorldDirection.z:F3})"
                );
            }
            else
            {
                // Caso improvável para conexões não verticais planas
                LogDebug(
                    "[CreateOrUpdateArrow] Unexpected: Calculated horizontal direction is nearly vertical. Keeping current target rotation."
                );
                // Não alteramos targetArrowRotation se o cálculo for inválido
            }
        }
        // --- Fim da modificação para suavização ---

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
    void OnDestroy()
    {
        if (ttsManager != null)
        {
            ttsManager.OnClipReceived -= OnTTSCompleted;
            ttsManager.OnError -= OnTTSError;
        }
    }

    string GenerateDirectionInstruction(
        float targetBearing,
        string destinationName,
        string destinationDescription = null
    )
    {
        string finalInstruction;

        if (!compassWorking)
        {
            // Se o compass não estiver funcionando, dá uma instrução genérica
            LogDebug("Compass not working, generating generic TTS instruction.");
            // Seleciona um template de descrição ou usa o fallback
            string descriptionPart = _noDescriptionTemplate; // Default if no description or compass
            if (!string.IsNullOrEmpty(destinationDescription))
            {
                // Usar um template simples para nome + descrição sem direção
                // Seleciona um template de descrição aleatório
                string descTemplate = _descriptionTemplates[
                    UnityEngine.Random.Range(0, _descriptionTemplates.Length)
                ];
                descriptionPart = string.Format(
                    descTemplate,
                    destinationName,
                    destinationDescription
                );
            }
            else
            {
                // Sem descrição e sem bússola, apenas o nome do destino
                descriptionPart = string.Format(_noDescriptionTemplate, destinationName);
            }
            // Instrução genérica simples seguida pela parte do nome/descrição
            finalInstruction = $"Please proceed towards {descriptionPart}";
        }
        else
        {
            // --- Calcular a direção relativa ---
            float currentHeading = Input.compass.trueHeading;
            float relativeAngle = targetBearing - currentHeading;
            // Normalizar para o intervalo [-180, 180]
            relativeAngle = (relativeAngle + 180f) % 360f - 180f;

            // --- Determinar a palavra de direção relativa ---
            string relativeDirectionWord;
            // Usar termos mais naturais em vez de ângulos absolutos
            if (relativeAngle >= -15f && relativeAngle <= 15f)
            {
                // Muito pequena diferença, considerar "em frente"
                // Escolher entre variações para frente
                string[] forwardOptions = { "straight ahead", "forward", "directly ahead" };
                relativeDirectionWord = forwardOptions[
                    UnityEngine.Random.Range(0, forwardOptions.Length)
                ];
            }
            else if (relativeAngle > 15f && relativeAngle <= 45f)
            {
                string[] forwardRightOptions =
                {
                    "slightly to your right",
                    "a bit right",
                    "just right of center",
                };
                relativeDirectionWord = forwardRightOptions[
                    UnityEngine.Random.Range(0, forwardRightOptions.Length)
                ];
            }
            else if (relativeAngle > 45f && relativeAngle <= 135f)
            {
                string[] rightOptions = { "sharply right", "to your right", "rightwards" };
                relativeDirectionWord = rightOptions[
                    UnityEngine.Random.Range(0, rightOptions.Length)
                ];
            }
            else if (relativeAngle > 135f && relativeAngle <= 165f)
            {
                string[] backRightOptions =
                {
                    "sharply back right",
                    "behind and to the right",
                    "back right",
                };
                relativeDirectionWord = backRightOptions[
                    UnityEngine.Random.Range(0, backRightOptions.Length)
                ];
            }
            else if (relativeAngle > 165f || relativeAngle <= -165f)
            {
                string[] backOptions =
                {
                    "behind you",
                    "back the way you came",
                    "turn around and go back",
                };
                relativeDirectionWord = backOptions[
                    UnityEngine.Random.Range(0, backOptions.Length)
                ];
            }
            else if (relativeAngle > -165f && relativeAngle <= -135f)
            {
                string[] backLeftOptions =
                {
                    "sharply back left",
                    "behind and to the left",
                    "back left",
                };
                relativeDirectionWord = backLeftOptions[
                    UnityEngine.Random.Range(0, backLeftOptions.Length)
                ];
            }
            else if (relativeAngle > -135f && relativeAngle <= -45f)
            {
                string[] leftOptions = { "sharply left", "to your left", "leftwards" };
                relativeDirectionWord = leftOptions[
                    UnityEngine.Random.Range(0, leftOptions.Length)
                ];
            }
            else // if (relativeAngle > -45f && relativeAngle < -15f)
            {
                string[] forwardLeftOptions =
                {
                    "slightly to your left",
                    "a bit left",
                    "just left of center",
                };
                relativeDirectionWord = forwardLeftOptions[
                    UnityEngine.Random.Range(0, forwardLeftOptions.Length)
                ];
            }

            // --- Construir a instrução final ---
            // 1. Selecionar um template de direção aleatório
            string directionTemplate = _directionTemplates[
                UnityEngine.Random.Range(0, _directionTemplates.Length)
            ];

            // 2. Formatar o template de direção com a palavra de direção
            string directionalPart = string.Format(directionTemplate, relativeDirectionWord);

            // 3. Preparar a parte do destino (nome + descrição opcional)
            string destinationPart;
            if (!string.IsNullOrEmpty(destinationDescription))
            {
                // Selecionar um template de descrição aleatório
                string descTemplate = _descriptionTemplates[
                    UnityEngine.Random.Range(0, _descriptionTemplates.Length)
                ];
                destinationPart = string.Format(
                    descTemplate,
                    destinationName,
                    destinationDescription
                );
            }
            else
            {
                // Usar o template fallback se não houver descrição
                destinationPart = string.Format(_noDescriptionTemplate, destinationName);
            }

            // 4. Combinar as partes
            finalInstruction = $"{directionalPart} {destinationPart}";
        }

        LogDebug($"[TTS] Generated instruction: {finalInstruction}");
        return finalInstruction;
    }
}
