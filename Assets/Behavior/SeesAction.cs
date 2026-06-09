using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Sees", story: "[Agent] sees [Target] with tag [Tag]", category: "Action", id: "dd057f3f0be05aef282e603c163d4a2a")]
public partial class SeesAction : Action
{
    [SerializeReference] public BlackboardVariable<Vision> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<string> Tag;

    protected override Status OnStart()
    {
        Target.Value = Agent.Value.GetClosestVisibleWithTag(Tag.Value);
        Debug.Log(Target.Value.name);
        return Target.Value == null ? Status.Failure : Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Failure;
    }

    protected override void OnEnd()
    {
    }
}

