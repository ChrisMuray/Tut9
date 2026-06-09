using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public struct OrbitTarget
{
    public Transform transform;
    [Tooltip("Starting orbit distance. 0 = derive from camera's initial position (first target) or carry over from previous.")]
    [Min(0f)] public float initialDistance;
}

/// <summary>
/// Orbit camera around a list of targets. Press Space to cycle through them.
/// Hold left mouse button and drag to orbit. Scroll to zoom.
/// Each target remembers its own orbit distance. Requires the Unity Input System package.
/// </summary>
public class OrbitCamera : MonoBehaviour
{
    [Header("Targets")]
    [Tooltip("Objects to orbit around. Press Space to cycle.")]
    public OrbitTarget[] targets;

    [Header("Orbit Settings")]
    [Tooltip("Horizontal orbit sensitivity (degrees per pixel).")]
    public float horizontalSensitivity = 0.3f;
    [Tooltip("Vertical orbit sensitivity (degrees per pixel).")]
    public float verticalSensitivity = 0.3f;

    [Header("Incline Limits (degrees)")]
    [Range(-89f, 89f)] public float minIncline = 5f;
    [Range(-89f, 89f)] public float maxIncline = 80f;

    [Header("Zoom")]
    public float zoomSensitivity = 2f;
    public float minDistance = 1f;
    public float maxDistance = 30f;

    [Header("Damping")]
    [Range(1f, 30f)] public float damping = 8f;

    // --- internal state ---
    private int _currentTargetIndex;
    private float[] _distancePerTarget;   // persisted distance for each target

    private float _yaw;
    private float _pitch;
    private float _distance;

    private float _targetYaw;
    private float _targetPitch;
    private float _targetDistance;

    private Vector3 _focusPoint;

    // -------------------------------------------------------------------------

    private void OnValidate()
    {
        if (minIncline > maxIncline) maxIncline = minIncline;
    }

    private void Start()
    {
        _currentTargetIndex = 0;

        // Initialise per-target distance array.
        int count = targets != null ? targets.Length : 0;
        _distancePerTarget = new float[count];

        // For target 0 derive the starting distance from the camera's world position.
        _focusPoint = GetFocusPoint();
        float derivedDistance = Mathf.Clamp(
            (transform.position - _focusPoint).magnitude, minDistance, maxDistance);

        for (int i = 0; i < count; i++)
        {
            _distancePerTarget[i] = targets[i].initialDistance > 0f
                ? Mathf.Clamp(targets[i].initialDistance, minDistance, maxDistance)
                : derivedDistance;
        }

        // Bootstrap orbit angles from the camera's current world pose.
        Vector3 offset = transform.position - _focusPoint;
        _distance = _targetDistance = count > 0 ? _distancePerTarget[0] : derivedDistance;

        _yaw = _targetYaw = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
        float horizontalDist = new Vector2(offset.x, offset.z).magnitude;
        _pitch = _targetPitch = Mathf.Clamp(
            Mathf.Atan2(offset.y, horizontalDist) * Mathf.Rad2Deg, minIncline, maxIncline);
    }

    private void Update()
    {
        if (CurrentTarget != null)
            _focusPoint = GetFocusPoint();

        HandleInput();
        SmoothApply();
    }

    // -------------------------------------------------------------------------
    //  Helpers
    // -------------------------------------------------------------------------

    private Transform CurrentTarget =>
        (targets != null && targets.Length > 0) ? targets[_currentTargetIndex].transform : null;

    // -------------------------------------------------------------------------
    //  Input
    // -------------------------------------------------------------------------

    private void HandleInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame && targets != null && targets.Length > 1)
        {
            // Save current distance for the outgoing target.
            _distancePerTarget[_currentTargetIndex] = _targetDistance;

            _currentTargetIndex = (_currentTargetIndex + 1) % targets.Length;
            _focusPoint = GetFocusPoint();

            // Restore the incoming target's remembered distance.
            _targetDistance = _distancePerTarget[_currentTargetIndex];
        }

        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.leftButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();
            _targetYaw += delta.x * horizontalSensitivity;
            _targetPitch -= delta.y * verticalSensitivity;
            _targetPitch = Mathf.Clamp(_targetPitch, minIncline, maxIncline);
        }

        float scroll = mouse.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) > 0.001f)
        {
            _targetDistance -= scroll / 120f * zoomSensitivity * _targetDistance;
            _targetDistance = Mathf.Clamp(_targetDistance, minDistance, maxDistance);
        }
    }

    // -------------------------------------------------------------------------
    //  Smooth apply
    // -------------------------------------------------------------------------

    private void SmoothApply()
    {
        float t = 1f - Mathf.Exp(-damping * Time.deltaTime);

        _yaw = Mathf.LerpAngle(_yaw, _targetYaw, t);
        _pitch = Mathf.Lerp(_pitch, _targetPitch, t);
        _distance = Mathf.Lerp(_distance, _targetDistance, t);

        float pitchRad = _pitch * Mathf.Deg2Rad;
        float yawRad = _yaw * Mathf.Deg2Rad;

        Vector3 dir = new(
            Mathf.Cos(pitchRad) * Mathf.Sin(yawRad),
            Mathf.Sin(pitchRad),
            Mathf.Cos(pitchRad) * Mathf.Cos(yawRad)
        );

        transform.position = _focusPoint + dir * _distance;
        transform.LookAt(_focusPoint, Vector3.up);
    }

    // -------------------------------------------------------------------------
    //  Focus point calculation
    // -------------------------------------------------------------------------

    private Vector3 GetFocusPoint()
    {
        Transform t = CurrentTarget;
        if (t == null) return Vector3.zero;

        Bounds? combined = null;

        foreach (var mr in t.GetComponentsInChildren<MeshRenderer>())
            combined = combined == null ? mr.bounds : Encapsulate(combined.Value, mr.bounds);

        foreach (var smr in t.GetComponentsInChildren<SkinnedMeshRenderer>())
            combined = combined == null ? smr.bounds : Encapsulate(combined.Value, smr.bounds);

        return combined.HasValue ? combined.Value.center : t.position;
    }

    private static Bounds Encapsulate(Bounds a, Bounds b) { a.Encapsulate(b); return a; }

    // -------------------------------------------------------------------------
    //  Gizmos
    // -------------------------------------------------------------------------

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Vector3 fp = Application.isPlaying ? _focusPoint : GetFocusPoint();
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(fp, 0.12f);
        Gizmos.DrawLine(fp, transform.position);
    }
#endif
}
