using UnityEngine;

public class ContinuousBullet : Timeoutable
{
    [Header("Continuous Bullet")]
    public Bullet bulletToSpawn;

    [Min(1)] public int spawnNumber = 1;
    [Min(1)] public int frameDuration = 1;

    public Transform[] positions;

    private int frameCounter;
    private int spawnedCount;
    private int positionIndex;

    protected override void Update()
    {
        base.Update();
        if (inPool) return;

        if (bulletToSpawn == null ||
            positions == null ||
            positions.Length == 0 ||
            spawnedCount >= spawnNumber)
        {
            ReturnToPool();
            return;
        }

        frameCounter++;

        if (frameCounter >= frameDuration)
        {
            frameCounter = 0;

            Transform spawnPos = positions[positionIndex];

            if (spawnPos != null)
            {
                ClampShip();
                Spawn(spawnPos);
                spawnedCount++;
            }

            positionIndex++;

            if (positionIndex >= positions.Length)
            {
                positionIndex = 0;
            }
        }
    }

    void Spawn(Transform tfPos)
    {
        Bullet bullet = ObjectPool.Instance.Spawn(
            bulletToSpawn,
            tfPos.position,
            Quaternion.identity,
            objectTag,
            orgShip
        );

        bullet.Execute(orgShip.transform.up);
    }

    public override void PrepareForSpawn()
    {
        base.PrepareForSpawn();
        frameCounter = 0;
        spawnedCount = 0;
        positionIndex = 0;
    }

    void ClampShip()
    {
        transform.position = orgShip.transform.position;
        transform.rotation = orgShip.transform.rotation;
    }
}