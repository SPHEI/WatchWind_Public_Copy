using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

/// <summary>
/// Handles the introductory sequence at the beginning of the game.
/// Sequence of 3 stages:
/// 1.Calibration - waits for the calibrator to disappear.
/// 2.Pairing - waits for the watch to be paired.
/// 3.Options menu - waits for the player to open the menu.
/// On each stage this class turns on the appropriate text message.
/// After stage 3 it loads SampleScene.
/// </summary>
public class Tutorial : MonoBehaviour
{
    /// <summary>
    /// References to text objects used to tell the player what to do.
    /// </summary>
    [SerializeField]private TextMeshProUGUI[] txts;

    /// <summary>
    /// Reference to the Time Watch.
    /// </summary>
    [SerializeField]private TimeWatch watch;
    /// <summary>
    /// Reference to the calibrator object.
    /// </summary>
    [SerializeField]private GameObject calibrator;
    /// <summary>
    /// Reference to the player's options menu.
    /// </summary>
    [SerializeField]private OptionsMenu menu;

    /// <summary>
    /// Stores which point in the tutorial the player is on.
    /// </summary>
    [SerializeField]private int currentStage = 0;

    /// <summary>
    /// This function checks for the conditions required to move on to the next stage of the tutorial.
    /// </summary>
    void Update()
    {
        switch(currentStage)
        {
            case 0:
            if(!calibrator.activeSelf)
            {
                currentStage = 1;
                StartCoroutine(fadeIn(txts[1]));
                StartCoroutine(fadeOut(txts[0]));
            }
            break;

            case 1:
            if(watch.IsPaired())
            {
                currentStage = 2;
                StartCoroutine(fadeIn(txts[2]));
                StartCoroutine(fadeOut(txts[1]));
            }
            break;

            case 2:
            if(menu.IsOpen())
            {
                currentStage = 3;
                StartCoroutine(fadeIn(txts[3]));
                StartCoroutine(fadeOut(txts[2]));
                StartCoroutine(wait());
            }
            break;
            default:
            break;
        }
    }

    /// <summary>
    /// Adds a short delay before loading the next stage.
    /// </summary>
    IEnumerator wait()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene("SampleScene", LoadSceneMode.Single);
    }

    /// <summary>
    /// Fades a text object in over the course of a second.
    /// </summary>
    IEnumerator fadeIn(TextMeshProUGUI txt)
    {
        float f = 0;
        while(f < 1)
        {
            f += Time.deltaTime;
            txt.color = new Color(1,1,1,f);
            yield return null;
        }
        txt.color = new Color(1,1,1,1);
    }
    /// <summary>
    /// Fades a text object out over the course of a second.
    /// </summary>
    IEnumerator fadeOut(TextMeshProUGUI txt)
    {
        float f = 1;
        while(f > 0)
        {
            f -= Time.deltaTime;
            txt.color = new Color(1,1,1,f);
            yield return null;
        }
        txt.color = new Color(1,1,1,0);
    }
}
