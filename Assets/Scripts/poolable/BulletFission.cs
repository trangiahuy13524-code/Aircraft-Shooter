using UnityEngine;

public class BulletFission : Bullet
{
    public Bullet fissionBulletPrefab;

    [Min(1)] public int fissionCount = 2;

    public override void OnDead(int damage)
    {
        base.OnDead(damage);
        Fission();
    }

    public override void OnTimeOut()
    {
        health = 0;
        Fission();
    }

    void Fission()
    {
        if (!fissionBulletPrefab || fissionCount <= 0)
            return;

        float angleStep = 360f / fissionCount;

        for (int i = 0; i < fissionCount; i++)
        {
            float angle = angleStep * i;
            float rad = angle * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(
                Mathf.Cos(rad),
                Mathf.Sin(rad)
            );

            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

            Bullet bullet = ObjectPool.Instance.Spawn(
                fissionBulletPrefab,
                transform.position,
                rotation,
                objectTag,
                orgShip
            );

            bullet.Execute(direction);
        }
    }
}