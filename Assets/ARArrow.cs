using UnityEngine;

public class ARArrow : MonoBehaviour
{
    [Header("Arrow Configuration")]
    [SerializeField]
    private float pulseSpeed = 2f;

    [SerializeField]
    private float minScale = 0.8f;

    [SerializeField]
    private float maxScale = 1.2f;

    [SerializeField]
    private Color arrowColor = Color.blue;

    [SerializeField]
    private MeshRenderer arrowRenderer;

    [Header("Animation")]
    [SerializeField]
    private bool enablePulsing = true;

    [SerializeField]
    private bool enableGlowing = true;

    private Vector3 baseScale;
    private Material arrowMaterial;

    [Header("Visual Feedback")]
    [SerializeField]
    private Color normalColor = Color.cyan;

    [SerializeField]
    private Color verticalColor = Color.magenta;

    private MaterialPropertyBlock _propBlock;

    void Start()
    {
        baseScale = transform.localScale;

        if (arrowRenderer == null)
        {
            Debug.LogError($"ARArrow: No Renderer found on {gameObject.name}");
        }

        // Create material instance for this arrow
        if (arrowRenderer != null)
        {
            arrowMaterial = arrowRenderer.material;
            if (arrowMaterial == null)
            {
                Debug.LogError($"ARArrow: No Material found on Renderer for {gameObject.name}");
            }
            else
            {
                arrowMaterial.color = arrowColor;
                Debug.Log($"ARArrow: Material color set to {arrowColor} for {gameObject.name}");
            }
        }
        else
        {
            Debug.LogError($"ARArrow: Renderer is null on Start for {gameObject.name}");
        }
    }

    void Update()
    {
        if (enablePulsing)
        {
            AnimatePulsing();
        }

        if (enableGlowing)
        {
            AnimateGlowing();
        }
    }

    // Debug helper to check arrow status
    public void DebugArrowStatus()
    {
        Debug.Log(
            $"ARArrow Debug: name={gameObject.name}, active={gameObject.activeSelf}, color={arrowColor}, material={(arrowMaterial != null ? arrowMaterial.name : "null")}"
        );
        // Added new line for Windows compatibility
    }

    void AnimatePulsing()
    {
        float pulse = Mathf.Lerp(minScale, maxScale, (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);
        transform.localScale = baseScale * pulse;
    }

    void AnimateGlowing()
    {
        if (arrowMaterial != null)
        {
            float glow = Mathf.Lerp(0.5f, 1f, (Mathf.Sin(Time.time * pulseSpeed * 1.5f) + 1f) / 2f);
            Color glowColor = arrowColor * glow;
            arrowMaterial.color = glowColor;
        }
    }

    public void SetDirection(Vector3 direction)
    {
        transform.rotation = Quaternion.LookRotation(direction);
        Debug.Log($"ARArrow: SetDirection called with {direction} for {gameObject.name}");
    }

    public void SetColor(Color color)
    {
        arrowColor = color;
        if (arrowMaterial != null)
        {
            arrowMaterial.color = color;
            Debug.Log($"ARArrow: SetColor applied {color} to material for {gameObject.name}");
        }
        else
        {
            Debug.LogWarning(
                $"ARArrow: SetColor called but arrowMaterial is null for {gameObject.name}\r\n"
            );
            // Added new line for Windows compatibility
        }
    }

    public void SetActive(bool active)
    {
        gameObject.SetActive(active);
        Debug.Log($"ARArrow: SetActive({active}) called for {gameObject.name}");
    }

    void Awake()
    {
        _propBlock = new MaterialPropertyBlock();
    }

    public void SetVertical(bool isUp, Color color)
    {
        arrowRenderer.GetPropertyBlock(_propBlock);
        _propBlock.SetColor("_Color", color);
        arrowRenderer.SetPropertyBlock(_propBlock);
    }
}
