using UnityEngine;

public class HelperShipBase : NPCShipBase
{

    public override void Awake()
    {
        base.Awake();
    }

    public override void Start()
    {
        base.Start();
        agentGraph.SetVariableValue<ShipMovementHandler>("Player", FindAnyObjectByType<ShipMovementHandler>());
    }

    public override void FireAt(Vector3 targetPosition)
    {
        base.FireAt(targetPosition);
    }

    public override void FireCanons(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;

        CreateAndInitializeCanonBall();
        OnShootAction?.Invoke(transform.position);
        audioHandler.PlaySFX(SFXType.Shoot);
    }

    public override void CreateAndInitializeCanonBall()
    {
        GameObject canonBall = Instantiate(CanonBall, ForwardCanonTransform.position, Quaternion.identity);
        canonBall.GetComponent<Rigidbody>().AddForce(ForwardCanonTransform.forward * FireForce);
        canonBall.GetComponent<CanonBallHandler>().Initialize(transform.root.gameObject, 0);
    }
    public override void OnDie()
    {
        base.OnDie();
    }

    public override void TakeDamage(GameObject instigator, float damage, ShipMovementHandler.CanonType damageType, Vector3 hitPoint, Vector3 hitDirection)
    {
        base.TakeDamage(instigator, damage, damageType, hitPoint, hitDirection);
    }

}
