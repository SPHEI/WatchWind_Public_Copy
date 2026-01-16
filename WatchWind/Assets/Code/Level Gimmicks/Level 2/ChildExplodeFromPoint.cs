using UnityEngine;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit.Transformers;

/// <summary>
/// Handles breaking the glass box, along with the key inside, when a hammer hits it with enough force.
/// </summary>
public class ChildExplodeFromPoint : MonoBehaviour
{
    /// <summary>
    /// The non-shattered version of the box.
    /// </summary>
    [SerializeField]private GameObject cube;
    /// <summary>
    /// The non-grabbable key that is visible when the box is not broken.
    /// </summary>
    [SerializeField]private GameObject key;
    /// <summary>
    /// The shattered version of the box.
    /// </summary>
    [SerializeField]private GameObject temporalCube;
    /// <summary>
    /// The shattered key
    /// </summary>
    [SerializeField]private GameObject temporalKey;
    /// <summary>
    /// Audio source that plays the shattered sfx.
    /// </summary>
    [SerializeField]private AudioSource a;

    /// <summary>
    /// Determines whether the box can be shattered.
    /// </summary>
    private bool canGo = true;

    /// <summary>
    /// Starts the wait coroutine if the hammer's speed is sufficient.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(canGo && other.CompareTag("hammer"))
        {
            float lastMagnitude = other.GetComponent<Hammer>().GetLastVelocity().magnitude;
            Debug.Log(lastMagnitude);
            if(lastMagnitude > 0.15)
            {
                StartCoroutine(wait(other.transform.position, lastMagnitude * 128));
                canGo = false;
            }
        }
    }

    /// <summary>
    /// Shatters the box.
    /// <param name="point"> The point to simulate the impact from.
    /// <param name="mult"> Multiplier for the strength of the impact.
    /// </summary>
    IEnumerator wait(Vector3 point, float mult)
    {
        cube.SetActive(false);
        temporalCube.SetActive(true);
        temporalCube.GetComponent<RecordingTemporalObject>().Explode(point, mult);
        a.Play();
        yield return new WaitForSeconds(0.1f);
        key.SetActive(false);
        temporalKey.SetActive(true);
        temporalKey.GetComponent<RecordingTemporalObject>().Explode(point, mult);
        Destroy(this);
    }

}
