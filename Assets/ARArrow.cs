using UnityEngine;

public class ARArrow : MonoBehaviour
{
    [Header("Arrow Configuration")]
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float minScale = 0.8f;
    [SerializeField] private float maxScale = 1.2f;
    [SerializeField] private Color arrowColor = Color.blue;
    
    [Header("Animation")]
    [SerializeField] private bool enablePulsing = true;
    [SerializeField] private bool enableGlowing = true;
    
    private Renderer arrowRenderer;
    private Vector3 baseScale;
    private Material arrowMaterial;
    
    void Start()
    {
        arrowRenderer = GetComponent<Renderer>();
        baseScale = transform.localScale;
        
        // Create material instance for this arrow
        if (arrowRenderer != null)
        {
            arrowMaterial = arrowRenderer.material;
            arrowMaterial.color = arrowColor;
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
    
    void AnimatePulsing()
    {
        float pulse = Mathf.Lerp(minScale, maxScale, 
            (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);
        transform.localScale = baseScale * pulse;
    }
    
    void AnimateGlowing()
    {
        if (arrowMaterial != null)
        {
            float glow = Mathf.Lerp(0.5f, 1f, 
                (Mathf.Sin(Time.time * pulseSpeed * 1.5f) + 1f) / 2f);
            Color glowColor = arrowColor * glow;
            arrowMaterial.color = glowColor;
        }
    }
    
    public void SetDirection(Vector3 direction)
    {
        transform.rotation = Quaternion.LookRotation(direction);
    }
    
    public void SetColor(Color color)
    {
        arrowColor = color;
        if (arrowMaterial != null)
        {
            arrowMaterial.color = color;
        }
    }
    
    public void SetActive(bool active)
    {
        gameObject.SetActive(active);
    }
}