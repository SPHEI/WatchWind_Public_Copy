using UnityEngine;
using System.Collections;

/// <summary>
/// Teleports the player to the specified coordinates when they enter the attached collider.
/// </summary>
public class PlayerRespawner : MonoBehaviour
{
    /// <summary>
    /// The position to teleport the player to.
    /// </summary>
    [SerializeField]private Vector3 returnpos;
    /// <summary>
    /// Teleports the player to the specified coordinates.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player") || other.CompareTag("Cube"))
        {
            other.transform.position = returnpos;
            StartCoroutine(Safeguard(other));
        }
    }

    /// <summary>
    /// Ensures the player teleports by running the code for 5 frames total.
    /// <param name="other"> The collider of the object that activated the OnTriggerEnter function.
    /// </summary>
    IEnumerator Safeguard(Collider other)
    {
        for(int i = 0; i < 4; i++)
        {
            other.transform.position = returnpos;
            yield return null;
        }
    }
}
