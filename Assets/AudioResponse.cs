using UnityEngine;

[System.Serializable]
public class TTSResponse
{
    public string CreationTime;
    public string OutputUri;
    public int RequestCharacters;
    public string TaskId;
    public string TaskStatus;
    public string TimestampsUri;
    public string VoiceId;

    // Property for backwards compatibility
    public string AudioUri => OutputUri;
}
