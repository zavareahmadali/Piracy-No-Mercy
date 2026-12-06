using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RotateTowardsPlayer", story: "Rotate [Agent] Towards [Player] with speed of [RSpeed] with accuracy of [CanonAccuracy]", category: "Action", id: "f8073360377c9b62a312d470fb91173f")]
public partial class RotateTowardsPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<Rigidbody> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<float> RSpeed;
    [SerializeReference] public BlackboardVariable<float> CanonAccuracy;

    private Vector3 toVector;
    private NavMeshAgent navMeshAgent;
    protected override Status OnStart()
    {
        if (Player == null)
        {
            Player.Value = GameObject.FindAnyObjectByType<ShipMovementHandler>().gameObject;
        }
        if (navMeshAgent == null)
        {
            navMeshAgent = Agent.Value.GetComponent<NavMeshAgent>();
        }

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Player.Value == null)
            return Status.Failure;

        toVector = (Player.Value.transform.position - Agent.Value.transform.position).normalized;

        Quaternion targetRotation = Quaternion.LookRotation(toVector, Vector3.up);
        Quaternion nextRotation = Quaternion.Slerp(Agent.Value.rotation, targetRotation, RSpeed * Time.fixedDeltaTime);

        Agent.Value.MoveRotation(nextRotation);

        if (Mathf.Abs(Vector3.Dot(Agent.Value.transform.forward, toVector)) <= CanonAccuracy.Value)
            return Status.Running;

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

