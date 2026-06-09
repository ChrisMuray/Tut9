using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wander", story: "[Critter] wanders", category: "Action/Navigation", id: "d1b9feb55e23e4f432c6295bdb04cf68")]
public partial class WanderAction : Action
{
    [SerializeReference] public BlackboardVariable<CritterMotor> Critter;
    [SerializeReference] public BlackboardVariable<float> wanderRadius = new(2f);

    protected override Status OnStart()
    {
        return Critter.Value.WalkToRandomPointInRadius(wanderRadius) ? Status.Running : Status.Failure;
    }

    protected override Status OnUpdate()
    {
        return Critter.Value.IsStopped() ? Status.Success : Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

