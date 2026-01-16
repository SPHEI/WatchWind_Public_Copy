using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

/// <summary>
/// Handles animating the hand of the player based on their controller input.
/// It does so by rotating the individual parts of the hand, specifically the fingers.
/// </summary>
public class HandsAnimator : MonoBehaviour
{

    /// <summary>
    /// The poke interactor game object.
    /// </summary>
    [SerializeField]private GameObject poke;
    /// <summary>
    /// Stores the transforms controlled by the trigger input.
    /// </summary>
    [Header("Trigger")]
    [SerializeField]private Transform[] triggerTransforms;
    /// <summary>
    /// Stores the min and max rotations the triggerTransforms should reach.
    /// </summary>
    [SerializeField]private Vector2[] triggerRanges;
    /// <summary>
    /// Trigger input for the hand.
    /// </summary>
    [SerializeField]private XRInputValueReader<float> triggerInput = new XRInputValueReader<float>("Trigger");

    /// <summary>
    /// Stores the transforms controlled by the grip input.
    /// </summary>
    [Header("Grip")]
    [SerializeField]private Transform[] gripTransforms;
    /// <summary>
    /// Stores the min and max rotations the gripTransforms should reach.
    /// </summary>
    [SerializeField]private Vector2[] gripRanges;
    /// <summary>
    /// Grip input for the hand.
    /// </summary>
    [SerializeField]private XRInputValueReader<float> gripInput = new XRInputValueReader<float>("Grip");

    /// <summary>
    /// Enables direct action if mode is used on the inputs.
    /// </summary>
    void OnEnable()
    {
        if (gripTransforms.Length == 0 || triggerTransforms.Length == 0)
        {
            enabled = false;
            Debug.LogWarning($"Controller Animator component missing references on {gameObject.name}", this);
            return;
        }

        triggerInput?.EnableDirectActionIfModeUsed();
        gripInput?.EnableDirectActionIfModeUsed();
    }

    /// <summary>
    /// Disables direct action if mode is used on the inputs.
    /// </summary>
    void OnDisable()
    {
        triggerInput?.DisableDirectActionIfModeUsed();
        gripInput?.DisableDirectActionIfModeUsed();
    }

    /// <summary>
    /// Sets the rotations of the fingers based on the inputs.
    /// </summary>
    void Update()
    {
        if (triggerInput != null)
        {
            var triggerVal = triggerInput.ReadValue();
            poke.SetActive(triggerVal < 0.1);
            for(int i = 0;i < triggerTransforms.Length; i++)
            {
                var euler = triggerTransforms[i].localEulerAngles;
                euler.x = Mathf.Lerp(triggerRanges[i].x, triggerRanges[i].y, triggerVal);
                triggerTransforms[i].localRotation = Quaternion.Euler(euler);
            }
        }

        if (gripInput != null)
        {
            var gripVal = gripInput.ReadValue();
            for(int i = 0;i < gripTransforms.Length; i++)
            {
                var euler = gripTransforms[i].localEulerAngles;
                euler.x = Mathf.Lerp(gripRanges[i].x, gripRanges[i].y, gripVal);
                gripTransforms[i].localRotation = Quaternion.Euler(euler);
            }
        }
    }

}
