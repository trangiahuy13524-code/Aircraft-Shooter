using UnityEngine;
using UnityEngine.UI;

public sealed class PlayerHud : MonoBehaviour
{
    [SerializeField] private Space space;
    [SerializeField] private SegmentedHealthBar healthBar;
    [SerializeField] private WeaponCooldownView normalWeapon;
    [SerializeField] private WeaponCooldownView skillWeapon;
    [SerializeField] private WeaponCooldownView ultimateWeapon;

    private MissionSession session;

    private void Start()
    {
        session = space.Session;
        healthBar.Initialize(session.Ship.health);
        normalWeapon.Initialize(session.Ship.skillNormal);
        skillWeapon.Initialize(session.Ship.skillUpgrade);
        ultimateWeapon.Initialize(session.Ship.skillUltimate);
    }

    private void Update()
    {
        healthBar.Display(session.Health);
        normalWeapon.Display(session.NormalReadyTime, Time.time);
        skillWeapon.Display(session.SkillReadyTime, Time.time);
        ultimateWeapon.Display(session.UltimateReadyTime, Time.time);
    }
}
