using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;

public class AIShipBase : NPCShipBase
{
    #region Variable Declaration

    
    public GameObject IceEffectPrefab;
    public float FreezeDuration = 5f;
    public float FreezeSpeedMultiplier = 0.5f;

    [Header("Loot Chance")]
    public List<LootChanceTable> LootChances;
    
    internal float speedBeforeFreeze = 0f;
    internal bool isFrozen = false;
    
    internal Vector2 waveID;
    
    #endregion

    public override void Awake()
    {
        base.Awake();
    }

    public override void Start()
    {
        base.Start();
        GetComponent<HPHandler>().OnDie += OnDie;

        agentGraph.GetVariable<float>("DetectionRange", out BlackboardVariable<float> detectionRadiusVar);
        detectionRadius = detectionRadiusVar;
    }

    private void OnDisable()
    {
        GetComponent<HPHandler>().OnDie -= OnDie;
    }
    public override void FireAt(Vector3 targetPosition)
    {
        FireCanons(targetPosition);
    }

    public override void TakeDamage(GameObject instigator, float damage, ShipMovementHandler.CanonType damageType, Vector3 hitPoint, Vector3 hitDirection)
    {
        bool isPlayers = false;
        if (instigator.TryGetComponent<CanonBallHandler>(out CanonBallHandler canon))
        {
            canon.instigator.TryGetComponent<ShipMovementHandler>(out ShipMovementHandler shipMovement);
            isPlayers = shipMovement != null;
        }
        else if (instigator.TryGetComponent<ShipMovementHandler>(out ShipMovementHandler shipMovement))
            isPlayers = true;
        if (damageType == ShipMovementHandler.CanonType.Ice)
        {
            SetStateToFrozen();

        }
        TakeDamageAction?.Invoke(isPlayers, damage);

        base.TakeDamage(instigator, damage, damageType, hitPoint, hitDirection);
    }

    public override void OnDie()
    {
        base.OnDie();        
        LootManager.GiveLoot(transform.position, LootChances);
        Destroy(gameObject, 2);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Enemy"))
            return;

        if (collision.transform.TryGetComponent<IDamagable>(out IDamagable d))
        {
            float damage = 1;

            if (collision.gameObject.TryGetComponent<MineHandler>(out MineHandler mine))
            {
                if (mine == null)
                    d.TakeDamage(gameObject, damage, ShipMovementHandler.CanonType.Normal, collision.contacts[0].point, (transform.position - collision.contacts[0].point).normalized);

                if (mine.instigator == this.gameObject)
                    return;

                else
                    d.TakeDamage(gameObject, damage, ShipMovementHandler.CanonType.Normal, collision.contacts[0].point, (transform.position - collision.contacts[0].point).normalized);
            }

        }

    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.TryGetComponent<MineHandler>(out MineHandler mine))
        {
            if (mine != null)
                mine.OnExplode();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }

    public void SetStateToFrozen()
    {
        if (isFrozen)
            return;

        isFrozen = true;
        IceEffectPrefab.SetActive(true);
        speedBeforeFreeze = agent.speed;
        agent.speed = FreezeSpeedMultiplier * speedBeforeFreeze;
        Invoke(nameof(SetStateToNormal), FreezeDuration);
    }

    public void SetStateToNormal()
    {
        IceEffectPrefab.SetActive(false);
        agent.speed = speedBeforeFreeze;
        isFrozen = false;
    }
}
