using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Initialize", story: "Initialize value for [Input]", category: "Action", id: "9a11cbb079c3479b7bec0ae6171670b9")]
public partial class InitializeAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Input;

    protected override Status OnStart()
    {

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

