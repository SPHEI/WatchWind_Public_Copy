using UnityEngine;

/// <summary>
/// Adds the object it's attached to to DontDestroyOnLoad.
/// </summary>
public class DontDestroyOnLoad : MonoBehaviour
{
    /// <summary>
    /// Adds the object to DontDestroyOnLoad when the game starts.
    /// </summary>
    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }
}
