using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class Hide : MonoBehaviour
{
    private Hole[] allHoles;
    private Hole currentHole;

    // Components to toggle when hidden
    private NavMeshAgent nav;
    private Collider col;

    private Vision vision;

    private void Awake()
    {
        nav = GetComponent<NavMeshAgent>();
        col = GetComponent<Collider>();
        vision = GetComponent<Vision>();
        allHoles = FindObjectsByType<Hole>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    public Hole FindClosestHole()
    {
        return allHoles.OrderBy(h => (h.transform.position - transform.position).sqrMagnitude).FirstOrDefault();
    }

    public void HideInHole(Hole hole)
    {
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        transform.rotation = Quaternion.LookRotation(hole.transform.forward);
        transform.position = hole.transform.position;
        if (vision)
        {
            transform.position -= transform.TransformDirection(vision.GetEyesOffset());
        }
        SetHiddenComponents(false);
        currentHole = hole;
        hole.SetOccupied(true);
    }

    public void LeaveHole()
    {
        if (!currentHole) return;
        currentHole.SetOccupied(false);
        SetHiddenComponents(true);
        foreach (Transform child in transform) child.gameObject.SetActive(true);
    }

    public bool IsHiding() => currentHole != null;

    private void SetHiddenComponents(bool active)
    {
        if (nav) nav.enabled = active;
        if (col) col.enabled = active;
    }
}
