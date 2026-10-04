using UnityEngine;

public class EnergyShieldEnemySupport : EnergyShield
{
    public EnergyShield supportShield;
    public override void Execute(Vector2 velocity)
    {
        base.Execute(velocity);
        if (orgShip.space.activeEnemies.Count == 0)
        {
            return;
        }
        foreach (ShipEnemy enemy in orgShip.space.activeEnemies)
        {
            if (enemy != null)
            {
                if (enemy == orgShip)
                {
                    continue;
                }
                enemy.TryUseSkill(supportShield);
            }
        }
    }
}
