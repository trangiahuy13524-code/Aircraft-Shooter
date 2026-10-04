using UnityEngine;

public class ShipWeaponController
{
    private readonly ObjectPool bulletPool;
    private readonly Transform firePoint;

    public ShipWeaponController(ObjectPool bulletPool, Transform firePoint)
    {
        this.bulletPool = bulletPool;
        this.firePoint = firePoint;
    }

    public void Execute(Ship orgShip, Poolable skilltPrefab, ObjectTag skillTag)
    {
        Poolable skill = bulletPool.Spawn(
            skilltPrefab,
            firePoint.position,
            firePoint.rotation, 
            skillTag,
            orgShip);

        skill.Execute(firePoint.up);
    }
}
