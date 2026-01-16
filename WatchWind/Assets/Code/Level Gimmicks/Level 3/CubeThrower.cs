using UnityEngine;
using System.Collections;

/// <summary>
/// Teleports any weighted cubes that enter the attached collider to a specified location and assigns a new velocity.
/// </summary>
public class CubeThrower : MonoBehaviour
{
    /// <summary>
    /// Position to teleport the cube to.
    /// </summary>
    [SerializeField]private Transform pos;
    /// <summary>
    /// The direction to apply the velocity in.
    /// </summary>
    [SerializeField]private Vector3 throwDir;
    /// <summary>
    /// The animator of the plate moving up and down.
    /// </summary>
    [SerializeField]private Animator anim;

    /// <summary>
    /// Starts the throw coroutine.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Cube"))
        {
            StartCoroutine(Throw(other.gameObject));
        }
    }

    /// <summary>
    /// Hides the cube out of bounds.
    /// Sets the plate to go up and throws the cube after it opens.
    /// Additionally resets the timeline on the cube to avoid issues.
    /// <param name="x"> The object to throw.
    /// </summary>
    IEnumerator Throw(GameObject x)
    {
        yield return new WaitForSeconds(1);
        x.transform.position = new Vector3(-999,-999,-999);
        anim.SetTrigger("go");
        yield return new WaitForSeconds(.2f);
        x.transform.position = pos.position;
        x.GetComponent<Rigidbody>().linearVelocity = throwDir;
        x.GetComponent<Rigidbody>().angularVelocity = new Vector3(Random.Range(0,180),Random.Range(0,180),Random.Range(0,180));
        x.GetComponent<RecordingTemporalObject>().ResetTimeline();
    }
}
