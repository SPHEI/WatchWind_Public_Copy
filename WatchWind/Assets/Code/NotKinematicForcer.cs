using UnityEngine;

/// <summary>
/// Forces a rigidbody to not be kinematic.
/// </summary>
public class NotKinematicForcer : MonoBehaviour
{
    /// <summary>
    /// If rigidbody is detected as kinematic it changes it to non-kinematic.
    /// </summary>
    void FixedUpdate()
    {
        if(GetComponent<Rigidbody>().isKinematic == true)
        {
            GetComponent<Rigidbody>().isKinematic = false;
        }
    }
}
