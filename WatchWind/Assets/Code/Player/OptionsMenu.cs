using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using TMPro;

/// <summary>
/// Handles opening the options menu, visuals, and saving the desired settings.
/// The functions are called mainly by the UI components of the menu itself.
/// </summary>
public class OptionsMenu : MonoBehaviour
{
    /// <summary>
    /// The button used to open the menu on the left controller.
    /// </summary>
    [SerializeField]private XRInputButtonReader optionsLeft = new XRInputButtonReader("Options");
    /// <summary>
    /// The button used to open the menu on the right controller.
    /// </summary>
    [SerializeField]private XRInputButtonReader optionsRight = new XRInputButtonReader("Options");

    /// <summary>
    /// Reference to the player's transform.
    /// </summary>
    [SerializeField]private Transform player;

    /// <summary>
    /// The slider used for controlling all audio volume.
    /// </summary>
    [SerializeField]private Slider allSlider;
    /// <summary>
    /// The slider used for controlling music volume.
    /// </summary>
    [SerializeField]private Slider musicSlider;
    /// <summary>
    /// The slider used for controlling SFX volume.
    /// </summary>
    [SerializeField]private Slider sfxSlider;

    /// <summary>
    /// Reference to the text showing the value of allSlider.
    /// </summary>
    [SerializeField]private TextMeshProUGUI allTxt;
    /// <summary>
    /// Reference to the text showing the value of musicSlider.
    /// </summary>
    [SerializeField]private TextMeshProUGUI musicTxt;
    /// <summary>
    /// Reference to the text showing the value of sfxSlider.
    /// </summary>
    [SerializeField]private TextMeshProUGUI sfxTxt;

    /// <summary>
    /// Reference to the dropdown used for selecting the graphics quality.
    /// </summary>
    [SerializeField]private TMP_Dropdown quality;

    /// <summary>
    /// Reference to the audio mixer. Used for adjusting audio.
    /// </summary>
    [SerializeField]private AudioMixer audioMixer;

    /// <summary>
    /// Reference to the calibration game object.
    /// </summary>
    [SerializeField]private GameObject calibration;

    /// <summary>
    /// Determines whether the menu is open or not.
    /// </summary>
    private bool open = false;

    /// <summary>
    /// Returns the value of open.
    /// </summary>
    public bool IsOpen()
    {
        return open;
    }

    /// <summary>
    /// Checks if there are saved settings in PlayerPrefs. If yes, sets the correct values.
    /// </summary>
    void Start()
    {
        DontDestroyOnLoad(this.gameObject);
        if(PlayerPrefs.HasKey("Quality"))
        {
            quality.value = PlayerPrefs.GetInt("Quality");
        }
        if(PlayerPrefs.HasKey("Master"))
        {
            allSlider.value = PlayerPrefs.GetFloat("Master");
        }
        else
        {
            allSlider.value = 1;
        }
        if(PlayerPrefs.HasKey("Music"))
        {
            musicSlider.value = PlayerPrefs.GetFloat("Music");
        }
        else
        {
            musicSlider.value = 1;
        }
        if(PlayerPrefs.HasKey("Sfx"))
        {
            sfxSlider.value = PlayerPrefs.GetFloat("Sfx");
        }
        else
        {
            sfxSlider.value = 1;
        }

        UpdateAll();
        UpdateMusic();
        UpdateSfx();
        ChangeQuality();
    }
    

    /// <summary>
    /// Opens/Closes the menu when either of the buttons is pressed.
    /// </summary>
    void Update()
    {
        if((optionsLeft.ReadIsPerformed() || optionsRight.ReadIsPerformed()))
        {
            if(open)
            {
                open = false;
                transform.position = new Vector3(0,-999,0);
            }
            else
            {
                open = true;
                transform.position = player.position;
                transform.rotation = player.rotation;
            }

        }
    }

    /// <summary>
    /// Updates the volume of all audio based on allSlider and saves the setting.
    /// </summary>
    public void UpdateAll()
    {
        allTxt.text = ((int)(allSlider.value * 100)).ToString();
        audioMixer.SetFloat("Master", Mathf.Log10(allSlider.value) * 20);
        PlayerPrefs.SetFloat("Master", allSlider.value);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Updates the volume of music based on musicSlider and saves the setting.
    /// </summary>
    public void UpdateMusic()
    {
        musicTxt.text = ((int)(musicSlider.value * 100)).ToString();
        audioMixer.SetFloat("Music", Mathf.Log10(musicSlider.value) * 20);
        PlayerPrefs.SetFloat("Music", musicSlider.value);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Updates the volume of sfx based on sfxSlider and saves the setting.
    /// </summary>
    public void UpdateSfx()
    {
        sfxTxt.text = ((int)(sfxSlider.value * 100)).ToString();
        audioMixer.SetFloat("Sfx", Mathf.Log10(sfxSlider.value) * 20);
        PlayerPrefs.SetFloat("Sfx", sfxSlider.value);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Turns the calibration object on and positions it in front of the player.
    /// Closes the menu afterwards.
    /// </summary>
    public void Recalibrate()
    {
        calibration.SetActive(false); //Workaround
        calibration.transform.position = transform.position;
        calibration.transform.rotation = transform.rotation;
        calibration.SetActive(true);

        open = false;
        transform.position = new Vector3(0,-999,0);
    }

    /// <summary>
    /// Sets the graphics quality and saves the setting.
    /// </summary>
    public void ChangeQuality()
    {
        QualitySettings.SetQualityLevel(quality.value,false);
        PlayerPrefs.SetInt("Quality", quality.value);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Closes the application.
    /// </summary>
    public void QuitGame()
    {
        Application.Quit();
    }
}
