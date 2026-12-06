using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.Rendering.Universal;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AttackTarget", story: "[NPCAttacker] attacks [Target]", category: "Action", id: "67624f1f76392b21c7dbd75467352b65")]
public partial class AttackTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<NPCShipBase> NPCAttacker;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        if (Target.Value == null)
        {
            return Status.Failure;
        }
        NPCAttacker.Value.FireAt(Target.Value.transform.position);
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

