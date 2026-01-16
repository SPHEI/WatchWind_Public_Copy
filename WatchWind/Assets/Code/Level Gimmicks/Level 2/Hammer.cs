using UnityEngine;

/// <summary>
/// Calculates the hammer's velocity, and provides an interface for other classes to retrieve it.
/// </summary>
public class Hammer : MonoBehaviour
{
    /// <summary>
    /// The velocity calculated last engine tick.
    /// </summary>
    private Vector3 lastVelocity;
    /// <summary>
    /// The position last engine tick.
    /// </summary>
    private Vector3 previousPosition;

    /// <summary>
    /// Returns the last velocity.
    /// <returns> Value of lastVelocity.
    /// </summary>
    public Vector3 GetLastVelocity()
    {
        return lastVelocity;
    }

    /// <summary>
    /// Calculates lastVelocity and updates previousPosition.
    /// </summary>
    void FixedUpdate()
    {
        lastVelocity = transform.position - previousPosition;
        previousPosition = transform.position;
    }
}
