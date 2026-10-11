using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Ship : MonoBehaviour, Idamageable
{
    public Space space;
    public int InvincibleDebug;
    public Collider2D shipCollider;
    public event System.Action<int> HealthChanged = delegate { };
    public event System.Action Died = delegate { };

    private bool isDestroyed;
    private const float PAUSED_TIME_SCALE = 0f;
    [SerializeField] private int Health = 1;
    [SerializeField, Min(0f)] private float movementSpeed = 5f;
    public SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D cachedRigidbody;
    [SerializeField] private Transform firePoint;
    bool isAnimating = false;
    protected ShipData shipData;
    protected ShipMovementController movementController;
    protected ShipWeaponController weaponController;
    protected float normalReadyTime;
    protected float skillReadyTime;
    protected float ultimateReadyTime;
    protected virtual int layer => 2;
    public virtual void LoadShipData(ShipData shipData)
    {
        this.shipData = shipData;
        health = shipData.health;
        spriteRenderer.sprite = shipData.shipSprite[0];
        transform.localScale = shipData.scale;
        if (shipData.shipSprite.Length > 1)
        {
            isAnimating = true;
        }
    }
    protected virtual void Awake()
    {
        movementController = new ShipMovementController(cachedRigidbody, movementSpeed);
        weaponController = new ShipWeaponController(ObjectPool.Instance, firePoint);
        spriteRenderer.sortingOrder = layer;
    }
    void Start()
    {
        if (isAnimating)
        {
            StartCoroutine(AnimateShip());
        }
    }

    float animationTimer = 0f;
    byte currentFrame = 0;

    

    IEnumerator AnimateShip()
    {
        while (true)
        {
            InvincibleDebug = invincible;
            animationTimer += Time.deltaTime;
            if (animationTimer >= shipData.animationSpeed)
            {
                animationTimer = 0f;
                currentFrame = (byte)((currentFrame + 1) % shipData.shipSprite.Length);
                spriteRenderer.sprite = shipData.shipSprite[currentFrame];
            }
            yield return null;
        }
    }

    

    protected void TryUseSkill(Poolable skill, float cooldown, ref float readyTime)
    {
        if (Time.timeScale == PAUSED_TIME_SCALE || Time.time < readyTime)
        {
            return;
        }

        weaponController.Execute(this, skill, obTag);
        readyTime = Time.time + cooldown;
    }

    public void TryUseSkill(Poolable skill)
    {
        if (Time.timeScale == PAUSED_TIME_SCALE)
        {
            return;
        }

        weaponController.Execute(this, skill, obTag);
    }

    public int health { get { return Health; } set { Health = value; } }
    public int skipImpact { get; set; } = 0;
    public bool isShip => true;
    public bool InPool { get; set; } = false;
    public Transform transformRef => transform;
    public ObjectTag obTag { get; set; } = ObjectTag.None;
    public int invincible { get; set; } = 0;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (skipImpact > 0)
        {
            skipImpact--;
            return;
        }
        Idamageable impactor = collision.gameObject.GetComponent<Idamageable>();
        OnCollided(impactor);
    }

    protected virtual void Update()
    {
        InvincibleDebug = invincible;
    }

    void OnCollided(Idamageable impactor)
    {

        if (impactor == null)
        {
            return;
        }
        if (impactor.obTag == obTag)
        {
            return;
        }
        int damage = health;
        if (impactor.health < health)
        {
            damage = impactor.health;
        }
        impactor.MakeDamage(damage, false);
        impactor.skipImpact++;
        MakeDamage(damage, false);
    }
    public virtual void MakeDamage(int damage, bool skipInv)
    {
        if (isDestroyed)
            return;
        if (invincible > 0 & !skipInv)
            return;

        health -= damage;
        HealthChanged(health);
        if (health <= 0)
        {
            OnShipDestroyed();
        }
    }
    protected void OnShipDestroyed()
    {
        isDestroyed = true;
        Died();
        if (shipData.destroyedEffect != null) ObjectPool.Instance.Spawn(shipData.destroyedEffect, transform.position, Quaternion.identity, obTag, this);
        Destroy(gameObject);
    }
}
