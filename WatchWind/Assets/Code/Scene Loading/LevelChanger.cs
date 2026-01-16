using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Provides a more convenient way of selecting scenes.
/// </summary>
[System.Serializable]
public class SceneToLoader
{
    /// <summary>
    ///The scene to load.
    /// </summary>
    public string x = "Empty";
}

#if UNITY_EDITOR
/// <summary>
/// Replaces the text input of x in SceneToLoader with a dropdown menu that features all scenes.
/// </summary>
[CustomPropertyDrawer(typeof(SceneToLoader))]
public class SceneToLoaderPropertyDrawer : PropertyDrawer
{
    /// <summary>
    /// Gets the list of scenes from build list.
    /// Replaces the string display of x with an enum.
    /// </summary>
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);
        position = EditorGUI.PrefixLabel(position, label);
        int sceneCount = UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
        string[] scenes = new string[sceneCount];

        SerializedProperty s = property.FindPropertyRelative("x");

        int selectedIndex = 0;

        for (int i = 0; i < sceneCount; i++)
        {
            scenes[i] = System.IO.Path.GetFileNameWithoutExtension(
                UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(i)
            );

            if (s.stringValue == scenes[i])
                selectedIndex = i;
        }
        selectedIndex = EditorGUI.Popup(position, selectedIndex, scenes);
        s.stringValue = scenes.Length > 0 ? scenes[selectedIndex] : "Empty";

        EditorGUI.EndProperty();
    }

    /// <summary>
    /// Returns property height.
    /// </summary>
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUIUtility.singleLineHeight;
    }
}
#endif

/// <summary>
/// Handles level-changing procedure.
/// First, the door closes and the level adds itself to the awaiting queue.
/// Then it loads the next scene.
/// Then, once the class is signaled it opens the exit door and cleans up the previous scene.
/// </summary>
public class LevelChanger : MonoBehaviour
{
    /// <summary>
    /// Determines whether the class is waiting for the next level to load.
    /// </summary>
    private bool waiting = false;
    /// <summary>
    /// Stores the name of the previous scene.
    /// </summary>
    private string lastLevel;
    /// <summary>
    /// Stores the name of the scene to load.
    /// </summary>
    [SerializeField]private SceneToLoader nextLevel;
    /// <summary>
    /// Reference to the animator of the entry door.
    /// </summary>
    [SerializeField]private Animator doorIn;
    /// <summary>
    /// Reference to the animator of the exit door.
    /// </summary>
    [SerializeField]private Animator doorOut;

    /// <summary>
    /// Opens the entry door and sends a signal to all awaiting level changers.
    /// </summary>
    void Start()
    {
        //Debug.Log("Start");
        doorIn.SetBool("open", true);
        AwaitingLevelChangersQueue.Instance.Signal();
    }

    /// <summary>
    /// Starts the Change coroutine if the player enters the room.
    /// <param name="other"> The collider of the object that activated this function.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if(!waiting && other.CompareTag("Player"))
        {
            StartCoroutine(Change());
        }
    }

    /// <summary>
    /// Returns the value of waiting.
    /// </summary>
    public bool IsWaiting()
    {
        return waiting;
    }

    /// <summary>
    /// Closes the entry door, adds the object to the queue, and loads the next scene.
    /// </summary>
    IEnumerator Change()
    {
        waiting = true;
        AwaitingLevelChangersQueue.Instance.Add(this);
        FindFirstObjectByType<TimeWatch>().ForceCancel();
        doorIn.SetBool("open", false);
        yield return new WaitForSeconds(1);
        lastLevel = SceneManager.GetActiveScene().name;
        //Debug.Log("Last Level: " + lastLevel);
        SceneManager.LoadSceneAsync(nextLevel.x, LoadSceneMode.Additive);
    }

    /// <summary>
    /// Opens the exit door and unloads the previous scene.
    /// </summary>
    public void Finish()
    {
        //Debug.Log("Finish");
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(nextLevel.x));
        SceneManager.MoveGameObjectToScene(this.gameObject, SceneManager.GetActiveScene());
        doorOut.SetBool("open", true);
        //Debug.Log(lastLevel);
        SceneManager.UnloadSceneAsync(lastLevel);
    }

}
