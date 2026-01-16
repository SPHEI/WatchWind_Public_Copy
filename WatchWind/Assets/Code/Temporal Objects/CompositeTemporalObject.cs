using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// Allows for storing a temporal object with a time offset.
/// </summary>
[Serializable]
public class TemporalWithOffset
{
    /// <summary>
    /// Reference to a temporal object.
    /// </summary>
    public TemporalObject obj;
    /// <summary>
    /// Offset to be added when setting targetCurrentTime in obj.
    /// </summary>
    public float timeOffset;
}

/// <summary>
///Holds and synchronizes the point in time for many temporal objects. 
///Additional offsets can be set for the point in time of each temporal object on the list.
/// </summary>
public class CompositeTemporalObject : MonoBehaviour
{
    /// <summary>
    ///Holds temporal objects and their offsets. 
    ///Rules:
    ///     -All objects need to have similar time range(eg. 0-5 seconds) for the controls to work properly with each object.
    ///     -All objects must account for their offset (object with -0.1 offset needs min time to be -0.1 and max time to be 4.9)
    /// </summary>
    [SerializeField]private List<TemporalWithOffset> objs = new List<TemporalWithOffset>();

    /// <summary>
    /// Used to determine which object is selected by the player.
    /// </summary>
    private TemporalWithOffset lastKnownSelected = null;
    /// <summary>
    /// Determines whether the objects are supposed to be selected or not.
    /// </summary>
    private bool selected = false;
    
    /// <summary>
    /// Checks whether the objects should be selected or deselected, or whether the times should be synchronized.
    /// Synchronizes selected and targetCurrentTime across all objects in objs.
    /// </summary>
    void FixedUpdate()
    {
        int selectTrueCnt = 0;
        int selectFalseCnt = 0;
        foreach(var x in objs)
        {
            if(x.obj.IsSelected())
            {
                if(!selected && lastKnownSelected == null)
                {
                    lastKnownSelected = x;
                }
                selectTrueCnt++;
            }
            else
            {
                selectFalseCnt++;
            }

        }



        if(!selected && selectTrueCnt == 1)
        {
            selected = true;
            SetAllSelected(true);
            UpdateTimes();
        }
        else if(selected && selectFalseCnt == 1)
        {
            selected = false;
            lastKnownSelected = null;
            SetAllSelected(false);
        }
        else if(selected)
        {
            UpdateTimes();
        }   
    }

    /// <summary>
    /// Synchronizes targetCurrentTime across all objects in objs.
    /// </summary>
    void UpdateTimes()
    {
        foreach(var x in objs)
        {
            x.obj.SetTargetCurrentTime(lastKnownSelected.obj.GetTargetCurrentTime() + x.timeOffset - lastKnownSelected.timeOffset);
        }
    }

    /// <summary>
    /// Selects or deselects all objects in objs.
    /// <param name="toSet"> Defines whether the objects should be selected or deselected.
    /// </summary>
    void SetAllSelected(bool toSet)
    {
        foreach(var x in objs)
        {
            x.obj.SetSelected(toSet);
        }
    }
}
