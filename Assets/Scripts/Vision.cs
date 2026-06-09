using System.Collections.Generic;
using UnityEngine;


public class Vision : MonoBehaviour
{
    [SerializeField] private Transform eyes;
    [SerializeField] private float radius;
    [SerializeField] private float halfAngle;
    [SerializeField] private float checkInterval;
    [SerializeField] private string[] searchTags;
    public List<GameObject> seenTargets = new();

    private HashSet<string> hashedSearchTags;

    private Collider[] overlapResults = new Collider[20];
    private RaycastHit[] hitResults = new RaycastHit[5];

    public GameObject GetClosestVisibleWithTag(string tag)
    {
        GameObject closest = null;
        float closestDistanceSqr = Mathf.Infinity;
        Vector3 currentPosition = eyes.position;

        for (int i = 0; i < seenTargets.Count; i++)
        {
            GameObject target = seenTargets[i];
            if (target == null || target == gameObject || !target.CompareTag(tag)) continue;

            float dSqrToTarget = (target.transform.position - currentPosition).sqrMagnitude;
            if (dSqrToTarget < closestDistanceSqr)
            {
                closestDistanceSqr = dSqrToTarget;
                closest = target;
            }
        }
        return closest;
    }

    public Vector3 GetEyesOffset() => eyes.localPosition;

    private void Start()
    {
        hashedSearchTags = new(searchTags);
        InvokeRepeating(nameof(CheckVision), 0, checkInterval);
    }

    private void CheckVision()
    {
        seenTargets.Clear();

        System.Array.Clear(overlapResults, 0, overlapResults.Length);
        int colliderCount = Physics.OverlapSphereNonAlloc(eyes.position, radius, overlapResults);
        for (int i = 0; i < colliderCount; i++)
        {
            Collider col = overlapResults[i];
            if (col == null || col.gameObject == gameObject) continue;

            if (!hashedSearchTags.Contains(col.tag)) continue;

            // field of view check
            Vector3 targetPos = col.transform.position;
            Vector3 directionToTarget = targetPos - eyes.position;
            Vector3 lookDir = directionToTarget.normalized;
            if (Vector3.Angle(lookDir, eyes.forward) > halfAngle) continue;

            // line of sight check
            float distanceToTarget = directionToTarget.magnitude;
            System.Array.Clear(hitResults, 0, hitResults.Length);
            int hitCount = Physics.RaycastNonAlloc(eyes.position, lookDir, hitResults, distanceToTarget);

            // sort raycast results
            GameObject closestHitObject = null;
            float closestHitDistance = Mathf.Infinity;
            for (int j = 0; j < hitCount; j++)
            {
                RaycastHit hit = hitResults[j];

                if (hit.collider.gameObject == gameObject) continue;

                if (hit.distance < closestHitDistance)
                {
                    closestHitDistance = hit.distance;
                    closestHitObject = hit.collider.gameObject;
                }
            }

            if (closestHitObject == col.gameObject)
            {
                seenTargets.Add(col.gameObject);
            }
        }
    }

    private void OnValidate()
    {
        halfAngle = Mathf.Clamp(halfAngle, 0, 180);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        if (seenTargets != null && seenTargets.Count > 0)
        {
            Gizmos.color = Color.red;
        }

        if (halfAngle == 180)
        {
            Gizmos.DrawWireSphere(eyes.position, radius);
            return;
        }

        int numSpines = 4;
        int numCircleSegments = 64;

        Vector3 center = eyes.position;
        Vector3 forward = eyes.forward;
        Vector3 right = eyes.right;
        Vector3 up = eyes.up;

        float halfAngleRad = halfAngle * Mathf.Deg2Rad;
        Vector3 coneForward = radius * Mathf.Cos(halfAngleRad) * forward;
        Vector3 coneSideways = radius * Mathf.Sin(halfAngleRad) * right;

        float segmentDensity = numCircleSegments / (2 * Mathf.PI * coneSideways.magnitude);
        int numArcSegments = Mathf.RoundToInt(segmentDensity * halfAngleRad * radius);
        float deltaArcAngle = halfAngle / numArcSegments;
        for (int i = 0; i < numSpines; i++)
        {
            // draw spine
            float roll = i * 360f / numSpines;
            Vector3 coneSidewaysRotated = Quaternion.AngleAxis(roll, forward) * coneSideways;
            Gizmos.DrawLine(center, center + coneForward + coneSidewaysRotated);

            // draw corresponding half-arc to center
            Vector3 arcAxis = Quaternion.AngleAxis(roll, forward) * up;
            for (int j = 0; j < numArcSegments; j++)
            {
                float arcAngle = j * deltaArcAngle;
                Vector3 start = center + Quaternion.AngleAxis(arcAngle, arcAxis) * (radius * forward);
                Vector3 stop = center + Quaternion.AngleAxis(arcAngle + deltaArcAngle, arcAxis) * (radius * forward);
                Gizmos.DrawLine(start, stop);
            }
        }

        // draw base of cone
        float deltaAngle = 360f / numCircleSegments;
        for (int i = 0; i < numCircleSegments; i++)
        {
            float angle = i * 360f / numCircleSegments;
            Vector3 start = center + coneForward + Quaternion.AngleAxis(angle, forward) * coneSideways;
            Vector3 stop = center + coneForward + Quaternion.AngleAxis(angle + deltaAngle, forward) * coneSideways;
            Gizmos.DrawLine(start, stop);
        }
    }
}
