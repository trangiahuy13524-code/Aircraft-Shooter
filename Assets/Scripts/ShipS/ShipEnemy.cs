using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ShipEnemy : Ship
{
    
    private const float PAUSED_TIME_SCALE = 0f;
    [Header("Movement")]
    [SerializeField] private float horizontalMin = -3.5f;
    [SerializeField] private float horizontalMax = 3.5f;
    [SerializeField] private float verticalMin = 1f;
    [SerializeField] private float verticalMax = 4f;
    [SerializeField, Min(0f)] private float verticalMotionFrequency = 0.75f;
    [SerializeField, Min(0f)] private float minimumPlayerDistance = 2.5f;

    [Header("Attack")]
    [SerializeField, Min(0f)] private float alignmentInterval = 4f;
    [SerializeField, Min(0f)] private float alignmentDuration = 2f;
    [SerializeField, Min(0f)] private float shootingAlignmentTolerance = 0.2f;
    [SerializeField, Min(0f)] private float minimumAttackInterval = 0.1f;
    [SerializeField, Min(0f)] private float randomShotIntervalMin = 1.5f;
    [SerializeField, Min(0f)] private float randomShotIntervalMax = 4f;

    private ShipEnemyAIController aiController;

    public override void LoadShipData(ShipData shipData)
    {
        base.LoadShipData(shipData);
        aiController = new ShipEnemyAIController(
            movementController,
            weaponController,
            shipData.skillNormal,
            horizontalMin,
            horizontalMax,
            verticalMin,
            verticalMax,
            verticalMotionFrequency,
            minimumPlayerDistance,
            alignmentInterval,
            alignmentDuration,
            shootingAlignmentTolerance,
            minimumAttackInterval,
            randomShotIntervalMin,
            randomShotIntervalMax,
            transform.position,
            Time.time);
        obTag = ObjectTag.Enemy;
    }

    public void SetTarget(Transform target)
    {
        aiController.SetTarget(target);
    }

    protected override void Update()
    {
        base.Update();
        if (Time.timeScale == PAUSED_TIME_SCALE)
            return;

        aiController.UpdateCombat(this, Time.time, transform.position.x);
    }

    private void FixedUpdate()
    {
        aiController.UpdateMovement(Time.time, transform.position);
    }

    private void OnDisable()
    {
        movementController.Stop();
    }
}
