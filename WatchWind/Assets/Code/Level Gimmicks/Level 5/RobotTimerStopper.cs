using UnityEngine;

/// <summary>
/// Stops the robot's timer when it enters the end zone.
/// </summary>
public class RobotTimerStopper : MonoBehaviour
{
    /// <summary>
    /// The animator for the timer.
    /// </summary>
    [SerializeField]private Animator anim;
    /// <summary>
    /// The timer's audio source.
    /// </summary>
    [SerializeField]private AudioSource a;

    /// <summary>
    /// Stops the timer and the sound.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Robot"))
        {
            anim.speed = 0f;
            a.enabled = false;
        }
    }
}
