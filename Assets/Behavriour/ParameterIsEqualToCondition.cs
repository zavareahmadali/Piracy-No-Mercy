using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "ParameterIsEqualTo", story: "[Parameter] is [Equall] to [Target]", category: "Conditions", id: "0a5833aea5729d84fe50f88bb615006c")]
public partial class ParameterIsEqualToCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Parameter;
    [Comparison(comparisonType: ComparisonType.Boolean)]
    [SerializeReference] public BlackboardVariable<ConditionOperator> Equall;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    public override bool IsTrue()
    {
        if (Parameter.Value == null)
        {
            return true;
        }

        return false;
        
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
