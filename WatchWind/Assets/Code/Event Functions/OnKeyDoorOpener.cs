using UnityEngine;

/// <summary>
/// Opens a door when a key enters the attached collider.
/// </summary>
public class OnKeyDoorOpener : MonoBehaviour
{
    /// <summary>
    /// The door to open.
    /// </summary>
    [SerializeField]private Animator door;

    /// <summary>
    /// Opens the door and destroys the key.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Key"))
        {
            door.SetBool("open", true);
            FindFirstObjectByType<TimeWatch>().CompareAndCancel(other.gameObject.GetComponent<TemporalObject>());
            Destroy(other.gameObject);
            Destroy(this.gameObject);
        }
    }
}
