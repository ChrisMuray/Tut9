using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Sees", story: "[Vision] sees [Target] with tag [Tag]", category: "Conditions", id: "aacc2dd23dc3f9ad40022c5a6e4b61d5")]
public partial class SeesCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Vision> Vision;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<string> Tag;

    public override bool IsTrue()
    {
        Target.Value = Vision.Value.GetClosestVisibleWithTag(Tag.Value);
        return Target.Value != null;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
