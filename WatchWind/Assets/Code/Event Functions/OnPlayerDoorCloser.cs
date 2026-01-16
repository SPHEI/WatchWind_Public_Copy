using UnityEngine;

/// <summary>
/// Closes the door behind a player when they exit a level change room.
/// </summary>
public class OnPlayerDoorCloser : MonoBehaviour
{
    /// <summary>
    /// The door to close.
    /// </summary>
    [SerializeField]private Animator door;
    /// <summary>
    /// Connected level changer.
    /// </summary>
    [SerializeField]private LevelChanger l;

    /// <summary>
    /// Closes the door if the level changer is after a scene change.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerExit(Collider other)
    {
        if(l.IsWaiting() && other.CompareTag("Player"))
        {
            door.SetBool("open", false);
        }
    }
}
