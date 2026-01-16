using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

/// <summary>
/// Handles communications with the smartwatch app, and controlls temporal objects.
/// Creates 2 threads, one to listen for broadcasts and one to handle comms.
/// Once a broadcast is discovered the communication begins.
/// The class interprets messages and runs functions such as shooting, cancelling, and adjusting time.
/// </summary>
public class TimeWatch : MonoBehaviour
{
    /// <summary>
    /// Reference to the time slider on the watch.
    /// </summary>
    [SerializeField]private Slider slider;
    /// <summary>
    /// Reference to the text on the button on the watch.
    /// </summary>
    [SerializeField]private TextMeshProUGUI shootText;
    /// <summary>
    /// Reference to the button on the watch.
    /// </summary>
    [SerializeField]private Image shootImage;
    /// <summary>
    /// Reference to the text displaying the selected point in time.
    /// </summary>
    [SerializeField]private TextMeshProUGUI timeText;
    /// <summary>
    /// Reference to the object with the UI for when the watch is not connected.
    /// </summary>
    [SerializeField]private GameObject notConnected;
    /// <summary>
    /// Reference to the text on the notConnected UI.
    /// </summary>
    [SerializeField]private TextMeshProUGUI notConnectedText;

    /// <summary>
    /// Reference to a pointer dot that tells the player where they're aiming.
    /// </summary>
    [SerializeField]private GameObject pointer;
    /// <summary>
    /// Currently selected temporal object.
    /// </summary>
    [SerializeField]private TemporalObject currentObject;
    /// <summary>
    /// Value of currentObject last frame.
    /// </summary>
    private TemporalObject lastCurrentObject;
    /// <summary>
    /// Line renderer used to draw the ray shooting out of the watch.
    /// </summary>
    [SerializeField]private LineRenderer r;

    /// <summary>
    /// Reference to the shoot SFX audio source.
    /// </summary>
    [SerializeField]private AudioSource sfxShoot;
    /// <summary>
    /// Reference to the select SFX audio source.
    /// </summary>
    [SerializeField]private AudioSource sfxSelect;
    /// <summary>
    /// Reference to the deselect SFX audio source.
    /// </summary>
    [SerializeField]private AudioSource sfxDeselect;

    /// <summary>
    /// Stores whether the game is connected to the smartwatch or not.
    /// </summary>
    private bool paired = false;
    /// <summary>
    /// Stores the thread that handles communicating with the watch.
    /// </summary>
    private Thread clientThread;

    /// <summary>
    /// Used to signal that the client thread wants the main thread to shoot.
    /// </summary>
    private bool threadWantsToShoot = false;
    /// <summary>
    /// Used to signal to the client thread that the game deselected a temporal object.
    /// </summary>
    private bool gameWantsToCancel = false;

    /// <summary>
    /// UDP client used for listening to broadcasts.
    /// </summary>
    private UdpClient udpClient;
    /// <summary>
    /// Determines whether the game should listen for broadcasts.
    /// </summary>
    private bool running = false;
    /// <summary>
    /// Stores the thread that handles listening for broadcasts.
    /// </summary>
    private Thread listenThread;
    
    /// <summary>
    /// Stores the ip address of the smartwatch.
    /// </summary>
    private IPAddress ip;

    /// <summary>
    /// Used to signal to the threads that the program is shutting down.
    /// </summary>
    private bool gameQuitting = false;

    /// <summary>
    /// Middleman that tells the main thread if notConnected should be enabled.
    /// </summary>
    private bool shouldNotConnectedBeActive = true;
    /// <summary>
    /// Middleman that tells the main thread what text should be in notConnectedText.
    /// </summary>
    private string notConnectedTextValue = "Not Connected";
    /// <summary>
    /// Middleman that tells the main thread if slider should be enabled.
    /// </summary>
    private bool shouldSliderBeActive = false;
    /// <summary>
    /// The actual value passed to the slider. Used for smoothing.
    /// </summary>
    private float currentActualSliderValue = 0.0f;
    /// <summary>
    /// Middleman that tells the main thread what the value of the slider should be.
    /// </summary>
    private float currentSliderValue = 0.0f;
    /// <summary>
    /// Middleman that tells the main thread what text should be in shootText.
    /// </summary>
    private string currentShootText = "Shoot";
    /// <summary>
    /// Middleman that tells the main thread what text should be in timeText.
    /// </summary>
    private string currentTimeText = "-00.00s";

    /// <summary>
    /// Calls StartListening().
    /// </summary>
    void Start()
    {
        StartListening();
    }

    /// <summary>
    /// Returns whether the watch is paired or not.
    /// <returns>The value of paired.
    /// </summary>
    public bool IsPaired()
    {
        return paired;
    }

    /// <summary>
    /// Starts a new thread running the ListenLoop function and stores it in listenThread.
    /// </summary>
    public void StartListening()
    {
        if(!gameQuitting)
        {
            notConnectedTextValue = "Listening";
            Debug.Log("Starting to listen for broadcasts");
            if (running) return;
            running = true;
            listenThread = new Thread(ListenLoop);
            listenThread.IsBackground = true;
            listenThread.Start();
        }
    }

    /// <summary>
    /// Stops the listenThread and closes the udpClient.
    /// </summary>
    public void StopListening()
    {
        running = false;
        udpClient?.Close();
        listenThread?.Abort();
    }

    /// <summary>
    /// Starts a udpClient on the port 8888, and begins listening for broadcasts. 
    /// Once the broadcast from the smartwatch is discovered, it saves the ip and starts the clientThread with the StartConnection function.
    /// </summary>
    private void ListenLoop()
    {
        try
        {
            udpClient = new UdpClient(8888);
            udpClient.EnableBroadcast = true;

            IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 8888);

            while (running)
            {
                byte[] data = udpClient.Receive(ref remoteEP);
                string message = Encoding.UTF8.GetString(data);

                Debug.Log($"UDP Broadcast from {remoteEP.Address}: {message}");

                if(message == "WatchAppForUnityGame")
                {
                    notConnectedTextValue = "Watch Found!";
                    ip = remoteEP.Address;
                    clientThread = new Thread(() => StartConnection(ip));
                    clientThread.Start();
                    StopListening();
                }
            }
        }
        catch (SocketException ex)
        {
            Debug.LogError("UDP listener stopped: " + ex.Message);
        }
        Debug.Log("Listen Stopped");
    }

    /// <summary>
    /// Updates currentTimeText.
    /// </summary>
    void SetCurrentTimeText()
    {
        currentTimeText = "-" + (currentObject.GetMaxTime() - currentObject.GetTargetCurrentTime()).ToString("00.00") + "s";
    }

    /// <summary>
    /// Updates the visuals of the wath using the middleman variables and plays sound effects when needed. 
    /// Additionally handles checking the threadWantsToShoot variable.
    /// </summary>
    void Update()
    {
        if(currentActualSliderValue != currentSliderValue)
        {
            currentActualSliderValue += (currentSliderValue - currentActualSliderValue) * 10 * Time.deltaTime;
        }
        shootText.text = currentShootText;
        timeText.text = currentTimeText;
        slider.value = currentActualSliderValue;
        notConnectedText.text = notConnectedTextValue;
        notConnected.SetActive(shouldNotConnectedBeActive);
        slider.gameObject.SetActive(shouldSliderBeActive);
        timeText.gameObject.SetActive(shouldSliderBeActive);
        if(threadWantsToShoot)
        {
            Shoot(false);
            threadWantsToShoot = false;
        }
        else
        {
            Shoot(true);
        }

        if(lastCurrentObject != currentObject)
        {
            if(lastCurrentObject == null)
            {
                sfxSelect.Play();
            }
            else
            {
                sfxDeselect.Play();
            }
        }

        lastCurrentObject = currentObject;
    }

    /// <summary>
    /// Starts the TCP client and attempts to connect to the watch. 
    /// Once connected it begins communications with the smartwatch. 
    /// Depending on the command, it changes the middleman variables accordingly and sets threadWantsToShoot if necessary.
    /// <param name="ip"> The ip to connect to.
    /// </summary>
    async void StartConnection(IPAddress ip)
    {
        try
        {       
            Debug.Log("Connecting to server...");

            using (TcpClient client = new TcpClient())
            {
                notConnectedTextValue = "Trying To Connect...";
                client.Connect(ip, 5050);
                Debug.Log("Connected!");
                notConnectedTextValue = "Connected!";

                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream))
                {
                    string message;
                    while (!gameQuitting && (message = await reader.ReadLineAsync()) != null)
                    {
                        //Debug.Log("Received: " + message);

                        string response;
                        byte[] responseBytes;


                        switch(message)
                        {
                            case "hewwo":
                                Debug.Log("PAIRED");
                                paired = true;
                                response = ":3\n";
                                responseBytes = Encoding.UTF8.GetBytes(response);
                                stream.Write(responseBytes, 0, responseBytes.Length);
                                Debug.Log("Response sent.");
                                shouldNotConnectedBeActive = false;
                                break;
                            case "Shoot":
                                if(currentObject != null && currentObject.IsSelected())
                                {
                                    currentShootText = "Cancel";
                                    shouldSliderBeActive = true;
                                    currentSliderValue = currentObject.GetTargetCurrentTime() / (currentObject.GetMaxTime() - currentObject.GetMinTime());
                                    SetCurrentTimeText();

                                    response = "Select " + (currentObject.GetTargetCurrentTime() / (currentObject.GetMaxTime() - currentObject.GetMinTime())).ToString();
                                    responseBytes = Encoding.UTF8.GetBytes(response);
                                    stream.Write(responseBytes, 0, responseBytes.Length);
                                    Debug.Log("Response sent.");
                                    break;
                                }
                                threadWantsToShoot = true;
                                var saveCurrentObject = currentObject;
                                while(threadWantsToShoot)
                                {Thread.Sleep(1);}
                                if(currentObject != saveCurrentObject && currentObject != null)
                                {
                                    currentObject.SetSelected(true);
                                    currentShootText = "Cancel";
                                    shouldSliderBeActive = true;
                                    currentSliderValue = currentObject.GetTargetCurrentTime() / (currentObject.GetMaxTime() - currentObject.GetMinTime());
                                    SetCurrentTimeText();

                                    response = "Select " + (currentObject.GetTargetCurrentTime() / (currentObject.GetMaxTime() - currentObject.GetMinTime())).ToString();
                                    responseBytes = Encoding.UTF8.GetBytes(response);
                                    stream.Write(responseBytes, 0, responseBytes.Length);
                                    Debug.Log("Response sent.");
                                }
                                break;
                            case "Cancel":
                                if(currentObject != null)
                                {
                                    currentObject.SetSelected(false);
                                    currentObject = null;
                                }
                                currentShootText = "Shoot";
                                shouldSliderBeActive = false;

                                response = "Deselect\n";
                                responseBytes = Encoding.UTF8.GetBytes(response);
                                stream.Write(responseBytes, 0, responseBytes.Length);
                                Debug.Log("Response sent.");
                                break;
                        }
                        if(message.Substring(0,5) == "Time:")
                        {
                            Debug.Log(message.Substring(6));
                            if(currentObject != null)
                            {
                                float newTime = float.Parse(message.Substring(6), CultureInfo.InvariantCulture.NumberFormat);
                                currentObject.SetTargetCurrentTime((currentObject.GetMaxTime() - currentObject.GetMinTime()) * newTime + currentObject.GetMinTime());
                                currentSliderValue = newTime;
                                SetCurrentTimeText();
                            }
                        }
                        if(gameWantsToCancel)
                        {
                            response = "Deselect\n";
                            responseBytes = Encoding.UTF8.GetBytes(response);
                            stream.Write(responseBytes, 0, responseBytes.Length);
                            Debug.Log("Response sent.");
                            gameWantsToCancel = false;
                        }
                    }
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Server error: " + e.Message); 
        }
        finally
        {
            paired = false;
            shouldNotConnectedBeActive = true;
            notConnectedTextValue = "Not Connected";
            StartListening();
        }
    }
    /// <summary>
    /// Fires a ray from the watch. If it hits a temporal object it will do one of two things. 
    /// If hover is set to true, then the function will call SetHovered on the object. 
    /// If it is false, then it will select the temporal object. 
    /// The ray itself is visualized only if hover is false.
    /// <param name="hover"> Defines the mode of the ray.
    /// </summary>
    void Shoot(bool hover)
    {
        RaycastHit hit;
        if(Physics.Raycast(transform.position, transform.TransformDirection(Vector3.right), out hit, 10f,LayerMask.GetMask("Default","Shatter_Key","Shatter_Glass"), QueryTriggerInteraction.Ignore))
        { 
            pointer.transform.position = hit.point;
            if(hit.transform.gameObject.GetComponent<TemporalObject>() != null && hit.transform.gameObject.GetComponent<TemporalObject>().enabled)
            {
                if(hover)
                {
                    hit.transform.gameObject.GetComponent<TemporalObject>().SetHovered(true);
                }
                else
                {
                    currentObject = hit.transform.gameObject.GetComponent<TemporalObject>();
                }
            }
            else if(hit.transform.parent != null && hit.transform.parent.gameObject.GetComponent<TemporalObject>() != null && hit.transform.parent.gameObject.GetComponent<TemporalObject>().enabled)
            {
                if(hover)
                {
                    hit.transform.parent.gameObject.GetComponent<TemporalObject>().SetHovered(true);
                }
                else
                {
                    currentObject = hit.transform.parent.gameObject.GetComponent<TemporalObject>();
                }
            }
            if(!hover)
            {
                r.SetPosition(0,transform.position);
                r.SetPosition(1,hit.point);
            }
        }
        else
        { 
            pointer.transform.position = new Vector3(0,-1000,0);
            if(!hover)
            {
                r.SetPosition(0,transform.position);
                r.SetPosition(1,transform.position + 10*transform.TransformDirection(Vector3.right));
            }
        }
        if(!hover)
        {
            sfxShoot.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
            sfxShoot.Play();
            StartCoroutine(laserDisappear());
        }
    }

    /// <summary>
    /// Deselects the current object.
    /// </summary>
    public void ForceCancel()
    {
        if(currentObject != null)
        {
            currentObject.SetSelected(false);
            currentObject = null;
        }
        currentShootText = "Shoot";
        shouldSliderBeActive = false;
        gameWantsToCancel = true;
    }

    /// <summary>
    /// Deselects the current object, but only if it is the same as the provided object.
    /// <param name="t"> The temporal object to compare the current object to.
    /// </summary>
    public void CompareAndCancel(TemporalObject t)
    {
        if(currentObject != null && currentObject == t)
        {
            currentObject.SetSelected(false);
            currentObject = null;
            currentShootText = "Shoot";
            shouldSliderBeActive = false;
            gameWantsToCancel = true;
            sfxDeselect.Play();
        }
    }

    /// <summary>
    /// Hides the laser fired by the watch after a short delay.
    /// </summary>
    IEnumerator laserDisappear()
    {
        shootImage.color = new Color(0,.25f,.5f,1);
        yield return new WaitForSeconds(0.1f);
        shootImage.color = new Color(0,.5f,1,1);
        r.SetPosition(0,new Vector3(0,-100,0));
        r.SetPosition(1,new Vector3(0,-100,0));
    }


    /// <summary>
    /// Calls Quit().
    /// </summary>
    void OnDestroy()
    {
        Quit();
    }
    /// <summary>
    /// Calls Quit().
    /// </summary>
    void OnApplicationQuit()
    {
        Quit();
    }


    /// <summary>
    /// Ensures that threads stop before the application quits.
    /// </summary>
    void Quit()
    {
        gameQuitting = true;
        StopListening();
        if (listenThread != null && listenThread.IsAlive)
        {
            listenThread.Join();
        }
        Debug.Log("Listen stopped forced");
        clientThread?.Abort();
        if (clientThread != null && clientThread.IsAlive)
        {
            clientThread.Join();
        }
        Debug.Log("Client stopped forced");
    }
}
