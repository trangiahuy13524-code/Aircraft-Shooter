using UnityEngine;

public class ShipMovementController
{
    private readonly Rigidbody2D cachedRigidbody;
    private readonly float movementSpeed;

    public ShipMovementController(Rigidbody2D cachedRigidbody, float movementSpeed)
    {
        this.cachedRigidbody = cachedRigidbody;
        this.movementSpeed = movementSpeed;
    }

    public void Move(Vector2 direction)
    {
        cachedRigidbody.linearVelocity = direction * movementSpeed;
    }

    public void Stop()
    {
        cachedRigidbody.linearVelocity = Vector2.zero;
    }
}
