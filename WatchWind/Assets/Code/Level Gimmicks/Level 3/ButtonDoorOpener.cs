using UnityEngine;

/// <summary>
/// Opens/closes a door when a weighted cube is put on/taken off.
/// </summary>
public class ButtonDoorOpener : MonoBehaviour
{
    /// <summary>
    /// The cube's animator.
    /// </summary>
    [SerializeField]private Animator anim;
    /// <summary>
    /// Door controlled by the button.
    /// </summary>
    [SerializeField]private Animator door;
    /// <summary>
    /// Sound effect that plays when the cube is pressed.
    /// </summary>
    [SerializeField]private AudioSource sfxOn;
    /// <summary>
    /// Sound effect that plays when the cube is de-pressed.
    /// </summary>
    [SerializeField]private AudioSource sfxOff;

    /// <summary>
    /// Presses the button and opens the door.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Cube"))
        {
            sfxOn.Play();
            anim.SetBool("on", true);
            door.SetBool("open", true);
        }
    }

    /// <summary>
    /// Presses the button and opens the door.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerStay(Collider other) {
        if(other.CompareTag("Cube"))
        {
            anim.SetBool("on", true);
            door.SetBool("open", true);
        }
    }

    /// <summary>
    /// De-presses the button and closes the door.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Cube"))
        {
            sfxOff.Play();
            anim.SetBool("on", false);
            door.SetBool("open", false);
        }
    }
}
