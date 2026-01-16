using UnityEngine;
using System.Collections;
using TMPro;

/// <summary>
/// Opens a door once the proper code is input.
/// </summary>
public class KeyPad : MonoBehaviour
{
    /// <summary>
    /// Current code entered by the player.
    /// </summary>
    private string p = "";
    /// <summary>
    /// GameObject showing the "incorrect" message.
    /// </summary>
    [SerializeField]private GameObject incorrect;
    /// <summary>
    /// GameObject showing the "correct" message.
    /// </summary>
    [SerializeField]private GameObject correct;
    /// <summary>
    /// Text displaying p.
    /// </summary>
    [SerializeField]private TextMeshProUGUI txt;
    /// <summary>
    /// The code that opens the door.
    /// </summary>
    [SerializeField]private string code;
    /// <summary>
    /// The door to open.
    /// </summary>
    [SerializeField]private Animator door;

    /// <summary>
    /// Calls Clear.
    /// </summary>
    void Start()
    {
        Clear();
    }

    /// <summary>
    /// Adds a number to p if it is shorter than 4 digits.
    /// <param name="x"> The digit to add.
    /// </summary>
    public void Add(int x)
    {
        if(p.Length < 4)
        {
            p += x.ToString();
            txt.text = p;
        }
    }

    /// <summary>
    /// Clears p.
    /// </summary>
    public void Clear()
    {
        p = "";
        txt.text = p;
    }

    /// <summary>
    /// Checks if the input code is correct.
    /// If it is it opens the door and shows the "correct" message.
    /// Otherwise it shows "incorrect".
    /// </summary>
    public void Submit()
    {
        if(p == code)
        {
            door.SetBool("open", true);
            correct.SetActive(true);
            Destroy(this);
        }
        else
        {
            StartCoroutine(wait());
        }
    }

    /// <summary>
    /// Turns off the "incorrect" message after a second.
    /// </summary>
    IEnumerator wait()
    {
        incorrect.SetActive(true);
        yield return new WaitForSeconds(1);
        Clear();
        incorrect.SetActive(false);
    }
}
