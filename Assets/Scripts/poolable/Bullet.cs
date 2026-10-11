using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Bullet : Damageable
{
    [Header("Bullet")]
    public Effect impactEffect;
    public Effect deadEffect;
    const int orderLayer = 4;
    [Min(0.1f)] public float speed = 1f;
    public Rigidbody2D cachedRigidbody;
    [SerializeField] SpriteRenderer spriteRenderer;

    protected override void Awake()
    {
        base.Awake();
        spriteRenderer.sortingOrder = orderLayer;
    }

    public override void Execute(Vector2 direction)
    {
        base.Execute(direction);
        Launch(direction);
    }
    protected void Launch(Vector2 direction)
    {
        cachedRigidbody.linearVelocity = direction * speed;
    }

    public override void OnImpact(int damage)
    {
        base.OnImpact(damage);
        if (impactEffect) ObjectPool.Instance.Spawn(impactEffect, transform.position, Quaternion.identity, objectTag, orgShip);
    }

    public override void OnDead(int damage)
    {
        if (deadEffect) ObjectPool.Instance.Spawn(deadEffect, transform.position, Quaternion.identity, objectTag, orgShip);
    }

    public override void PrepareForSpawn()
    {
        base.PrepareForSpawn();
        ResetMotion();
    }

    public override void PrepareForPool()
    {
        base.PrepareForPool();
        ResetMotion();
    }

    private void ResetMotion()
    {
        cachedRigidbody.linearVelocity = Vector2.zero;
        cachedRigidbody.angularVelocity = 0f;
    }
}
