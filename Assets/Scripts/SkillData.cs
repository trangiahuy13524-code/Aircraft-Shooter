using UnityEngine;

[CreateAssetMenu(fileName = "New Bullet", menuName = "Bullet/Bullet Data")]
public class SkillData : ScriptableObject
{
    public float cooldown = .5f;
    public Sprite Icon;
    public Poolable skillPrefab;
}
