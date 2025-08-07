using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking; // Necessário para fazer requisições HTTP

public class UnrealSpeechTTS : MonoBehaviour
{
    [Header("API Settings")]
    [SerializeField]
    public string apiKey = "";

    [SerializeField]
    private string endpointUrl = "https://api.v8.unrealspeech.com/speech"; // Endpoint /speech para áudio completo

    [Header("Voice Settings")]
    [SerializeField]
    public string voiceId = "Sierra";

    [SerializeField]
    public float speed = 0f;

    [SerializeField]
    public float pitch = 0f;

    public System.Action<AudioClip> OnClipReceived; // Evento disparado quando o áudio é carregado
    public System.Action<string> OnError; // Evento para erros

    [SerializeField]
    public AudioSource audioSource; // Referência para tocar o áudio

    void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>(); // Certifica-se de que há um AudioSource no mesmo GameObject
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    /// <summary>
    /// Gera fala a partir de texto usando a Unreal Speech API.
    /// </summary>
    /// <param name="text">O texto a ser sintetizado.</param>
    public void Speak(string text)
    {
        if (string.IsNullOrEmpty(apiKey))
        {
            Debug.LogError("[UnrealSpeechTTS] API Key is not set!");
            OnError?.Invoke("API Key is not set.");
            return;
        }

        StartCoroutine(SynthesizeSpeech(text));
    }

    private IEnumerator SynthesizeSpeech(string text)
    {
        // 1. Preparar os dados da requisição - Construir o JSON manualmente para garantir o formato
        // Isso evita problemas potenciais com JsonUtility.ToJson em objetos anonimos.
        // Formato esperado pela API: {"Text": "...", "VoiceId": "...", "OutputFormat": "uri", "Speed": 0.0, "Pitch": 0.0}
        // Nota: Usamos System.Globalization.CultureInfo.InvariantCulture para garantir que os floats sejam serializados com '.' como separador decimal, independentemente das configuracoes regionais do dispositivo.
        string jsonData =
            $"{{\"Text\":\"{text}\",\"VoiceId\":\"{voiceId}\",\"OutputFormat\":\"uri\",\"Speed\":{speed.ToString(System.Globalization.CultureInfo.InvariantCulture)},\"Pitch\":{pitch.ToString(System.Globalization.CultureInfo.InvariantCulture)}}}";

        // Adicione este log para depuracao - Certifique-se de que esta linha esta exatamente como esta
        Debug.Log($"[UnrealSpeechTTS] Sending TTS request. JSON Payload being sent: {jsonData}");

        byte[] postData = System.Text.Encoding.UTF8.GetBytes(jsonData);

        // 2. Criar a requisição UnityWebRequest
        // Certifique-se de que endpointUrl nao tem espacos extras. Use Trim() para garantir.
        using (UnityWebRequest request = new UnityWebRequest(endpointUrl.Trim(), "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(postData);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Authorization", $"Bearer {apiKey}");
            request.SetRequestHeader("Content-Type", "application/json");

            Debug.Log($"[UnrealSpeechTTS] Sending TTS request for text: {text}");

            // 3. Enviar a requisição
            // --- CORREÇÃO CS1626: yield return fora do bloco try-catch ---
            yield return request.SendWebRequest();
            // --- FIM DA CORREÇÃO ---

            // 4. Processar a resposta
            // --- CORREÇÃO CS1626: Verificação de erro e parsing movidos para fora do yield ---
            // Verificar sucesso da requisição ANTES de tentar parsear
            if (request.result != UnityWebRequest.Result.Success)
            {
                string errorMsg =
                    $"[UnrealSpeechTTS] API Request failed: {request.error} - {request.downloadHandler?.text}";
                Debug.LogError(errorMsg);
                OnError?.Invoke(errorMsg);
                yield break; // Encerra a coroutine se houve erro na requisição
            }

            string jsonResponse = request.downloadHandler.text;
            Debug.Log(
                $"[UnrealSpeechTTS] API Response received (Headers: {string.Join(", ", request.GetResponseHeaders()?.Keys ?? System.Linq.Enumerable.Empty<string>())}). Body snippet: {jsonResponse.Substring(0, Mathf.Min(200, jsonResponse.Length))}..."
            );

            // Variável para armazenar o resultado do parsing
            TTSResponse parsedResponse = null;
            bool parsingFailed = false; // Flag para indicar falha no parsing

            // Agora podemos usar try/catch para o parsing, sem yield return dentro
            try
            {
                Debug.Log($"[UnrealSpeechTTS] Parsing JSON response: {jsonResponse}");
                // 5. Parsear o JSON da resposta
                parsedResponse = JsonUtility.FromJson<TTSResponse>(jsonResponse);

                if (parsedResponse == null || string.IsNullOrEmpty(parsedResponse.AudioUri))
                {
                    // Tratar como erro de parsing/URI ausente dentro do catch para simplificar
                    throw new System.Exception(
                        "AudioUri not found or response invalid after parsing."
                    );
                }
                // Se chegou aqui, parsing foi bem-sucedido e AudioUri existe.
                Debug.Log(
                    $"[UnrealSpeechTTS] Audio URI parsed successfully: {parsedResponse.AudioUri}"
                );
            }
            catch (System.Exception e)
            {
                parsingFailed = true; // Marcar que houve falha
                string errorMsg = $"[UnrealSpeechTTS] Error parsing JSON response: {e.Message}";
                Debug.LogError(errorMsg);
                OnError?.Invoke(errorMsg);
                // Não usamos yield aqui dentro do catch
            }

            // --- FIM DA CORREÇÃO CS1626: Agora, fora do bloco try-catch, podemos chamar o LoadAudioClip ---
            // Verificar se o parsing foi bem-sucedido antes de carregar o áudio
            if (
                !parsingFailed
                && parsedResponse != null
                && !string.IsNullOrEmpty(parsedResponse.AudioUri)
            )
            {
                Debug.Log(
                    $"[UnrealSpeechTTS] Starting to load AudioClip from URI: {parsedResponse.AudioUri}"
                );
                // 6. Carregar o AudioClip a partir do URI
                // Esta chamada yield return está FORA do bloco try-catch, respeitando a regra CS1626
                yield return StartCoroutine(LoadAudioClip(parsedResponse.AudioUri));
            }
            // --- FIM DA CORREÇÃO ---
        }
    }

    private IEnumerator LoadAudioClip(string audioUri)
    {
        // Verificação básica de URI
        if (string.IsNullOrEmpty(audioUri))
        {
            string errorMsg = "[UnrealSpeechTTS] Provided audioUri is null or empty.";
            Debug.LogError(errorMsg);
            OnError?.Invoke(errorMsg);
            yield break;
        }

        Debug.Log($"[UnrealSpeechTTS] Starting to load audio from: {audioUri}");

        // Try different audio types in case MPEG doesn't work
        AudioType[] audioTypesToTry = { AudioType.MPEG, AudioType.WAV, AudioType.OGGVORBIS };

        for (int i = 0; i < audioTypesToTry.Length; i++)
        {
            AudioType currentType = audioTypesToTry[i];
            Debug.Log($"[UnrealSpeechTTS] Attempting to load with AudioType: {currentType}");

            using (
                UnityWebRequest audioRequest = UnityWebRequestMultimedia.GetAudioClip(
                    audioUri,
                    currentType
                )
            )
            {
                // Add headers that might be required for S3
                audioRequest.SetRequestHeader("User-Agent", "Unity");

                Debug.Log($"[UnrealSpeechTTS] Sending request to: {audioUri}");
                yield return audioRequest.SendWebRequest();

                Debug.Log($"[UnrealSpeechTTS] Request completed. Result: {audioRequest.result}");
                Debug.Log($"[UnrealSpeechTTS] Response code: {audioRequest.responseCode}");

                if (audioRequest.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log(
                        $"[UnrealSpeechTTS] Request successful, attempting to get AudioClip..."
                    );

                    AudioClip clip = DownloadHandlerAudioClip.GetContent(audioRequest);
                    if (clip != null && clip.length > 0)
                    {
                        Debug.Log(
                            $"[UnrealSpeechTTS] AudioClip loaded successfully! Length: {clip.length}s, Frequency: {clip.frequency}, Channels: {clip.channels}"
                        );
                        OnClipReceived?.Invoke(clip);
                        yield break; // Success, exit the loop
                    }
                    else
                    {
                        Debug.LogWarning(
                            $"[UnrealSpeechTTS] AudioClip is null or empty with {currentType}. Clip: {clip}, Length: {clip?.length}"
                        );
                    }
                }
                else
                {
                    Debug.LogWarning(
                        $"[UnrealSpeechTTS] Request failed with {currentType}: {audioRequest.error}"
                    );
                    Debug.LogWarning(
                        $"[UnrealSpeechTTS] Response: {audioRequest.downloadHandler?.text}"
                    );
                }
            }
        }

        // If we get here, all audio types failed
        string finalErrorMsg =
            "[UnrealSpeechTTS] Failed to load audio clip with all attempted audio types.";
        Debug.LogError(finalErrorMsg);
        OnError?.Invoke(finalErrorMsg);
    }

    /// <summary>
    /// Reproduz um AudioClip diretamente.
    /// </summary>
    /// <param name="clip">O AudioClip a ser reproduzido.</param>
    public void PlayClip(AudioClip clip)
    {
        if (audioSource == null)
        {
            Debug.LogError("[UnrealSpeechTTS] AudioSource is null!");
            return;
        }

        if (clip == null)
        {
            Debug.LogError("[UnrealSpeechTTS] AudioClip is null!");
            return;
        }

        Debug.Log(
            $"[UnrealSpeechTTS] Playing AudioClip. Length: {clip.length}s, Frequency: {clip.frequency}, Channels: {clip.channels}"
        );
        Debug.Log(
            $"[UnrealSpeechTTS] AudioSource volume: {audioSource.volume}, enabled: {audioSource.enabled}"
        );

        audioSource.PlayOneShot(clip);

        // Verify it's actually playing
        Debug.Log($"[UnrealSpeechTTS] AudioSource.isPlaying: {audioSource.isPlaying}");
    }

    public void TestAudioSource()
    {
        if (audioSource != null)
        {
            Debug.Log("[UnrealSpeechTTS] Testing AudioSource.Play() with no clip assigned.");
            // This will attempt to play the (empty) assigned clip (if any) or just test the source.
            // It should at least not error.
            audioSource.Play();
            // Stop it immediately to avoid confusion if somehow a default sound plays.
            // audioSource.Stop();

            // More importantly, let's try to generate a very short beep using PlayOneShot and a temporary clip.
            Debug.Log("[UnrealSpeechTTS] Testing AudioSource.PlayOneShot() with a generated beep.");
            try
            {
                // Create a very short, simple AudioClip (a beep)
                // Note: AudioClip.Create with a dummy method might not work for PlayOneShot.
                // Let's try a different approach or a simple check.

                // Just check if the audioSource is considered valid for playing
                if (audioSource.isActiveAndEnabled)
                {
                    Debug.Log(
                        "[UnrealSpeechTTS] AudioSource is active and enabled. Calling PlayOneShot with null (should log warning)."
                    );
                    // This should ideally log a warning, confirming the method is called.
                    audioSource.PlayOneShot(null); // This will log a warning, but confirms the call path.
                }
                else
                {
                    Debug.LogWarning("[UnrealSpeechTTS] AudioSource is NOT active or enabled!");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[UnrealSpeechTTS] Exception during AudioSource test: {e.Message}");
            }
        }
        else
        {
            Debug.LogError(
                "[UnrealSpeechTTS] Cannot test AudioSource: audioSource reference is null."
            );
        }
    }

    public void TestDirectAudioLoad(
        string audioUri,
        System.Action<AudioClip> onSuccess,
        System.Action<string> onError
    )
    {
        Debug.Log($"[UnrealSpeechTTS] Testing direct audio load from: {audioUri}");

        // Set up temporary event handlers
        var originalOnClipReceived = OnClipReceived;
        var originalOnError = OnError;

        OnClipReceived = onSuccess;
        OnError = onError;

        // Start loading
        StartCoroutine(LoadAudioClip(audioUri));

        // Note: We don't restore the original handlers here because the coroutine is async
        // In a production system, you might want to handle this differently
    }
    
}
