using UnityEngine;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Holds various important features of a temporal object.
/// Also holds info on whether the feature should be used in the first place.
/// </summary>
[Serializable]
public struct ObjectState
{
    /// <summary>
    /// Defines which game object the state concerns.
    /// </summary>
    public GameObject target;

    /// <summary>
    /// Defines whether the position of the game object should be changed.
    /// </summary>
    public bool usePosition;
    /// <summary>
    /// Stores the object's position in the game world.
    /// </summary>
    public Vector3 position;

    /// <summary>
    /// Defines whether the rotation of the game object should be changed.
    /// </summary>
    public bool useRotation;
    /// <summary>
    /// Stores the object's rotation.
    /// </summary>
    public Quaternion rotation;

    /// <summary>
    /// Defines whether the velocity of the game object should be changed.
    /// </summary>
    [HideInInspector]
    public bool useVelocity;
    /// <summary>
    /// Stores the object's linear velocity.
    /// </summary>
    [HideInInspector]
    public Vector3 velocity;
    /// <summary>
    /// Stores the object's angular velocity.
    /// </summary>
    [HideInInspector]
    public Vector3 angularVelocity;

    /// <summary>
    /// Defines whether the point in the animation should be changed.
    /// </summary>
    public bool useAnim;

    /// <summary>
    /// Defines the point in the animation (normalized from 0 to 1, where 0 is the first frame of the animation).
    /// </summary>
    [Range(0,0.9999999f)]
    public float animPoint;
    //animPoint = 1 will result in the first frame of the animation
    //this is why 0.9999999 is the max
}

/// <summary>
/// The base class for temporal objects. 
/// Provides a timeline, logic for changing time-state when selected, and visual effects handling. 
/// It cannot, however, be used on its own, as its timeline cannot be set in any way.
/// </summary>
public class TemporalObject : MonoBehaviour
{
    /// <summary>
    /// List of visual effects for when the object is selected.
    /// </summary>
    public List<GameObject> fx;
    /// <summary>
    /// List of visual effects for when the object is hovered over.
    /// </summary>
    public List<GameObject> hover;
    /// <summary>
    /// Stores whether the object is selected or not.
    /// </summary>
    protected bool selected;
    /// <summary>
    /// Stores whether the object is hovered over or not.
    /// </summary>
    private bool hovered;
    /// <summary>
    /// Value of selected last frame.
    /// </summary>
    protected bool wasSelected;

    /// <summary>
    /// Value of currentTime last frame.
    /// </summary>
    protected float previousCurrentTime;
    /// <summary>
    /// Value that currentTime should aim to reach.
    /// </summary>
    protected float targetCurrentTime;
    /// <summary>
    /// The current point in the timeline.
    /// </summary>
    protected float currentTime;
    /// <summary>
    /// Begining of the timeline.
    /// </summary>
    [SerializeField]protected float minTime;
    /// <summary>
    /// End of the timeline.
    /// </summary>
    [SerializeField]protected float maxTime;

    /// <summary>
    /// Stores all rigidbodies affected by the timeline.
    /// </summary>
    protected List<Rigidbody> storedRigidbodies = new List<Rigidbody>();
    /// <summary>
    /// Stores the linear velocities for the currently selected point in the timeline.
    /// </summary>
    protected List<KeyValuePair<Rigidbody,Vector3>> storedVelocities = new List<KeyValuePair<Rigidbody,Vector3>>();
    /// <summary>
    /// Stores the angular velocities for the currently selected point in the timeline.
    /// </summary>
    protected List<KeyValuePair<Rigidbody,Vector3>> storedAngularVelocities = new List<KeyValuePair<Rigidbody,Vector3>>();

    /// <summary>
    /// Stores the states of the object for each point in time.
    /// </summary>
    protected Dictionary<float, List<ObjectState>> timeline = new Dictionary<float, List<ObjectState>>();


    /// <summary>
    /// Sets the value of selected.
    /// <param name="x"> The value to set.
    /// </summary>
    public void SetSelected(bool x)
    {
        selected = x;
    }
    /// <summary>
    /// Returns whether the object is selected or not.
    /// <returns> The value of selected.
    /// </summary>
    public bool IsSelected()
    {
        return selected;
    }

    /// <summary>
    /// Sets the value of hoverede.
    /// <param name="x"> The value to set.
    /// </summary>
    public void SetHovered(bool x)
    {
        hovered = x;
    }
    
    /// <summary>
    /// Sets the value of currentTime.
    /// <param name="x"> The value to set.
    /// </summary>
    public void SetCurrentTime(float x)
    {
        currentTime = x;
    }
    /// <summary>
    /// Returns the current point in the timeline.
    /// <returns> The value of currentTime.
    /// </summary>
    public float GetCurrentTime()
    {
        return currentTime;
    }

    /// <summary>
    /// Sets the value of targetCurrentTime.
    /// <param name="x"> The value to set.
    /// </summary>
    public void SetTargetCurrentTime(float x)
    {
        targetCurrentTime = x;
    }
    /// <summary>
    /// Returns the target point in the timeline.
    /// <returns> The value of targetCurrentTime.
    /// </summary>
    public float GetTargetCurrentTime()
    {
        return targetCurrentTime;
    }

    /// <summary>
    /// Returns the beginning point of the timeline.
    /// <returns> The value of minTime.
    /// </summary>
    public float GetMinTime()
    {
        return minTime;
    }
    /// <summary>
    /// Returns the end point of the timeline.
    /// <returns> The value of maxTime.
    /// </summary>
    public float GetMaxTime()
    {
        return maxTime;
    }

    /// <summary>
    /// Sets the stored velocity values for the object.
    /// </summary>
    protected void RestoreVelocities()
    {
        foreach(Rigidbody x in storedRigidbodies)
        {
            x.isKinematic = false;
        }
        foreach(KeyValuePair<Rigidbody, Vector3> x in storedVelocities)
        {
            x.Key.linearVelocity = x.Value;
        }
        foreach(KeyValuePair<Rigidbody, Vector3> x in storedAngularVelocities)
        {
            x.Key.angularVelocity = x.Value;
        }
    }

    /// <summary>
    /// Finds the point in the timeline based on currentTime. 
    /// If no such point exist it will take two closest points and calculate the interpolation coefficient. 
    /// Finally it calls either ChangeSingle or ChangeDual.
    /// </summary>
    protected void ChangePlaceInTime()
    {
        currentTime = Mathf.Clamp(currentTime,minTime,maxTime);
        targetCurrentTime = Mathf.Clamp(targetCurrentTime,minTime,maxTime);
        storedRigidbodies = new List<Rigidbody>();
        storedVelocities = new List<KeyValuePair<Rigidbody,Vector3>>();
        storedAngularVelocities = new List<KeyValuePair<Rigidbody,Vector3>>();
        List<float> sortedKeys = timeline.Keys.OrderBy(k => k).ToList();

        float current = 0;
        float last = 0;
        foreach(float x in sortedKeys)
        {
            last = current;
            current = x;
            if(x > currentTime)
            {
                ChangeDual(timeline[last], timeline[current], (currentTime-last)/(current - last));
                break;
            }
            if(x == currentTime)
            {
                ChangeSingle(timeline[current]);
                break;
            }
        }
    }

    /// <summary>
    /// Takes the state of the object in a specific point of the timeline, and assigns its values to the object.
    /// <param name="l"> The state in the selected point in time to change to.
    /// </summary>
    void ChangeSingle(List<ObjectState> l)
    {
        foreach(ObjectState o in l)
        {
            Rigidbody r = o.target.GetComponent<Rigidbody>();
            storedRigidbodies.Add(r);
            
            if(o.usePosition)
            {
                r.isKinematic = true;
                r.position = o.position;
            }
            if(o.useRotation)
            {
                r.rotation = Quaternion.Normalize(o.rotation);
            }
            if(o.useVelocity)
            {
                storedVelocities.Add(new KeyValuePair<Rigidbody, Vector3>(r,o.velocity));
                storedAngularVelocities.Add(new KeyValuePair<Rigidbody, Vector3>(r,o.angularVelocity));
            }
            if(o.useAnim)
            {
                Animator a = o.target.GetComponent<Animator>();
                a.speed = 0f;
                var info = a.GetCurrentAnimatorClipInfo(0);
                a.Play(info[0].clip.name, 0, o.animPoint);
            }   
        }
    }

    /// <summary>
    /// Takes the states of the object in two points in time, and assigns an interpolation of their values to the object.
    /// <param name="l1"> The state before the point in time.
    /// <param name="l2"> The state after the point in time.
    /// <param name="t"> Interpolation coefficient.
    /// </summary>
    void ChangeDual(List<ObjectState> l1, List<ObjectState> l2, float t)
    {
        for(int i = 0; i < l1.Count; i++)
        {
            ObjectState o1 = l1[i];
            ObjectState o2 = l2[i];

            if(o1.target != o2.target)
            {
                Debug.Log("TARGETS DON'T MATCH - ERROR");
            }

            Rigidbody r = o1.target.GetComponent<Rigidbody>();
            storedRigidbodies.Add(r);

            if(o1.usePosition)
            {
                r.isKinematic = true; 
                r.position = Vector3.Lerp(o1.position,o2.position, t);
            }
            if(o1.useRotation)
            {
                r.rotation = Quaternion.Slerp(Quaternion.Normalize(o1.rotation),Quaternion.Normalize(o2.rotation), t);
            }
            if(o1.useVelocity)
            {
                storedVelocities.Add(new KeyValuePair<Rigidbody, Vector3>(r,Vector3.Lerp(o1.velocity,o2.velocity, t)));
                storedAngularVelocities.Add(new KeyValuePair<Rigidbody, Vector3>(r,Vector3.Lerp(o1.angularVelocity,o2.angularVelocity, t)));
            }
            if(o1.useAnim)
            {
                Animator a = o1.target.GetComponent<Animator>();
                a.speed = 0f;
                var info = a.GetCurrentAnimatorClipInfo(0);
                a.Play(info[0].clip.name, 0, Mathf.Lerp(o1.animPoint,o2.animPoint, t));
            }
        }
    }

    /// <summary>
    /// Clears the timeline variable, and sets currentTime to minTime.
    /// </summary>
    public virtual void ResetTimeline()
    {
        currentTime = minTime;
        timeline.Clear();
    }

    /// <summary>
    /// Handles turning objects stored in fx and hover on/off.
    /// </summary>
    protected virtual void LateUpdate()
    {
        if(fx.Count > 0)
        {
            foreach(var x in fx)
            {
                x.SetActive(selected);
            }
        }
        if(hover.Count > 0)
        {
            foreach(var x in hover)
            {
                x.SetActive(hovered && !selected);
            }
            hovered = false;
        }
    }

    /// <summary>
    /// When the object is selected, it first updates currentTime to match targetCurrentTime (with smoothing over a couple of frames). 
    /// Then it calls ChangePlaceInTime. 
    /// Additionally it detects when the object is deselected, and then calls RestoreVelocities.
    /// </summary>
    protected virtual void Update()
    {
        if(selected)
        {
            if(currentTime != targetCurrentTime)
            {
                currentTime += (targetCurrentTime - currentTime) * 10 * Time.deltaTime;
                if(Mathf.Abs((targetCurrentTime - currentTime)) < 0.01)
                {
                    currentTime = targetCurrentTime;
                }
            }
            if(previousCurrentTime != currentTime)
            {
                ChangePlaceInTime();
            }
        }
        else if(wasSelected)
        {
            RestoreVelocities();
        }
        previousCurrentTime = currentTime;
        wasSelected = selected;
    }
}
