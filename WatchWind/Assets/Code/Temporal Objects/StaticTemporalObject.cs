using UnityEngine;

using System;
using System.Collections.Generic;

/// <summary>
/// Provides a time-to-objectStates mapping to simulate a dictionary.
/// </summary>
[Serializable]
public class ObjectStateList
{
    /// <summary>
    /// The point in time - Key.
    /// </summary>
    public float time;
    /// <summary>
    /// The state for the point in time - Value.
    /// </summary>
    public List<ObjectState> objectStates;
}

/// <summary>
/// A temporal object with a pre-defined timeline. 
/// When not selected it will move through its timeline at a constant speed.
/// </summary>
public class StaticTemporalObject : TemporalObject
{
    /// <summary>
    /// Determines whether the object will loop back to the beginning of the timeline when the end is reached.
    /// </summary>
    [SerializeField]private bool loop;

    /// <summary>
    /// Timeline to be copied into the actual timeline variable.
    /// Exists purely because the default inspector in unity can't show dictionaries.
    /// </summary>
    [SerializeField]private List<ObjectStateList> timelineToSet = new List<ObjectStateList>();

    /// <summary>
    /// Calls ResetTimeline()
    /// </summary>
    void Start()
    {
        ResetTimeline();
        //Debug.Log(timeline.Count);
    }

    /// <summary>
    /// Copies timelineToSet to timeline after clearing it.
    /// </summary>
    public override void ResetTimeline()
    {
        base.ResetTimeline();
        foreach(var x in timelineToSet)
        {
            timeline[x.time] = x.objectStates;
        }
    }

    /// <summary>
    /// No changes from base class. Ensures the function runs.
    /// </summary>
    protected override void LateUpdate()
    {
        base.LateUpdate();
    }

    /// <summary>
    /// In addition to base class functionality, it moves through its timeline at the speed of 1s/s when not selected.
    /// </summary>
    protected override void Update()
    {
        if(!selected)
        {
            currentTime += Time.deltaTime;
            targetCurrentTime = currentTime;
            if(loop && targetCurrentTime == maxTime && targetCurrentTime == currentTime) 
            {
                targetCurrentTime = minTime;
                currentTime = minTime;
            }
            ChangePlaceInTime();
        }
        base.Update();
    }
    
}
