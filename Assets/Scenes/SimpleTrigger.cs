using UnityEngine;

public class SimpleTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(name + " & " + collision.name);
    }
}
