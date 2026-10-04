using UnityEngine;

public class HealthGrid : MonoBehaviour
{

    public static HealthGrid Instance;

    private void Start()
    {
        Instance = this;
    }
}
