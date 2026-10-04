using System.Collections;
using UnityEngine;

public class EnergyShield : Damageable
{
    [Header("Energy Shield")]
    public Color shieldColor;
    public Color damagedColor;
    private Color currentColor;
    [Min(1)] public int durationFrame = 1;

    public SpriteRenderer spriteRenderer;
    public SegmentedHealthBar segmentPrefab;
    private SegmentedHealthBar segmentedHealth;
    
    protected override bool skipWall => true;

    private void OnEnable()
    {
        StartCoroutine(shieldColoringOperation());
    }

    protected override void Update()
    {
        base.Update();
        if (inPool)
            return;

        if (orgShip != null)
        {
            transform.position = orgShip.transform.position;
        }
        else
        {
            health = 0;
            ReturnToPool();
        }
    }

    public override void Execute(Vector2 velocity)
    {
        base.Execute(velocity);
        transform.position = orgShip.transform.position;
        if (orgShip.obTag == ObjectTag.Player)
        {
            segmentedHealth = Instantiate(segmentPrefab, transform);
            segmentedHealth.Initialize(maxHP, shieldColor);
        }
    }

    public override void PrepareForSpawn()
    {
        base.PrepareForSpawn();
        currentColor = Color.white;
        spriteRenderer.color = currentColor;
        orgShip.invincible++;
    }

    public override void PrepareForPool()
    {
        base.PrepareForPool();
        if (orgShip != null)
            orgShip.invincible--;
        orgShip = null;
        StopAllCoroutines();
        if (segmentedHealth)
        {
            segmentedHealth.DestroySegments();
            Destroy(segmentedHealth.gameObject);
        }
    }

    public override void OnImpact(int damage)
    {
        base.OnImpact(damage);
        //currentColor = Color.Lerp(shieldColor, Color.white, 0.9f);
        currentColor = damagedColor;
        if (segmentedHealth) segmentedHealth.Display(health);
    }

    

    IEnumerator shieldColoringOperation()
    {
        while (true)
        {
            spriteRenderer.color = currentColor;
            for (int i = 0; i < durationFrame; i++)
            {
                yield return null;
            }
            currentColor = Goto(currentColor, shieldColor);
        }
    }

    Color Goto(Color org, Color des)
    {
        return new Color(
            Mathf.MoveTowards(org.r, des.r, 0.1f),
            Mathf.MoveTowards(org.g, des.g, 0.1f),
            Mathf.MoveTowards(org.b, des.b, 0.1f)
        );
    }
}
