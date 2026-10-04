using Unity.VisualScripting;
using UnityEngine;

public class BulletTrace : Bullet
{
    [Header("Bullet Trace")]
    public BulletTraceTargeting bulletTraceTargetingPrefab;
    [SerializeField] private BulletTraceTargeting traceTargetingInstance;

    void OnEnable()
    {
        traceTargetingInstance = Instantiate(bulletTraceTargetingPrefab);
        traceTargetingInstance.bulletTrace = this;
    }

    public override void PrepareForPool()
    {
        base.PrepareForPool();
        if (traceTargetingInstance) Destroy(traceTargetingInstance.gameObject);
    }

    public void RotateToDirection(Vector2 direction)
    {
        float angle = Mathf.Atan2(-direction.x, direction.y) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        if (traceTargetingInstance) traceTargetingInstance.transform.rotation = transform.rotation;
        Launch(direction);
    }
}
