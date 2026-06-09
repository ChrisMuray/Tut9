using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FleeToNearestHole", story: "[Critter] flees to nearest hole", category: "Action", id: "f3914d9d9043f28f74d85db4d3c6089e")]
public partial class FleeToNearestHoleAction : Action
{
    [SerializeReference] public BlackboardVariable<CritterMotor> Critter;
    [SerializeReference] public BlackboardVariable<Hide> Hide;

    protected override Status OnStart()
    {
        Hole hole = Hide.Value.FindClosestHole();
        if (hole == null) return Status.Failure;
        Critter.Value.SprintTo(hole.transform.position);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Critter.Value.IsStopped() ? Status.Success : Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

