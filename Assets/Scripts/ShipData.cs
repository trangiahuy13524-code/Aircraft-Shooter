using UnityEngine;

[CreateAssetMenu(fileName = "New Ship", menuName = "Ship/Ship Data")]
public class ShipData : ScriptableObject
{
    public int health = 1;
    public SkillData skillNormal;
    public SkillData skillUpgrade;
    public SkillData skillUltimate;
    public Effect destroyedEffect;
    [Header("Sprites")]
    public Sprite Icon;
    public Vector2 scale = new Vector2(1f, 1f);
    public Sprite[] shipSprite = new Sprite[0];
    public float animationSpeed = 0.1f;
}
