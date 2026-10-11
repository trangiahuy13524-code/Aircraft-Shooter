using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class DamageExplosionManager : MonoBehaviour
{
    public static DamageExplosionManager Instance;
    public Queue<ExplosionDamage> explosionDamages;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        explosionDamages = new Queue<ExplosionDamage>();
        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        if (explosionDamages.Count > 0)
        {
            ExplosionDamage explosionDamage = explosionDamages.Dequeue();
            explosionDamage.Explode();
        }
    }
}


public class ExplosionDamage
{
    [SerializeField] Vector2 position;
    [SerializeField] Effect effectWhenExplode;
    [SerializeField] int explosionDamage;
    [SerializeField] float radius;
    [SerializeField] private LayerMask hitLayers;
    [SerializeField] private GameObject org;

    public ExplosionDamage(Vector2 position, Effect effectWhenExplode, int explosionDamage, float radius, LayerMask hitLayers, GameObject org)
    {
        this.position = position;
        this.effectWhenExplode = effectWhenExplode;
        this.explosionDamage = explosionDamage;
        this.radius = radius;
        this.hitLayers = hitLayers;
        this.org = org;
    }

    public void Explode()
    {
        if (effectWhenExplode != null)
        {
            ObjectPool.Instance.Spawn(effectWhenExplode, position, Quaternion.identity, ObjectTag.None, null);
        }
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(
            position,
            radius,
            hitLayers
        );

        // Ships first
        foreach (Collider2D col in hitColliders)
        {
            int layer = col.gameObject.layer;

            if ((hitLayers.value & (1 << layer)) != 0)
            {
                DamageCollider(col);
            }
        }
    }

    void DamageCollider(Collider2D col)
    {
        if (org != null && col.gameObject == org)
            return;

        Idamageable impactor = col.GetComponent<Idamageable>();

        if (impactor == null)
            return;

        if (impactor.isWall)
            return;

        if (impactor.health <= 0 || impactor.InPool)
            return;

        impactor.MakeDamage(explosionDamage, false);
    }
}