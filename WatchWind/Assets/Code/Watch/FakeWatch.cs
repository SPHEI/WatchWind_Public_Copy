using UnityEngine;

/// <summary>
/// Allows for basic control of a temporal object through the editor.
/// </summary>
public class FakeWatch : MonoBehaviour
{
    /// <summary>
    /// Target temporal object to control.
    /// </summary>
    [SerializeField]TemporalObject target;
    /// <summary>
    /// Target temporal object will be selected or deselected based on this variable.
    /// </summary>
    [SerializeField]bool selected;
    /// <summary>
    /// The normalized point in the timeline to be set.
    /// </summary>
    [Range(0.0f,1.0f)]
    [SerializeField]float time;

    /// <summary>
    /// Sets the object's selected variable to the same value as selected.
    /// If selected is true it also assigns the time to the object.
    /// </summary>
    void Update()
    {
        target.SetSelected(selected);
        if(selected)
        {
            target.SetTargetCurrentTime(time);
        }
    }
}
