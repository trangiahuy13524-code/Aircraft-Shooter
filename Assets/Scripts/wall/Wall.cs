using UnityEngine;

public class Wall : MonoBehaviour, Idamageable
{
    public ObjectTag obTag { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public int health { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public int skipImpact { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public bool isWall => true;
    public int invincible { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public bool InPool { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public void MakeDamage(int damage, bool skipInv)
    {
        throw new System.NotImplementedException();
    }
}
