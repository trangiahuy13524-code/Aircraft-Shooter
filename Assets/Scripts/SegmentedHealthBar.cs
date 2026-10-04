using UnityEngine;
using UnityEngine.UI;


public class SegmentedHealthBar : MonoBehaviour
{
    [SerializeField] Image segmentPrefab;
    [SerializeField] private Color filledColor = new Color(0.28f, 0.88f, 1f);
    [SerializeField] private Color emptyColor = new Color(0.15f, 0.23f, 0.3f);

    private Image[] segments;

    public void Initialize(int maximumHealth)
    {
        segments = new Image[maximumHealth];
        for (int index = 0; index < maximumHealth; index++)
        {
            Image segment = Instantiate(segmentPrefab);
            segment.transform.SetParent(HealthGrid.Instance.transform, false);
            segments[index] = segment;
            segments[index].raycastTarget = false;
        }

        Display(maximumHealth);
    }

    public void Initialize(int maximumHealth, Color color)
    {
        filledColor = color;
        segments = new Image[maximumHealth];
        for (int index = 0; index < maximumHealth; index++)
        {
            Image segment = Instantiate(segmentPrefab);
            segment.transform.SetParent(HealthGrid.Instance.transform, false);
            segments[index] = segment;
            segments[index].raycastTarget = false;
        }

        Display(maximumHealth);
    }

    public void DestroySegments()
    {
        for (int i = 0; i < segments.Length; i++)
        {
            Destroy(segments[i].gameObject); 
        }
    }

    public void Display(int health)
    {
        for (int index = 0; index < segments.Length; index++)
            segments[index].color = index < health ? filledColor : emptyColor;
    }
}
