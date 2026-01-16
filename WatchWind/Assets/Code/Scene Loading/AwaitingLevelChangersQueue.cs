using UnityEngine;
using System.Collections.Generic;
/// <summary>
/// A singleton that holds a list of all LevelChanger objects that are subscribed to it.
/// Can signal the level changers so that they finish the level changing procedure.
/// </summary>
public class AwaitingLevelChangersQueue : MonoBehaviour
{
    /// <summary>
    /// Holds the current instance of the class.
    /// </summary>
    private static AwaitingLevelChangersQueue _instance;

    /// <summary>
    /// Returns the current instance of the class. 
    /// If no instance exists, one is created.
    /// </summary>
    public static AwaitingLevelChangersQueue Instance
    {
        get
        {
            if(_instance == null)
            {
                GameObject instance = new GameObject("Awaiting Level Changers Queue");
                instance.AddComponent<AwaitingLevelChangersQueue>();
            }

            return _instance;
        }
    }

    /// <summary>
    /// Holds all LevelChanger objects awaiting a signal.
    /// </summary>
    private List<LevelChanger> queue = new List<LevelChanger>();

    /// <summary>
    /// Adds a LevelChanger to queue.
    /// <param name="x"> The LevelChanger to add.
    /// </summary>
    public void Add(LevelChanger x)
    {
        queue.Add(x);
    }

    /// <summary>
    /// Signals all objects in queue, then clears it.
    /// </summary>
    public void Signal()
    {
        foreach(LevelChanger x in queue)
        {
            x.Finish();
        }
        queue.Clear();
    }

    /// <summary>
    /// Destroys the object if more than 1 instance exists.
    /// Otherwise sets itself as the instance.
    /// </summary>
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        } else {
            _instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
}

