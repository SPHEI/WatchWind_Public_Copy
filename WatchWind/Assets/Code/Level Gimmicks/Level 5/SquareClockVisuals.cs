using UnityEngine;
using TMPro;

/// <summary>
/// Stores the time of the clock and handles displaying the time.
/// </summary>
public class SquareClockVisuals : MonoBehaviour
{
    /// <summary>
    /// The text showing the time.
    /// </summary>
    [SerializeField]private TextMeshProUGUI txt;
    /// <summary>
    /// Current time to be displayed.
    /// </summary>
    public float t = 0.0f;
    /// <summary>
    /// Displays the value of t in the format seconds:miliseconds.
    /// </summary>
    void FixedUpdate()
    {
        txt.text = (t * 100).ToString("00:00");
    }
}
