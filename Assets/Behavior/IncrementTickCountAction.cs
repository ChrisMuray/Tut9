using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "IncrementTickCount", story: "[TickCount] incremented", category: "Action", id: "efb5640b581a128e351d3e1520589c7b")]
public partial class IncrementTickCountAction : Action
{
    [SerializeReference] public BlackboardVariable<int> TickCount;

    protected override Status OnStart()
    {
        TickCount.Value += 1;
        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

