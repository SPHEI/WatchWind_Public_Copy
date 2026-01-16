using UnityEngine;

/// <summary>
/// Adds important objects to DontDestroyOnLoad when the game starts.
/// Needed because these objects are not visible in the editor, and so DontDestroyOnLoad can't be attached to them.
/// </summary>
public class AddDontDestroyOnStart : MonoBehaviour
{
    /// <summary>
    /// Stores whether the teleport reticle has been discovered.
    /// </summary>
    private bool found = false;

    /// <summary>
    /// Adds important objects to DontDestroyOnLoad when the game starts.
    /// </summary>
    void Start()
    {
        DontDestroyOnLoad(GameObject.Find("XRInteractionManager"));
        DontDestroyOnLoad(GameObject.Find("Gaze Snap Volume"));
    }

    /// <summary>
    /// If a teleport reticle is found, it is added to DontDestroyOnLoad.
    /// </summary>
    void FixedUpdate()
    {
        if(!found)
        {
            if(GameObject.Find("Directional Teleport Reticle(Clone)") != null)
            {
                DontDestroyOnLoad(GameObject.Find("Directional Teleport Reticle(Clone)"));
                found = true;
            }
        }
    }
}
