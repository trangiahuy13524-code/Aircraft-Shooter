using System.Collections.Generic;
using UnityEngine;

public class BulletTraceTargeting : MonoBehaviour
{
    public BulletTrace bulletTrace;
    public byte frameInterval = 1;
    byte frame;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (frame > 0) return;
        if (bulletTrace == null) return;
        Idamageable ship = collision.gameObject.GetComponent<Idamageable>();
        if (ship == null) return;
        if (!ship.isShip) return;
        if (ship.obTag == bulletTrace.obTag) return;
        bulletTrace.RotateToDirection(ClampDirection(ship.transformRef.position - bulletTrace.transform.position));
        frame = frameInterval;
    }

    Vector2 ClampDirection(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
            return new Vector2(Mathf.Sign(dir.x), 0f);
        else
            return new Vector2(0f, Mathf.Sign(dir.y));
    }

    private void Update()
    {
        if (frame > 0)
        {
            frame--;
        }
        if (bulletTrace) transform.position = bulletTrace.transform.position;
    }
}
