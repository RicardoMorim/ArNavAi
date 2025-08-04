using UnityEngine;
using UnityEngine.Android;

public class PermissionHandler : MonoBehaviour
{
    void OnApplicationFocus(bool focus)
    {
        if (!focus)
            return;

#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
        {
            Debug.LogError("Camera permission denied");
        }
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Debug.LogError("Location permission denied");
        }
#endif
    }
}
