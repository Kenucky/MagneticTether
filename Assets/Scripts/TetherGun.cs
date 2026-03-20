using UnityEngine;

public enum GunMode { Magnetic, Elastic }

public class TetherGun : MonoBehaviour
{
    [Header("Gun Modes")]
    public GunMode currentMode = GunMode.Magnetic;

    [Header("Magnetic Mode Settings")]
    public float magneticPullForce = 12f;
    public float magneticRestLength = 1.5f;
    public float magneticSpringStrength = 18f;

    [Header("Elastic Mode Settings")]
    public float elasticPullForce = 5f;
    public float elasticRestLength = 4f;
    public float elasticSpringStrength = 8f;

    [Header("General Settings")]
    public float tetherMaxLength = 14f;
    public LayerMask magneticLayer;

    [Header("References")]
    public LineRenderer tetherLine;
    public Transform firePoint; // child transform at gun tip

    // Runtime state
    private bool isTethered = false;
    private Vector2 anchorPoint;
    private GameObject anchoredObject;

    // --- Active settings (swapped based on mode) ---
    private float ActivePull     => currentMode == GunMode.Magnetic ? magneticPullForce     : elasticPullForce;
    private float ActiveRestLen  => currentMode == GunMode.Magnetic ? magneticRestLength     : elasticRestLength;
    private float ActiveSpring   => currentMode == GunMode.Magnetic ? magneticSpringStrength : elasticSpringStrength;

    public void HandleInput()
    {
        // Switch mode with right-click or Q key
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Q))
            SwitchMode();

        // Aim gun toward mouse
        AimGunAtMouse();

        // Fire / release tether
        if (Input.GetMouseButtonDown(0))
            TryFireTether();

        if (Input.GetMouseButtonUp(0))
            ReleaseTether();
    }

    void AimGunAtMouse()
    {
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;
        Vector2 dir = (mouseWorld - transform.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void TryFireTether()
    {
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;
        Vector2 dir = ((Vector2)mouseWorld - (Vector2)firePoint.position).normalized;

        RaycastHit2D hit = Physics2D.Raycast(
            firePoint.position, dir, tetherMaxLength, magneticLayer);

        if (hit.collider != null && hit.collider.GetComponent<MagneticSurface>() != null)
        {
            isTethered = true;
            anchorPoint = hit.point;
            anchoredObject = hit.collider.gameObject;
            tetherLine.enabled = true;
        }
    }

    public void ReleaseTether()
    {
        isTethered = false;
        anchoredObject = null;
        tetherLine.enabled = false;
    }

    public void ApplyTetherForces(Rigidbody2D rb)
    {
        if (!isTethered) return;

        // Update anchor if the surface moves
        if (anchoredObject != null)
            anchorPoint = anchoredObject.transform.TransformPoint(
                anchoredObject.transform.InverseTransformPoint(anchorPoint));

        Vector2 toAnchor = anchorPoint - (Vector2)transform.position;
        float distance = toAnchor.magnitude;
        Vector2 direction = toAnchor.normalized;

        // 1. Constant magnetic pull
        rb.AddForce(direction * ActivePull);

        // 2. Elastic / spring force — only when stretched beyond rest length
        float stretch = distance - ActiveRestLen;
        if (stretch > 0)
        {
            rb.AddForce(direction * stretch * ActiveSpring);
        }

        // Update the tether line renderer
        tetherLine.SetPosition(0, new Vector3(firePoint.position.x, firePoint.position.y, 0f));
        tetherLine.SetPosition(1, new Vector3(anchorPoint.x, anchorPoint.y, 0f));
    }

    public event System.Action<GunMode> OnModeChanged;
    void SwitchMode()
    {
        currentMode = currentMode == GunMode.Magnetic ? GunMode.Elastic : GunMode.Magnetic;
        if (isTethered) ReleaseTether();

        // Notify any listeners (the UI) that the mode changed
        OnModeChanged?.Invoke(currentMode);
    }
    public bool IsTethered => isTethered;
    public GunMode CurrentMode => currentMode;
}