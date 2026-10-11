using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Damageable : Timeoutable, Idamageable
{
    [Header("Damageable")]
    [SerializeField] protected int maxHP = 1;
    

    protected virtual void Awake()
    {

    }

    public override void OnTimeOut()
    {
        base.OnTimeOut();
        health = 0;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (skipImpact > 0)
        {
            skipImpact--;
            return;
        }
        Idamageable impactor = collision.gameObject.GetComponent<Idamageable>();
        OnCollided(impactor);
    }


    protected virtual bool skipWall => false;
    public virtual void OnCollided(Idamageable impactor)
    {
          
        if (impactor == null)
        {
            return;
        }
        if (inPool) return;
        if (impactor.isWall)
        {
            if (!skipWall)
            {
                ReturnToPool();
            }
            return;
        }
        if (impactor.health <= 0 || health <= 0 || impactor.InPool)
        {
            return;
        }
        if (impactor.obTag == obTag)
        {
            return;
        }
        int damage = health;
        if (impactor.health < health)
        {
            damage = impactor.health;
        }
        impactor.MakeDamage(damage, false);
        impactor.skipImpact++;
        MakeDamage(damage, false);
    }

    public int health { get; set; }
    public int skipImpact { get; set; } = 0;
    public ObjectTag obTag { get { return objectTag; } set { objectTag = value; } }
    public bool isShip => false;
    public bool InPool { get{ return inPool; } set {} }
    public int invincible { get; set; } = 0;
    public Transform transformRef => transform;
    public void MakeDamage(int damage, bool skipInv)
    {
        if (invincible > 0 && !skipInv)
            return;
        OnImpact(damage);
        if (health <= 0)
        {
            OnDead(damage);
            ReturnToPool();
        }
    }

    public virtual void OnImpact(int damage)
    {
        health -= damage;
    }

    public virtual void OnDead(int damage)
    {

    }

    public override void PrepareForSpawn()
    {
        base.PrepareForSpawn();
        ResetState();
    }

    public virtual void ResetState()
    {
        health = maxHP;
        skipImpact = 0;
    }
}
