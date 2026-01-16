using UnityEngine;

/// <summary>
/// Flashes a slowly fading light.
/// </summary>
public class FlashingLight : MonoBehaviour
{
    /// <summary>
    /// Determined whether the light should flash.
    /// </summary>
    public bool go = true;
    /// <summary>
    /// Strength of the flash.
    /// </summary>
    private float strength;
    /// <summary>
    /// The mesh renderer of which the material will be adjusted.
    /// </summary>
    private MeshRenderer mesh;
    /// <summary>
    /// Stores whether go was false last frame.
    /// </summary>
    private bool wasFalse = false;
    /// <summary>
    /// Notes that randomly play when the object flashes.
    /// </summary>
    [SerializeField]private AudioSource[] audios;

    /// <summary>
    /// Gets references.
    /// </summary>
    void Start()
    {
        mesh = GetComponent<MeshRenderer>();
        audios = GetComponents<AudioSource>();
    }
    /// <summary>
    /// If go is true the light flashes.
    /// Otherwise it slowly dims.
    /// </summary>
    void FixedUpdate()
    {
        if(go && wasFalse)
        {
            strength = 15; 
            if(audios.Length > 0)
            {
                audios[Random.Range(0,audios.Length-1)].Play();
            }
            wasFalse = false;
        }
        if(!go){wasFalse = true;}
        MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
        propertyBlock.SetFloat("_Strength", strength);
        mesh.SetPropertyBlock(propertyBlock);
        strength *=  0.975f;
    }
}
