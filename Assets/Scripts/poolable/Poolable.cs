using UnityEngine;

public abstract class Poolable : MonoBehaviour
{
    [Header("Poolable")]
    public Poolable Prefab;
    public Ship orgShip;
    public bool inPool;
    private ObjectPool objectPool;
    public ObjectTag objectTag { get; set; }
    
    
    public void ReturnToPool()
    {
        objectPool.Release(this);
    }

    public void AssignPool(ObjectPool pool)
    {
        objectPool = pool;
    }

    public virtual void PrepareForSpawn()
    {
        
    }

    public virtual void PrepareForPool()
    {
        
    }

    public virtual void Execute(Vector2 velocity)
    {

    }
}
