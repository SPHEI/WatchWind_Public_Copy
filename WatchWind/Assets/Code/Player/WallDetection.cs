using UnityEngine;

/// <summary>
/// Handles the player putting their head in the wall.
/// If head in wall - push back.
/// </summary>
public class WallDetection : MonoBehaviour
{
    /// <summary>
    /// Position of the player's head.
    /// </summary>
    [SerializeField]private Transform p;
    /// <summary>
    /// Pushes the player back if they hit a wall.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerStay(Collider other)
    {
        if(other.CompareTag("Wall"))
        {
            Vector3 x = other.ClosestPointOnBounds(transform.position) - transform.position;
            p.position -= new Vector3(x.x, 0, x.z);
        }
    }
}
