using UnityEngine;
/// <summary>
/// Provides an interface for animations to play sounds.
/// </summary>
public class AudioPlayerForAnim : MonoBehaviour
{
    /// <summary>
    /// A list of audio sources.
    /// </summary>
    [SerializeField]private AudioSource[] x;
    /// <summary>
    /// Plays the sound.
    /// <param name="i"> The id of the audio to play.
    /// </summary>
    public void Play(int i)
    {
        x[i].Play();
    }
}
