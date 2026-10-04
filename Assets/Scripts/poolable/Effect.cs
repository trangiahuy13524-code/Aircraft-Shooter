using System;
using System.Collections;
using UnityEngine;

public class Effect : Poolable
{
    [Header("Effect")]
    public Sprite[] animatedSprites;
    [Min(1)] public int durationFrame = 1;
    [Min(4)] public int layer = 4;

    [SerializeField] SpriteRenderer spriteRenderer;
    public float radiusEffect = 1;
    private void Awake()
    {
        spriteRenderer.sortingOrder = layer;
    }
    private void OnEnable()
    {
        if (animatedSprites.Length > 0)
        {
            StartCoroutine(AnimateEffect());
        }
        else
        {
            Destroy(gameObject);
        }
    }

    IEnumerator AnimateEffect()
    {
        int index = 0;
        while (index < animatedSprites.Length)
        {
            spriteRenderer.sprite = animatedSprites[index];
            index++;
            for (int i = 0; i < durationFrame; i++)
            {
                yield return null;
            }
        }
        ReturnToPool();
    }

    public override void PrepareForSpawn()
    {
        
    }

    public override void PrepareForPool()
    {
        StopAllCoroutines();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, radiusEffect);
    }
}
