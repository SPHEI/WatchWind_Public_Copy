using UnityEngine;

/// <summary>
/// Allows itself to be rotated once a key is inserted. When turned far enough it opens the connected door.
/// </summary>
public class KeyHole : MonoBehaviour
{
    /// <summary>
    /// The door to open.
    /// </summary>
    [SerializeField]private Animator door;
    /// <summary>
    /// Tracker used to determine when the object is properly rotated.
    /// </summary>
    [SerializeField]private Transform tracker;
    /// <summary>
    /// Plays the unlock sfx.
    /// </summary>
    [SerializeField]private AudioSource a;
    /// <summary>
    /// Stores the most recently inserted key.
    /// </summary>
    private GameObject key;

    /// <summary>
    /// Unlocks rotation and saves the inserted key.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Key"))
        {
            GetComponent<Rigidbody>().isKinematic = false;
            key = other.gameObject;
        }
    }

    // void OnTriggerExit(Collider other)
    // {
    //     if(other.CompareTag("Key"))
    //     {
    //         GetComponent<Rigidbody>().isKinematic = true;
    //         key = null;
    //     }
    // }

    /// <summary>
    /// Checks if the lock rotated enough, and opens the door if it is.
    /// </summary>
    void FixedUpdate()
    {
        if(tracker.position.y - 0.1f < transform.position.y)
        {
            Debug.Log("Opening");
            door.SetBool("open", true);
            a.Play();
            FindFirstObjectByType<TimeWatch>().CompareAndCancel(key.GetComponent<TemporalObject>());
            Destroy(key);
            Destroy(this.gameObject);
        }
    }
    
}
