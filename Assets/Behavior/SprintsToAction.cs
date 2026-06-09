using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SprintsTo", story: "[Critter] sprints to [Target]", category: "Action", id: "bfad867635dcb2c687219676bd3da1ae")]
public partial class SprintsToAction : Action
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
        Critter.Value.SprintTo(Target.Value.transform.position);
        return Critter.Value.IsStopped() ? Status.Success : Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

