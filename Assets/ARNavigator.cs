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
        Debug.Log($"[NAVIGATION TTS] AudioClip received. Length: {clip?.length}s");

        // Basic validation
        if (ttsManager?.audioSource == null)
        {
            Debug.LogError("[NAVIGATION TTS] AudioSource is null!");
            isTTSActive = false;
            return;
        }

        if (clip == null)
        {
            Debug.LogError("[NAVIGATION TTS] AudioClip is null!");
            isTTSActive = false;
            return;
        }

        // Simple auto-fixes (same as your test methods)
        if (ttsManager.audioSource.volume < 0.1f)
        {
            ttsManager.audioSource.volume = 0.8f;
        }

        if (ttsManager.audioSource.mute)
        {
            ttsManager.audioSource.mute = false;
        }

        // Simple playback - exactly like your working test methods
        Debug.Log("[NAVIGATION TTS] Playing audio clip...");
        ttsManager.audioSource.PlayOneShot(clip);

        // Reset TTS state after a reasonable delay
        StartCoroutine(ResetTTSStateAfterDelay(clip.length + 0.5f));
    }

    private System.Collections.IEnumerator ResetTTSStateAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        isTTSActive = false;
        Debug.Log("[NAVIGATION TTS] TTS state reset after playback completion");
    }

    private System.Collections.IEnumerator CheckNavigationPlaybackStatusWithTimeout()
    {
        yield return new WaitForSeconds(0.1f);

        bool isPlayingAfterStart = false;
        if (ttsManager?.audioSource != null)
        {
            isPlayingAfterStart = ttsManager.audioSource.isPlaying;
            Debug.Log($"[NAVIGATION TTS] Playback verification - isPlaying: {isPlayingAfterStart}");

            if (!isPlayingAfterStart)
            {
                Debug.LogWarning("[NAVIGATION TTS] Audio does not appear to be playing!");
            }
            else
            {
                Debug.Log("[NAVIGATION TTS] Audio playback confirmed!");
            }
        }

        // Wait a bit longer and then FORCE reset the TTS flag to prevent stuck state
        yield return new WaitForSeconds(3.0f); // Wait max 3 seconds

        if (isTTSActive)
        {
            Debug.LogWarning(
                "[NAVIGATION TTS] Force resetting isTTSActive flag after timeout to prevent stuck state"
            );
            isTTSActive = false;
        }

        // Double-check if audio is still "playing" but silent
        if (ttsManager?.audioSource != null && ttsManager.audioSource.isPlaying)
        {
            Debug.Log(
                $"[NAVIGATION TTS] Audio still playing after 3 seconds. Volume: {ttsManager.audioSource.volume}"
            );

            // If it's been playing for 3+ seconds but we suspect it's stuck, force stop it
            if (ttsManager.audioSource.clip != null && ttsManager.audioSource.clip.length < 2.0f)
            {
                Debug.LogWarning(
                    "[NAVIGATION TTS] Short clip still playing after 3 seconds - forcing stop to prevent stuck state"
                );
                ttsManager.audioSource.Stop();
            }
        }
    }

    private System.Collections.IEnumerator CheckNavigationPlaybackStatus()
    {
        yield return new WaitForSeconds(0.1f);

        if (ttsManager?.audioSource != null)
        {
            Debug.Log(
                $"[NAVIGATION TTS] Playback verification - isPlaying: {ttsManager.audioSource.isPlaying}"
            );
            if (!ttsManager.audioSource.isPlaying)
            {
                Debug.LogWarning("[NAVIGATION TTS] Audio does not appear to be playing!");
            }
            else
            {
                Debug.Log("[NAVIGATION TTS] Audio playback confirmed!");
            }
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
            return;
        }

        LogDebug($"Starting direct TTS request: {message}");
        StartCoroutine(DirectTTSRequest(message));
        lastTTSAnnouncementTime = Time.time;
    }

    private System.Collections.IEnumerator DirectTTSRequest(string text)
    {
        isTTSActive = true;

        // Build the JSON request (copied from your UnrealSpeechTTS.cs)
        string jsonData =
            $"{{\"Text\":\"{text}\",\"VoiceId\":\"{ttsManager.voiceId}\",\"OutputFormat\":\"uri\",\"Speed\":{ttsManager.speed.ToString(System.Globalization.CultureInfo.InvariantCulture)},\"Pitch\":{ttsManager.pitch.ToString(System.Globalization.CultureInfo.InvariantCulture)}}}";

        byte[] postData = System.Text.Encoding.UTF8.GetBytes(jsonData);

        // Make API request
        using (
            UnityEngine.Networking.UnityWebRequest request =
                new UnityEngine.Networking.UnityWebRequest(
                    "https://api.v8.unrealspeech.com/speech",
                    "POST"
                )
        )
        {
            request.uploadHandler = new UnityEngine.Networking.UploadHandlerRaw(postData);
            request.downloadHandler = new UnityEngine.Networking.DownloadHandlerBuffer();
            request.SetRequestHeader("Authorization", $"Bearer {ttsManager.apiKey}");
            request.SetRequestHeader("Content-Type", "application/json");

            LogDebug("Sending TTS API request...");
            yield return request.SendWebRequest();

            if (request.result != UnityEngine.Networking.UnityWebRequest.Result.Success)
            {
                LogDebug($"TTS API failed: {request.error}");
                isTTSActive = false;
                yield break;
            }

            // Parse response
            string response = request.downloadHandler.text;
            LogDebug("TTS API response received, parsing...");

            var ttsResponse = JsonUtility.FromJson<TTSResponse>(response);
            if (ttsResponse != null && !string.IsNullOrEmpty(ttsResponse.AudioUri))
            {
                LogDebug($"Got audio URI: {ttsResponse.AudioUri}");
                // Load and play audio directly
                yield return StartCoroutine(LoadAndPlayAudio(ttsResponse.AudioUri));
            }
            else
            {
                LogDebug("No audio URI in response");
            }
        }

        isTTSActive = false;
    }

    private System.Collections.IEnumerator LoadAndPlayAudio(string audioUri)
    {
        LogDebug($"Loading audio from: {audioUri}");

        using (
            var audioRequest = UnityEngine.Networking.UnityWebRequestMultimedia.GetAudioClip(
                audioUri,
                UnityEngine.AudioType.MPEG
            )
        )
        {
            yield return audioRequest.SendWebRequest();

            if (audioRequest.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
            {
                AudioClip clip = UnityEngine.Networking.DownloadHandlerAudioClip.GetContent(
                    audioRequest
                );
                if (clip != null && clip.length > 0)
                {
                    LogDebug($"Audio loaded successfully, playing... Length: {clip.length}s");

                    // Simple playback
                    if (ttsManager.audioSource.volume < 0.1f)
                        ttsManager.audioSource.volume = 0.8f;

                    ttsManager.audioSource.PlayOneShot(clip);

                    // Wait for audio to finish
                    yield return new WaitForSeconds(clip.length + 0.5f);
                    LogDebug("Audio playback completed");
                }
                else
                {
                    LogDebug("Failed to get valid audio clip");
                }
            }
            else
            {
                LogDebug($"Failed to load audio: {audioRequest.error}");
            }
        }
    }

    void Update()
    {
        UpdateCompassState();

        UpdateArrowPosition();
        SmoothArrowRotation();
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

    // Modify the StartNavigation method to allow starting without current waypoint
    public void StartNavigation(string targetDestinationId)
    {
        LogDebug($"StartNavigation called with destination: {targetDestinationId}");

        destinationId = targetDestinationId;
        isNavigating = true;

        // If we don't have a current waypoint yet, wait for QR scan
        if (string.IsNullOrEmpty(currentWaypointId))
        {
            LogDebug("Navigation started - waiting for QR scan to determine current position");
            OnNavigationStarted?.Invoke();
            return;
        }

        if (currentWaypointId == targetDestinationId)
        {
            LogDebug("Already at destination");
            StopNavigation();
            return;
        }

        LogDebug($"Starting navigation: {currentWaypointId} → {destinationId}");
        UpdateNavigationFromCurrentPosition();
        OnNavigationStarted?.Invoke();
        LogDebug("Navigation started successfully");
    }

    // Modify SetCurrentWaypoint to trigger navigation if already started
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

        // If navigation is active but was waiting for position, start it now
        if (isNavigating && !string.IsNullOrEmpty(destinationId))
        {
            if (currentWaypointId == destinationId)
            {
                LogDebug("Already at destination!");
                StopNavigation();
                return;
            }

            LogDebug("Position set - starting navigation with arrow");
            UpdateNavigationFromCurrentPosition();
        }
        else
        {
            LogDebug("Position set for future navigation");
        }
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
        LogDebug($"UpdateNavigationFromCurrentPosition called");
        LogDebug($"isNavigating: {isNavigating}");
        LogDebug($"currentWaypointId: {currentWaypointId}");
        LogDebug($"destinationId: {destinationId}");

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
        LogDebug("Finding next connection to destination...");
        var nextConnection = GetNextConnectionToDestination();
        if (nextConnection == null)
        {
            LogDebug("No path to destination found");
            StopNavigation();
            return;
        }

        LogDebug($"Next connection found: {nextConnection.toWaypointId}");

        // Create or update arrow
        LogDebug("About to create/update arrow...");
        CreateOrUpdateArrow(nextConnection);
        LogDebug("Arrow creation/update completed");
    }

    WaypointConnection GetNextConnectionToDestination()
    {
        LogDebug(
            $"GetNextConnectionToDestination: current={currentWaypointId}, destination={destinationId}"
        );

        var currentNode = graphManager.GetNodeById(currentWaypointId);
        if (currentNode == null)
        {
            LogDebug($"Current node not found: {currentWaypointId}");
            return null;
        }

        LogDebug($"Current node found: {currentNode.name}");

        // Simple approach: find direct connection to destination
        var directConnection = currentNode.GetConnectionTo(destinationId);
        if (directConnection != null)
        {
            LogDebug($"Direct connection found to {destinationId}");
            return directConnection;
        }

        LogDebug("No direct connection, finding path...");

        // If no direct connection, find the first connection in a path to destination
        var path = FindPath(currentWaypointId, destinationId);
        LogDebug($"Path found with {path.Count} nodes");

        if (path.Count > 1)
        {
            string nextWaypointId = path[1].id;
            var connection = currentNode.GetConnectionTo(nextWaypointId);
            LogDebug($"Next waypoint in path: {nextWaypointId}");

            if (connection != null)
            {
                LogDebug($"Connection to next waypoint found: angle={connection.angleFromNorth}");
            }
            else
            {
                LogDebug($"ERROR: No connection found to next waypoint {nextWaypointId}");
            }

            return connection;
        }

        LogDebug("No valid path found");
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

        // --- TTS APRIMORADO: Anunciar destino dinamicamente com instrução variada ---
        // Obter o nó de destino para obter o nome e descrição
        var targetNode = graphManager.GetNodeById(connection.toWaypointId);
        string targetName = targetNode?.name ?? "destination";
        string targetDescription = targetNode?.description; // Obter a descrição

        // Gerar a instrução descritiva variada, incluindo a descrição se existir
        string dynamicInstruction = GenerateEnhancedInstruction(connection);

        if (Time.time - lastTTSAnnouncementTime >= minTTSInterval)
        {
            // Anunciar usando TTS
            AnnounceWithTTS(dynamicInstruction);
        }
        // --- FIM DO TTS APRIMORADO ---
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

    string GenerateEnhancedInstruction(WaypointConnection connection)
    {
        var targetNode = graphManager.GetNodeById(connection.toWaypointId);
        if (targetNode == null)
            return "Continue ahead";

        // 1. Get direction word
        string directionKey = GetDirectionKey(connection.angleFromNorth);
        string[] directionOptions = TTSInstructionTemplates.DirectionVariations[directionKey];
        string selectedDirection = directionOptions[
            UnityEngine.Random.Range(0, directionOptions.Length)
        ];

        // 2. Select random templates
        string movementTemplate = TTSInstructionTemplates.MovementTemplates[
            UnityEngine.Random.Range(0, TTSInstructionTemplates.MovementTemplates.Length)
        ];

        string connectorPhrase = TTSInstructionTemplates.ConnectorPhrases[
            UnityEngine.Random.Range(0, TTSInstructionTemplates.ConnectorPhrases.Length)
        ];

        string destinationTemplate = TTSInstructionTemplates.DestinationTemplates[
            UnityEngine.Random.Range(0, TTSInstructionTemplates.DestinationTemplates.Length)
        ];

        // 3. Build the instruction parts
        string movementPart;
        if (connection.IsVertical)
        {
            // For vertical movement, don't use connection description in movement part
            movementPart = string.Format(movementTemplate, selectedDirection, "");
        }
        else
        {
            // For horizontal movement, include the connection description
            string connectionDesc = !string.IsNullOrEmpty(connection.description)
                ? connection.description
                : "";
            movementPart = string.Format(movementTemplate, selectedDirection, connectionDesc);
        }

        string destinationPart = string.Format(
            destinationTemplate,
            targetNode.name,
            targetNode.description
        );

        // 4. Combine everything
        string fullInstruction = $"{movementPart.Trim()} {connectorPhrase} {destinationPart}";

        // Clean up any double spaces
        fullInstruction = System
            .Text.RegularExpressions.Regex.Replace(fullInstruction, @"\s+", " ")
            .Trim();

        LogDebug($"[Enhanced TTS] Generated: {fullInstruction}");
        return fullInstruction;
    }

    string GetDirectionKey(float angleFromNorth)
    {
        if (Mathf.Approximately(angleFromNorth, WaypointGraphManager.UP_ANGLE))
            return "up";
        if (Mathf.Approximately(angleFromNorth, WaypointGraphManager.DOWN_ANGLE))
            return "down";

        if (!compassWorking)
        {
            return "straight"; // Fallback when compass isn't working
        }

        // Calculate relative angle from current heading
        float currentHeading = Input.compass.trueHeading;
        float relativeAngle = angleFromNorth - currentHeading;

        // Normalize to [-180, 180]
        relativeAngle = (relativeAngle + 180f) % 360f - 180f;

        // Map to direction keys
        if (relativeAngle >= -15f && relativeAngle <= 15f)
            return "straight";
        else if (relativeAngle > 15f && relativeAngle <= 45f)
            return "slight_right";
        else if (relativeAngle > 45f && relativeAngle <= 135f)
            return "right";
        else if (relativeAngle > 135f && relativeAngle <= 165f)
            return "back_right";
        else if (relativeAngle > 165f || relativeAngle <= -165f)
            return "back";
        else if (relativeAngle > -165f && relativeAngle <= -135f)
            return "back_left";
        else if (relativeAngle > -135f && relativeAngle <= -45f)
            return "left";
        else
            return "slight_left"; // -45f to -15f
    }

    // Test TTS with a simple phrase
    public void TestTTS()
    {
        Debug.Log("[ARNavigator] Testing TTS...");

        // Set up event handlers temporarily
        var originalOnClipReceived = ttsManager.OnClipReceived;
        var originalOnError = ttsManager.OnError;

        ttsManager.OnClipReceived = (clip) =>
        {
            Debug.Log("[ARNavigator] TTS test clip received, playing...");
            ttsManager.audioSource.PlayOneShot(clip);
            LogDebug($"TTS test PlayOneShot called. Volume: {ttsManager.audioSource.volume}");
            // Restore original handlers
            ttsManager.OnClipReceived = originalOnClipReceived;
            ttsManager.OnError = originalOnError;
        };

        ttsManager.OnError = (error) =>
        {
            Debug.LogError($"[ARNavigator] TTS test failed: {error}");
            // Restore original handlers
            ttsManager.OnClipReceived = originalOnClipReceived;
            ttsManager.OnError = originalOnError;
        };

        ttsManager.Speak("Testing text to speech audio playback");
    }

    // Direct S3 URL test
    public void TestS3Audio()
    {
        Debug.Log("[ARNavigator] Testing direct S3 audio loading...");
        string testS3Url =
            "https://unreal-expire-in-90-days.s3-us-west-2.amazonaws.com/62d8bdbc-93f5-4810-a486-e5a79c891375-0.mp3";
        ttsManager.TestDirectAudioLoad(
            testS3Url,
            (clip) =>
            {
                Debug.Log("[ARNavigator] S3 test clip received, playing...");
                ttsManager.audioSource.PlayOneShot(clip);
                LogDebug($"S3 test PlayOneShot called. Volume: {ttsManager.audioSource.volume}");
            },
            (error) =>
            {
                Debug.LogError($"[ARNavigator] S3 test failed: {error}");
            }
        );
    }

    // Add this method to ARNavigator for manual recovery
    public void ForceResetTTSState()
    {
        Debug.Log("[ARNavigator] Force resetting TTS state...");
        isTTSActive = false;

        if (ttsManager?.audioSource != null)
        {
            ttsManager.audioSource.Stop();
            Debug.Log("[ARNavigator] AudioSource stopped and TTS state reset");
        }
    }
}
