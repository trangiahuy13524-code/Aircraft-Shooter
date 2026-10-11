using UnityEngine;

public class BulletMultiple : Poolable
{
    [Header("Bullet Multiple")]
    public Bullet bulletToShoot;
    public Transform[] positions;

    public override void Execute(Vector2 velocity)
    {
        base.Execute(velocity);
        Launch(velocity);
    }

    void Launch(Vector2 vel)
    {
        foreach (Transform t in positions)
        {
            Spawn(t);
        }
    }

    void Spawn(Transform tfPos)
    {
        Bullet bullet = ObjectPool.Instance.Spawn(
            bulletToShoot,
            tfPos.position,
            tfPos.rotation,
            objectTag,
            orgShip
        );

        bullet.Execute(orgShip.transform.up);
    }

    public override void PrepareForSpawn()
    {
        base.PrepareForSpawn();
        transform.parent = orgShip.transform;
        transform.localPosition = Vector2.zero;
        transform.localRotation = Quaternion.identity;
    }
}
