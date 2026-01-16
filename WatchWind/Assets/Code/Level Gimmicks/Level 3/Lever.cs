using UnityEngine;

/// <summary>
/// Checks the physical position of the lever, and reports whether it is on or off.
/// </summary>
public class Lever : MonoBehaviour
{
    /// <summary>
    /// The state of the lever.
    /// </summary>
    private bool on = false;


    /// <summary>
    /// Returns the state of the lever.
    /// <returns> The value of on.
    /// </summary>
    public bool IsOn()
    {
        return on;
    }

    /// <summary>
    /// Changes state to on.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Lever"))
        {
            on = true;
        }
    }
    /// <summary>
    /// Changes state to off.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Lever"))
        {
            on = false;
        }
    }
}
