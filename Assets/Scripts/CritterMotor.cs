using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class CritterMotor : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float sprintSpeed = 6f;

    public Stamina stamina;

    private NavMeshAgent nav;


    private void Start()
    {
        stamina.onStateChanged += StaminaStateChanged;
        StaminaStateChanged(MoveState.Walking);
    }


    public void WalkTo(Vector3 position)
    {
        if (!nav.enabled) return;
        stamina.StartWalk();
        nav.SetDestination(position);
    }

    public bool WalkToRandomPointInRadius(float radius)
    {
        Vector3 candidate = transform.position + Random.insideUnitSphere * radius;
        candidate.y = transform.position.y;

        if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, radius, NavMesh.AllAreas))
        {
            WalkTo(hit.position);
            return true;
        }
        return false;
    }

    public void SprintTo(Vector3 position)
    {
        if (!nav.enabled) return;
        stamina.TryStartSprint();
        nav.SetDestination(position);
    }

    public bool IsStopped() =>
        !nav.enabled ||
        (!nav.pathPending
        && nav.remainingDistance <= nav.stoppingDistance
        && (!nav.hasPath || nav.velocity.sqrMagnitude == 0f));

    private void Awake()
    {
        nav = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        stamina.Update();
    }

    private void StaminaStateChanged(MoveState state)
    {
        nav.speed = state == MoveState.Walking ? walkSpeed : sprintSpeed;
    }
}
