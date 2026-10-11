using UnityEngine;

public interface Idamageable
{
    public ObjectTag obTag { get; set; }
    public int health { get; set; }
    public int skipImpact { get; set; }
    public bool isShip => false;
    public bool isWall => false;
    public bool InPool { get; set; }
    public int invincible { get; set; }
    public Transform transformRef => null;
    public abstract void MakeDamage(int damage, bool skipInvincible);
}
