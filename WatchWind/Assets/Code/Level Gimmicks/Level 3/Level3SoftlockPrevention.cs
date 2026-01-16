using UnityEngine;

/// <summary>
/// Prevents a situation where the player locks themseleves on one side of a door, with the weighted cubes necessary to progress being on the other side.
/// The class checks for this specific scenario and opens the door if it detects that the player is stuck.
/// </summary>
public class Level3SoftlockPrevention : MonoBehaviour
{
    /// <summary>
    /// Determines whether the player is in the affected zone.
    /// </summary>
    private bool plrInRange = true;
    /// <summary>
    /// The door to open if the prevention is triggered.
    /// </summary>
    [SerializeField]private Animator door;
    /// <summary>
    /// Determines whether the prevention is active.
    /// </summary>
    private bool preventionActive = false;
    /// <summary>
    /// Counts how many cubes are in the zone.
    /// </summary>
    private int cubecnt = 0;

    /// <summary>
    /// Updates the number of cubes and if the player is in the zone.
    /// Disables softlock prevention if the player enters the zone with a cube.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            plrInRange = true;
            if(preventionActive && cubecnt > 0)
            {
                door.SetBool("open",false);
                preventionActive = false;
            }
        }
        if(other.CompareTag("Cube"))
        {
            cubecnt++;
        }
    }

    /// <summary>
    /// Updates the number of cubes and if the player is in the zone.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            plrInRange = false;
        }
        if(other.CompareTag("Cube"))
        {
            cubecnt--;
        }
    }

    /// <summary>
    /// Activates softlock prevention if player is outside of the zone and there's a deselected cube in the zone.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerStay(Collider other)
    {
        if(!plrInRange && other.CompareTag("Cube"))
        {
            if(!other.GetComponent<TemporalObject>().IsSelected() && !door.GetBool("open"))
            {
                door.SetBool("open",true);
                preventionActive = true;
            }
        }
    }
}
