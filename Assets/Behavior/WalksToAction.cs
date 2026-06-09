using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WalksTo", story: "[Critter] walks to [Target]", category: "Action", id: "1a22eafd8c985d5e19c37e4d57edbc36")]
public partial class WalksToAction : Action
{
    [SerializeReference] public BlackboardVariable<CritterMotor> Critter;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Target.Value == null) return Status.Failure;
        Critter.Value.WalkTo(Target.Value.transform.position);
        return Critter.Value.IsStopped() ? Status.Success : Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

