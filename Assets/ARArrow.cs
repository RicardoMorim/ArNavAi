using UnityEngine;
using UnityEngine.UI;

public class ARArrow : MonoBehaviour
{
    [Header("UI References")]
    public GameObject arrowObject;
    public Text debugText;

    [Header("Settings")]
    public float arrowHeightOffset = 1.5f;
    public float updateInterval = 0.1f;

    private Transform target;
    private Vector3 targetDirection = Vector3.zero;
    private bool isVertical = false;
    private bool isPointingUp = false;
    private Color arrowColor = Color.white;
    private float lastUpdateTime;
    private bool isCompassInitialized = false;

    void Start()
    {
        if (arrowObject == null)
        {
            arrowObject = gameObject;
        }
        gameObject.SetActive(false);

        // Rely on ARNavigator for compass initialization
        StartCoroutine(WaitForCompassInitialization());
    }

    System.Collections.IEnumerator WaitForCompassInitialization()
    {
        float timeout = Time.time + 30f; // 30 second timeout
        while (
            (!Input.compass.enabled || Mathf.Approximately(Input.compass.magneticHeading, 0f))
            && Time.time < timeout
        )
        {
            yield return new WaitForSeconds(1f);
        }
        isCompassInitialized = Time.time < timeout;
        Debug.Log(isCompassInitialized ? "Compass ready" : "Compass init timeout");
    }

    void Update()
    {
        if (!isCompassInitialized)
            return;

        if (Time.time - lastUpdateTime < updateInterval)
            return;

        lastUpdateTime = Time.time;

        if (target != null)
        {
            UpdateArrowDirection();
        }
        else if (targetDirection != Vector3.zero || isVertical)
        {
            UpdateArrowFromStoredState();
        }
    }

    // Method for showing/hiding the arrow
    public void SetActive(bool active)
    {
        gameObject.SetActive(active);
    }

    // Set target for navigation
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        targetDirection = Vector3.zero;
        isVertical = false;
        gameObject.SetActive(newTarget != null);
    }

    // Set direction for manual pointing
    public void SetDirection(Vector3 direction)
    {
        target = null;
        targetDirection = direction.normalized;
        isVertical = false;
        gameObject.SetActive(true);
    }

    // Set vertical pointing (with color parameter)
    public void SetVertical(bool pointingUp, Color color)
    {
        target = null;
        targetDirection = Vector3.zero;
        isVertical = true;
        isPointingUp = pointingUp;
        arrowColor = color;
        gameObject.SetActive(true);

        // Apply color if renderer exists
        if (arrowObject.TryGetComponent(out Renderer renderer))
        {
            renderer.material.color = color;
        }
    }

    private void UpdateArrowDirection()
    {
        if (target == null)
            return;

        Vector3 directionToTarget = target.position - transform.position;
        // Add vertical handling for stairs
        if (Mathf.Abs(directionToTarget.y) > 0.5f)
        {
            isVertical = true;
            isPointingUp = directionToTarget.y > 0;
            arrowColor = (isPointingUp) ? Color.green : Color.red;
        }
        else
        {
            isVertical = false;
        }

        UpdateArrowWithDirection(directionToTarget);
    }

    private void UpdateArrowFromStoredState()
    {
        if (isVertical)
        {
            PointVertically(isPointingUp);
        }
        else if (targetDirection != Vector3.zero)
        {
            UpdateArrowWithDirection(targetDirection);
        }
    }

    private void UpdateArrowWithDirection(Vector3 directionToTarget)
    {
        // Directly use the provided direction without compass calculations
        if (directionToTarget.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
        arrowObject.transform.rotation = Quaternion.Lerp(
            arrowObject.transform.rotation,
            targetRotation,
            Time.deltaTime * 5f
        );

        if (debugText != null)
        {
            debugText.text = $"Direction: {directionToTarget:F2}";
        }
    }

    private void PointVertically(bool pointingUp)
    {
        if (pointingUp)
        {
            arrowObject.transform.rotation = Quaternion.Euler(-90, 0, 0);
        }
        else
        {
            arrowObject.transform.rotation = Quaternion.Euler(90, 0, 0);
        }
    }

    public void OnDestroy()
    {
        if (Input.compass.enabled)
        {
            Input.compass.enabled = false;
        }
    }
}
