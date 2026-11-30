using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;

public class NPCShipBase : MonoBehaviour
{
    [Header("Canon")]
    public GameObject CanonBall;
    public Transform ForwardCanonTransform;
    public float FireForce = 1000f;

    [Header("Effects")]
    public GameObject ExplosionPrefab;

    internal NavMeshAgent agent;
    internal BehaviorGraphAgent agentGraph;
    internal Blackboard blackboard;
    internal bool hasReachedDestination = false;
    public Action<bool, float> TakeDamageAction;

    internal float detectionRadius = 10f;

    public static Action<Vector3> OnShootAction;
    internal AudioHandler audioHandler;

    public virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agentGraph = GetComponent<BehaviorGraphAgent>();
        blackboard = agentGraph.BlackboardReference.Blackboard;
        audioHandler = GetComponent<AudioHandler>();
    }

    public virtual void Start()
    {
        agentGraph.Init();
    }

    public virtual void FireAt(Vector3 targetPosition)
    {
        FireCanons(targetPosition);
    }

    internal void FireCanons(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;

        for (int i = 0; i < 5; i++)
        {
            CreateAndInitializeCanonBall();
        }
        OnShootAction?.Invoke(transform.position);
        audioHandler.PlaySFX(SFXType.Shoot);
    }

    internal void CreateAndInitializeCanonBall()
    {
        GameObject canonBall = Instantiate(CanonBall, ForwardCanonTransform.position + new Vector3(UnityEngine.Random.Range(-2f, 2f), UnityEngine.Random.Range(-2f, 2f), UnityEngine.Random.Range(-2f, 2f)), Quaternion.identity);
        canonBall.GetComponent<Rigidbody>().AddForce(ForwardCanonTransform.forward * FireForce);
        canonBall.GetComponent<CanonBallHandler>().Initialize(transform.root.gameObject, 0);
    }

    internal void MoveTo(Vector3 targetPosition)
    {
        agent.SetDestination(targetPosition);
    }

    internal bool HasReachedDestination()
    {
        hasReachedDestination = Vector3.Distance(transform.position, agent.destination) < 1f;
        return hasReachedDestination;
    }

    public virtual void TakeDamage(GameObject instigator, float damage, ShipMovementHandler.CanonType damageType, Vector3 hitPoint, Vector3 hitDirection)
    {
                
        audioHandler.PlaySFX(SFXType.Hit);
    }

    public virtual void OnDie()
    {
        Instantiate(ExplosionPrefab, transform.position, Quaternion.identity);
        agentGraph.End();
        agentGraph.enabled = false;
        GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        GetComponent<Collider>().enabled = false;

        audioHandler.PlaySFX(SFXType.Explosion);
    }

}
