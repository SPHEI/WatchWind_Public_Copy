using UnityEngine;
using System.Collections;

/// <summary>
/// Handles logic for the clock-stopping puzzle.
/// </summary>
public class ClockStopPuzzle : MonoBehaviour
{
    /// <summary>
    /// The clocks that make up the composite temporal object.
    /// </summary>
    [SerializeField]private TemporalObject[] clocks;
    /// <summary>
    /// Selected/hovered effects of the clocks.
    /// </summary>
    [SerializeField]private GameObject[] fx;
    /// <summary>
    /// Reference to the door's animator.
    /// </summary>
    [SerializeField]private Animator door;
    /// <summary>
    /// Audio source used to play the ticking sound.
    /// </summary>
    [SerializeField]private AudioSource a;
    /// <summary>
    /// Audio source used to play the failed SFX.
    /// </summary>
    [SerializeField]private AudioSource sfxReset;
    /// <summary>
    /// Determines whether the clocks should be enabled or not.
    /// </summary>
    private bool going = false;

    /// <summary>
    /// Opens the door and resets the race.
    /// </summary>
    void Start() 
    {
        door.SetBool("open", true);
        ResetRace();
    }

    /// <summary>
    /// Resets the race.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            sfxReset.Play();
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
            StartRace();
        }
    }
    /// <summary>
    /// Starts the clocks and the ticking sound.
    /// </summary>
    void StartRace()
    {
        a.enabled = true;
        foreach(var x in clocks)
        {
            x.SetCurrentTime(0);
            x.enabled = true;
            going = true;
        }
    }

    /// <summary>
    /// Stops the ticking noise, opens the door and starts the delayPause coroutine.
    /// </summary>
    void ResetRace()
    {
        a.enabled = false;
        FindFirstObjectByType<TimeWatch>().ForceCancel();
        StartCoroutine(delayPause());
        door.SetBool("open", true);
    }
    /// <summary>
    /// Resets the clocks to the beginning, making sure their temporal object components cannot interfere.
    /// </summary>
    IEnumerator delayPause()
    {
        yield return null;
        foreach(var x in clocks)
        {
            x.SetCurrentTime(0);
        }
        yield return null;
        foreach(var x in clocks)
        {
            x.enabled = false;
        }
        foreach(var x in fx)
        {
            x.SetActive(false);
        }
    }
    /// <summary>
    /// Closes the door if the clocks reach the end.
    /// </summary>
    void Update()
    {
        if(going)
        {
            bool go = true;
            foreach(var x in clocks)
            {
                if(x.GetCurrentTime() <= 1.84f)
                {
                    go = false;
                }
            }
            if(go)
            {
                going = false;
                a.enabled = false;
                door.SetBool("open", false);
            }
        }
    }
}
