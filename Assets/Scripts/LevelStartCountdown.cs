using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

public sealed class LevelStartCountdown : MonoBehaviour
{
    private const int CANVAS_SORT_ORDER = 95;
    private const int LABEL_FONT_SIZE = 80;
    private static readonly Vector2 REFERENCE_RESOLUTION = new Vector2(1600f, 900f);
    private static readonly Vector2 LABEL_SIZE = new Vector2(600f, 160f);

    [SerializeField, Min(1)] private int countFrom = 3;
    [SerializeField, Min(0.1f)] private float secondsPerCount = 1f;
    [SerializeField, Min(0f)] private float goDuration = 0.5f;

    [SerializeField] private GameObject countdownCanvas;
    [SerializeField] private Text label;

    public IEnumerator Play()
    {
        label.text = countFrom.ToString();
        countdownCanvas.SetActive(true);
        for (int count = countFrom - 1; count > 0; count--)
        {
            yield return new WaitForSeconds(secondsPerCount);
            label.text = count.ToString();
        }
        yield return new WaitForSeconds(secondsPerCount);
        label.text = "GO!";
        yield return new WaitForSeconds(goDuration);
        Hide();
    }

    public void Hide()
    {
        countdownCanvas.SetActive(false);
    }
}
