using UnityEngine;
using System.Collections;

/// <summary>
/// Handles the end zone of the race with the robot.
/// </summary>
public class RaceDoorOpener : MonoBehaviour
{
    /// <summary>
    /// Reference to the player's timer.
    /// </summary>
    [SerializeField]private SquareClockVisuals player;
    /// <summary>
    /// Reference to the robot's timer.
    /// </summary>
    [SerializeField]private SquareClockVisuals robot;
    /// <summary>
    /// Reference to the door's animator.
    /// </summary>
    [SerializeField]private Animator door;
    /// <summary>
    /// Selected/hover effects of the player's timer.
    /// </summary>
    [SerializeField]private GameObject[] fx;
    /// <summary>
    /// Audio source for the timer.
    /// </summary>
    [SerializeField]private AudioSource sfxTimer;
    /// <summary>
    /// Audio source used to play the failed SFX.
    /// </summary>
    [SerializeField]private AudioSource sfxFailed;
    /// <summary>
    /// Audio source used to play the success SFX.
    /// </summary>
    [SerializeField]private AudioSource sfxSuccess;

    /// <summary>
    /// Deselects any temporal objects the player may have selected.
    /// Starts the wait coroutine.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            sfxTimer.enabled = false;
            StartCoroutine(wait());
            player.GetComponent<TemporalObject>().enabled = false;
            foreach(var x in fx)
            {
                x.SetActive(false);
            }
            FindFirstObjectByType<TimeWatch>().ForceCancel();
        }
    }

    /// <summary>
    /// Delays for a frame, then checks if the player won the race.
    /// If the player won the door opens and sfxSuccess is played, otherwise sfxFailed is played.
    /// </summary>
    IEnumerator wait()
    {
        yield return null;
        Debug.Log(player.t.ToString() +  " " + robot.t.ToString());
        if(player.t < robot.t)
        {
            sfxSuccess.Play();
            door.SetBool("open", true);
            Destroy(this);
        }
        else
        {
            sfxFailed.Play();
        }
    }

}
