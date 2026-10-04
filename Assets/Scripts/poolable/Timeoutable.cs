using UnityEngine;

public class Timeoutable : Poolable
{
    [Header("Timeout")]
    public float duration = 1f;
    public bool useTimeout = true;
    [SerializeField] private float timer = 0f;

    protected virtual void Update()
    {
        if (!useTimeout) return;
        if (timer >= duration)
        {
            OnTimeOut();
            if (!inPool) ReturnToPool();
            return;
        }
        timer += Time.deltaTime;
    }

    public virtual void OnTimeOut()
    {
        
    }

    public override void PrepareForSpawn()
    {
        base.PrepareForSpawn();
        timer = 0f;
    }

    public override void PrepareForPool()
    {
        base.PrepareForPool();
    }
}
