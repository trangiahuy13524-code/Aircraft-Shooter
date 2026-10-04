using UnityEngine;

public class ShipEnemyAIController
{
    private readonly ShipMovementController movementController;
    private readonly ShipWeaponController weaponController;
    private readonly SkillData normalBullet;
    private readonly float horizontalMin;
    private readonly float horizontalMax;
    private readonly float verticalMin;
    private readonly float verticalMax;
    private readonly float verticalMotionFrequency;
    private readonly float minimumPlayerDistance;
    private readonly float alignmentInterval;
    private readonly float alignmentDuration;
    private readonly float shootingAlignmentTolerance;
    private readonly float attackInterval;
    private readonly float randomShotIntervalMin;
    private readonly float randomShotIntervalMax;
    private readonly float verticalPhase;

    private Transform target;
    private float patrolTargetX;
    private float nextAlignmentTime;
    private float alignmentEndTime;
    private float normalReadyTime;
    private float nextRandomShotTime;
    private bool isAligning;

    public ShipEnemyAIController(
        ShipMovementController movementController,
        ShipWeaponController weaponController,
        SkillData normalBullet,
        float horizontalMin,
        float horizontalMax,
        float verticalMin,
        float verticalMax,
        float verticalMotionFrequency,
        float minimumPlayerDistance,
        float alignmentInterval,
        float alignmentDuration,
        float shootingAlignmentTolerance,
        float minimumAttackInterval,
        float randomShotIntervalMin,
        float randomShotIntervalMax,
        Vector2 initialPosition,
        float currentTime)
    {
        this.movementController = movementController;
        this.weaponController = weaponController;
        this.normalBullet = normalBullet;
        this.horizontalMin = horizontalMin;
        this.horizontalMax = horizontalMax;
        this.verticalMin = verticalMin;
        this.verticalMax = verticalMax;
        this.verticalMotionFrequency = verticalMotionFrequency;
        this.minimumPlayerDistance = minimumPlayerDistance;
        this.alignmentInterval = alignmentInterval;
        this.alignmentDuration = alignmentDuration;
        this.shootingAlignmentTolerance = shootingAlignmentTolerance;
        attackInterval = Mathf.Max(normalBullet.cooldown, minimumAttackInterval);
        this.randomShotIntervalMin = randomShotIntervalMin;
        this.randomShotIntervalMax = randomShotIntervalMax;
        patrolTargetX = initialPosition.x <= 0f ? horizontalMax : horizontalMin;
        verticalPhase = Mathf.InverseLerp(horizontalMin, horizontalMax, initialPosition.x) * Mathf.PI;
        nextAlignmentTime = currentTime + alignmentInterval +
            (Mathf.InverseLerp(horizontalMin, horizontalMax, initialPosition.x) * alignmentInterval);
        ScheduleNextRandomShot(currentTime);
    }

    public void SetTarget(Transform target)
    {
        this.target = target;
    }

    public void UpdateMovement(float currentTime, Vector2 currentPosition)
    {
        UpdateAlignmentState(currentTime, currentPosition.x);

        if (!isAligning && Mathf.Abs(currentPosition.x - patrolTargetX) <= shootingAlignmentTolerance)
        {
            patrolTargetX = patrolTargetX == horizontalMin ? horizontalMax : horizontalMin;
        }

        float movementTargetX = isAligning
            ? Mathf.Clamp(target.position.x, horizontalMin, horizontalMax)
            : patrolTargetX;
        float verticalMotion = (Mathf.Sin((currentTime * verticalMotionFrequency) + verticalPhase) + 1f) * 0.5f;
        float movementTargetY = Mathf.Lerp(verticalMin, verticalMax, verticalMotion);
        Vector2 movementTarget = new Vector2(movementTargetX, movementTargetY);
        Vector2 movementDirection = (movementTarget - currentPosition).normalized;
        Vector2 awayFromPlayer = currentPosition - (Vector2)target.position;

        if (awayFromPlayer.sqrMagnitude < minimumPlayerDistance * minimumPlayerDistance)
        {
            movementDirection = awayFromPlayer.normalized;
        }

        movementController.Move(movementDirection);
    }

    public void UpdateCombat(Ship orgShip, float currentTime, float currentPositionX)
    {
        if (currentTime < normalReadyTime)
        {
            return;
        }

        bool isNearAligned = Mathf.Abs(currentPositionX - target.position.x) <= shootingAlignmentTolerance;

        if (!isNearAligned && currentTime < nextRandomShotTime)
        {
            return;
        }

        weaponController.Execute(orgShip, normalBullet.skillPrefab, ObjectTag.Enemy);
        normalReadyTime = currentTime + attackInterval;
        ScheduleNextRandomShot(currentTime);
    }

    private void UpdateAlignmentState(float currentTime, float currentPositionX)
    {
        if (isAligning && currentTime >= alignmentEndTime)
        {
            isAligning = false;
            patrolTargetX = currentPositionX <= 0f ? horizontalMax : horizontalMin;
            nextAlignmentTime = currentTime + alignmentInterval;
            return;
        }

        if (!isAligning && currentTime >= nextAlignmentTime)
        {
            isAligning = true;
            alignmentEndTime = currentTime + alignmentDuration;
        }
    }

    private void ScheduleNextRandomShot(float currentTime)
    {
        nextRandomShotTime = currentTime + Random.Range(randomShotIntervalMin, randomShotIntervalMax);
    }
}
