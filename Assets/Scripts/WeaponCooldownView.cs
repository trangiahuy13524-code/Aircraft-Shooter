using UnityEngine;
using UnityEngine.UI;

public sealed class WeaponCooldownView : MonoBehaviour
{
    private const float READY_TIME = 0f;

    [SerializeField] private Image icon;
    [SerializeField] private Image cooldownOverlay;
    [SerializeField] private Text cooldownText;

    private float cooldown;

    public void Initialize(SkillData bullet)
    {
        icon.sprite = bullet.Icon;
        cooldown = bullet.cooldown;
    }

    public void Display(float readyTime, float currentTime)
    {
        float remaining = Mathf.Max(READY_TIME, readyTime - currentTime);
        cooldownOverlay.fillAmount = remaining > READY_TIME ? Mathf.Clamp01(remaining / cooldown) : READY_TIME;
        cooldownText.text = remaining > READY_TIME ? remaining.ToString("0.0") + "s" : "READY";
    }
}
