using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

/// <summary>
/// Calibrates the watch to the player's hand.
/// Does so by setting the correct hand as the watch's parent.
/// When the object is turned on it makes the watch its own child and moves it to the right position for pairing.
/// </summary>
public class WatchCalibrator : MonoBehaviour
{
    /// <summary>
    /// Reference to the Time Watch.
    /// </summary>
    [SerializeField]private TimeWatch watch;

    /// <summary>
    /// The input for the calibration button on the left controller.
    /// </summary>
    [SerializeField]XRInputButtonReader calibrateLeft = new XRInputButtonReader("Calibrate");
    /// <summary>
    /// The input for the calibration button on the right controller.
    /// </summary>
    [SerializeField]XRInputButtonReader calibrateRight = new XRInputButtonReader("Calibrate");

    /// <summary>
    /// Reference to the transform of the left hand.
    /// </summary>
    [SerializeField]private Transform leftHand;
    /// <summary>
    /// Reference to the transform of the right hand.
    /// </summary>
    [SerializeField]private Transform rightHand;

    /// <summary>
    /// Adds the object to DontDestroyOnLoad.
    /// </summary>
    void Start()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    /// <summary>
    /// Aligns the watch's position to the calibration UI.
    /// </summary>
    void OnEnable()
    {
        watch.transform.parent = transform;
        watch.transform.localPosition = new Vector3(0,-0.1f,0.4f);
        watch.transform.localRotation = Quaternion.Euler(0,270,0);
    } 

    /// <summary>
    /// Checks if either of the calibration buttons has been pressed.
    /// Once a button is pressed it assigns the correct hand as the watch's parent and ends calibration.
    /// </summary>
    void Update()
    {
        if(calibrateLeft.ReadIsPerformed())
        {
            watch.transform.parent = leftHand;
            this.gameObject.SetActive(false);
        }
        if(calibrateRight.ReadIsPerformed())
        {
            watch.transform.parent = rightHand;
            this.gameObject.SetActive(false);
        }
    }
}
