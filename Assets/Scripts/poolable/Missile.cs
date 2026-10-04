using UnityEngine;

public class Missile : Bullet
{
    [Header("Missile")]
    public int explosionDamage = 1;
    public Effect effectWhenExplode;
    [SerializeField] private LayerMask shipLayers;
    [SerializeField] private LayerMask otherLayers;

    public override void OnDead(int damage)
    {
        base.OnDead(damage);
        Explode();
    }

    public override void OnTimeOut()
    {
        health = 0;
        Explode();
    }

    void Explode()
    {
        DamageExplosionManager.Instance.explosionDamages.Enqueue(new ExplosionDamage(transform.position, effectWhenExplode, explosionDamage, effectWhenExplode.radiusEffect, shipLayers, gameObject));
        DamageExplosionManager.Instance.explosionDamages.Enqueue(new ExplosionDamage(transform.position, null, explosionDamage, effectWhenExplode.radiusEffect, otherLayers, gameObject));
    }
}
