using UnityEngine;
/// <summary>
/// Moves a platform in a specified direction depending on the state of the connected lever.
/// </summary>
public class MovingPlatform : MonoBehaviour
{
    /// <summary>
    /// Lever that determines the direction of movement.
    /// </summary>
    [SerializeField]private Lever lever;
    /// <summary>
    /// Audio source playing the platform's sfx.
    /// </summary>
    [SerializeField]private AudioSource a;
    /// <summary>
    /// Reference to the rigidbody of the object.
    /// </summary>
    private Rigidbody rb;
    /// <summary>
    /// The position of rb last engine tick.
    /// </summary>
    private Vector3 lastPos;
    /// <summary>
    /// Reference to the player's character controller.
    /// </summary>
    private CharacterController plr;
    /// <summary>
    /// Gets the reference to the rigidbody.
    /// </summary>
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    /// <summary>
    /// Sets plr.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            plr = other.GetComponent<CharacterController>();
        }
    }
    /// <summary>
    /// Sets plr to null.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            plr = null;
        }
    }

    /// <summary>
    /// Moves a platform in a specified direction depending on the state of the connected lever.
    /// Additionally moves the player if they're on the platform and adjusts the volume of the audio.
    /// </summary>
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(lever.IsOn() ? 3 : -3, 0, 0);
        if(plr != null)
        {
            plr.Move((rb.position - lastPos));
        }
        a.volume = ((rb.position - lastPos).magnitude * 100) / 6 + 0.1f;
        lastPos = rb.position;
    }
}
