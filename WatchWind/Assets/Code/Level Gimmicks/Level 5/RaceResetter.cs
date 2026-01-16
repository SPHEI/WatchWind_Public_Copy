using UnityEngine;
using System.Collections;

/// <summary>
/// Handles resetting the race with the robot.
/// </summary>
public class RaceResetter : MonoBehaviour
{
    /// <summary>
    /// The animator of the robot's timer.
    /// </summary>
    [SerializeField]private Animator robotAnim;
    /// <summary>
    /// The player's timer.
    /// </summary>
    [SerializeField]private TemporalObject playerClock;
    /// <summary>
    /// Selected/hover effects of the player's timer.
    /// </summary>
    [SerializeField]private GameObject[] fx;
    /// <summary>
    /// The robot's controller.
    /// </summary>
    [SerializeField]private RobotController robot;

    /// <summary>
    /// The audio sources for both timers.
    /// </summary>
    [SerializeField]private AudioSource[] clocks;

    /// <summary>
    /// Calls ResetRace.
    /// </summary>
    void Start()
    {
        ResetRace();
    }

    /// <summary>
    /// Stops audio of the clocks, tells the robot to go back to the start, and deselects any temporal objects the player may have selected.
    /// </summary>
    void ResetRace()
    {
        foreach(var x in clocks)
        {
            x.enabled = false;
        }
        var info = robotAnim.GetCurrentAnimatorClipInfo(0);
        robotAnim.Play(info[0].clip.name, 0, 0);
        robotAnim.speed = 0;
        StartCoroutine(delayPause());
        robot.goToEnd = false;
        FindFirstObjectByType<TimeWatch>().ForceCancel();
    }

    /// <summary>
    /// A delay used to ensure the temporal object won't mess with the time being reset on the clock.
    /// </summary>
    IEnumerator delayPause()
    {
        yield return null;
        playerClock.SetCurrentTime(0);
        yield return null;
        playerClock.enabled = false;
        foreach(var x in fx)
        {
            x.SetActive(false);
        }
        var info = playerClock.GetComponent<Animator>().GetCurrentAnimatorClipInfo(0);
        playerClock.GetComponent<Animator>().Play(info[0].clip.name, 0, 0);
    }

    /// <summary>
    /// Resets the race.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            GetComponent<AudioSource>()?.Play();
            ResetRace();
        }
    }

    /// <summary>
    /// Starts the race.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            foreach(var x in clocks)
            {
                x.enabled = true;
            }
            playerClock.SetCurrentTime(0);
            playerClock.enabled = true;
            robot.goToEnd = true;
            robotAnim.speed = 1;
        }
    }
}
