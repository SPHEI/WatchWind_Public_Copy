using UnityEngine;

/// <summary>
/// Activates a game object when a player enters the attached collider. Can optionally play a sound effect.
/// </summary>
public class OnPlayerEnterActivator : MonoBehaviour
{
    /// <summary>
    /// The game object to activate.
    /// </summary>
    [SerializeField]private GameObject toActivate;
    /// <summary>
    /// The sound effect to play.
    /// </summary>
    [SerializeField]private AudioSource a;

    /// <summary>
    /// Ensures the object to activate is deactivated at start.
    /// </summary>
    private void Awake() 
    {
        toActivate.SetActive(false);
    }
    /// <summary>
    /// Activates the game object and plays a sound effect.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            toActivate.SetActive(true);
            a?.Play();
            Destroy(this);
        }
    }
}
