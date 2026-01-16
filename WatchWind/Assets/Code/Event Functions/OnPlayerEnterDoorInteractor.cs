using UnityEngine;

/// <summary>
/// Can be set to either open or close a door when the player enters the attached collider.
/// </summary>
public class OnPlayerEnterDoorInteractor : MonoBehaviour
{
    /// <summary>
    /// The door to open/close.
    /// </summary>
    [SerializeField]private Animator door;
    /// <summary>
    /// Determines whether the door should be opened or closed.
    /// </summary>
    [SerializeField]private bool close;

    /// <summary>
    /// Opens/closes the door.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            door.SetBool("open", !close);
        }
    }
}
