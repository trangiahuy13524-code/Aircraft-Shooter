using System.Collections.Generic;
using UnityEngine;

public class Laser : Timeoutable
{
    [Header("Laser")]
    [Min(0)]
    public int frameDuration = 0;

    public int damagePerTick = 1;

    private readonly HashSet<Idamageable> idamageables = new();
    private readonly List<Idamageable> iterationBuffer = new();

    private int frame;

    protected override void Update()
    {
        base.Update();
        if (inPool) return;

        if (frame > 0)
        {
            frame--;
            return;
        }

        if (idamageables.Count == 0)
            return;

        iterationBuffer.Clear();
        iterationBuffer.AddRange(idamageables);

        foreach (Idamageable id in iterationBuffer)
        {
            if (id == null)
            {
                idamageables.Remove(id);
                continue;
            }

            if (orgShip != null && id.obTag == orgShip.obTag)
                continue;

            id.MakeDamage(damagePerTick, true);
        }

        frame = frameDuration;
    }

    private void LateUpdate()
    {
        if (orgShip)
        {
            ClampShip();
        }
    }

    public override void PrepareForSpawn()
    {
        base.PrepareForSpawn();

        idamageables.Clear();
        iterationBuffer.Clear();
        frame = 0;

        ClampShip();
    }

    public override void PrepareForPool()
    {
        base.PrepareForPool();

        idamageables.Clear();
        iterationBuffer.Clear();
        frame = 0;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Idamageable damageable = collision.GetComponent<Idamageable>();

        if (damageable != null)
        {
            idamageables.Add(damageable);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Idamageable damageable = collision.GetComponent<Idamageable>();

        if (damageable != null)
        {
            idamageables.Remove(damageable);
        }
    }

    void ClampShip()
    {
        transform.position = orgShip.transform.position;
        transform.rotation = orgShip.transform.rotation;
    }
}