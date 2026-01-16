using UnityEngine;

/// <summary>
/// Activates the temporal object part of a burning key once the chest that contains it is opened.
/// </summary>
public class ActivateKeyOnOpen : MonoBehaviour
{
    /// <summary>
    /// The key to activate.
    /// </summary>
    [SerializeField]TemporalObject key;

    /// <summary>
    /// Activates the key once the lid of the chest achieves a specific rotation.
    /// </summary>
    void Update()
    {
        if(transform.localEulerAngles.x > 270)
        {
            key.enabled = true;
            Destroy(this);
        }
    }
}
