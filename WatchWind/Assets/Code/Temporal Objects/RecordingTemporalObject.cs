using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Transformers;

using System.Collections.Generic;
using System.Linq;

/// <summary>
/// A temporal object that records the last few seconds.
/// It will not record if the state is the same as last time, so that the timeline doesn't fill up with 1 state.
/// When deselected all future stored in the timeline is lost.
/// </summary>
public class RecordingTemporalObject : TemporalObject
{
    /// <summary>
    /// Stores whether the object should additionally record its children.
    /// </summary>
    [SerializeField]private bool recordChildren;
    /// <summary>
    /// Stores whether the object should overwrit the timeline once it reaches its recording limit.
    /// </summary>
    [SerializeField]private bool noOverwrite;
    /// <summary>
    /// Used to draw a visualization of the object's velocity.
    /// </summary>
    private LineRenderer velocityVisual;

    /// <summary>
    /// Defines how often the object should record its state.
    /// </summary>
    private float step = 0.05f;
    /// <summary>
    /// Stores how much time has passed since the last recording.
    /// </summary>
    private float tempTime = 0;

    /// <summary>
    /// Reference to the XRGrabInteractable component. Needs to be disabled when the object is selected.
    /// </summary>
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grab;
    /// <summary>
    /// Reference to the XRGeneralGrabTransformer component. Needs to be disabled when the object is selected.
    /// </summary>
    private XRGeneralGrabTransformer grabTrans;

    /// <summary>
    /// Gets references and records the initial state of the object.
    /// </summary>
    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        velocityVisual = GetComponent<LineRenderer>();
        grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        grabTrans = GetComponent<XRGeneralGrabTransformer>();
        if(velocityVisual == null)
        {
            Debug.Log("Warning: LineVisual not found on a recording object - " + transform.name);
        }
        timeline[minTime] = recordChildren ? GetSelfAndChildren() : new List<ObjectState>() { GetSelf() };
        rb.isKinematic = false;
    }


    /// <summary>
    /// Simulates an impact. 
    /// <param name="point"> The point to simulate the impact from.
    /// <param name="mult"> Multiplier for the strength of the impact.
    /// </summary>
    public void Explode(Vector3 point, float mult)
    {
        List<ObjectState> r = new List<ObjectState>();
        r.Add(GetSelf());
        for(int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if(child.GetComponent<Rigidbody>())
            {
                ObjectState temp = new ObjectState();
                Rigidbody rb = child.GetComponent<Rigidbody>();
                rb.linearVelocity = (child.position - point) * Mathf.Clamp(1 - Vector3.Distance(child.position,point),0,1) * mult;
                temp.target = child.gameObject;
                temp.usePosition = true;
                temp.position = rb.position;
                temp.useRotation = true;
                temp.rotation = rb.rotation;
                temp.useVelocity = true;
                temp.velocity = (child.position - point) * Mathf.Clamp(1 - Vector3.Distance(child.position,point),0,1) * 15;
                temp.angularVelocity = rb.angularVelocity;
                temp.useAnim = false;
                r.Add(temp);
            }
        }
        timeline[currentTime] = r;
    }

    /// <summary>
    /// Gets the state of this object in a format usable for the timeline.
    /// <returns> An ObjectState with the object's current values.
    /// </summary>
    public ObjectState GetSelf()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        ObjectState o = new ObjectState();
        o.target = this.gameObject;
        o.usePosition = true;
        o.position = rb.position;
        o.useRotation = true;
        o.rotation = rb.rotation;
        o.useVelocity = true;
        o.velocity = rb.linearVelocity;
        o.angularVelocity = rb.angularVelocity;
        o.useAnim = false;
        return o;
    }

    /// <summary>
    /// Gets the state of this object and its children in a format usable for the timeline.
    /// <returns> A list of ObjectStates with the object's current values and the values of its children.
    /// </summary>
    public List<ObjectState> GetSelfAndChildren()
    {
        List<ObjectState> ret = new List<ObjectState>();
        ret.Add(GetSelf());
        for(int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if(child.GetComponent<Rigidbody>())
            {
                ObjectState temp = new ObjectState();
                Rigidbody rb = child.GetComponent<Rigidbody>();
                temp.target = child.gameObject;
                temp.usePosition = true;
                temp.position = rb.position;
                temp.useRotation = true;
                temp.rotation = rb.rotation;
                temp.useVelocity = true;
                temp.velocity = rb.linearVelocity;
                temp.angularVelocity = rb.angularVelocity;
                temp.useAnim = false;
                ret.Add(temp);
            }
        }
        return ret;
    }

    /// <summary>
    /// Compares if two lists of states are the same.
    /// <param name="a"> The first list to compare.
    /// <param name="b"> The second list to compare.
    /// <returns> Whether the two lists have the same values
    /// </summary>
    bool CompareLists(List<ObjectState> a, List<ObjectState> b)
    {
        if(a.Count != b.Count){return false;}

        for(int i = 0; i < a.Count; i++)
        {
            if(a[i].target != b[i].target || 
                a[i].usePosition != b[i].usePosition || 
                a[i].position != b[i].position || 
                a[i].useRotation != b[i].useRotation|| 
                a[i].rotation != b[i].rotation || 
                a[i].useVelocity != b[i].useVelocity || 
                a[i].velocity != b[i].velocity || 
                a[i].angularVelocity != b[i].angularVelocity || 
                a[i].useAnim != b[i].useAnim || 
                a[i].animPoint != b[i].animPoint
            )
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Adds the current state of the object to the timeline.
    /// If maxTime has been reached, and noOverwrite is false, the timeline is overwritten, with the oldest recording being removed.
    /// </summary>
    void RecordSelf()
    {
        if(currentTime < maxTime)
        {
            currentTime += tempTime;
            currentTime = Mathf.Clamp(currentTime,minTime,maxTime);
            targetCurrentTime = currentTime;
            timeline[currentTime] = recordChildren ? GetSelfAndChildren() : new List<ObjectState>() { GetSelf() };
        }
        else if(!noOverwrite)
        {
            List<ObjectState> next = recordChildren ? GetSelfAndChildren() : new List<ObjectState>() { GetSelf() };
            List<float> sortedKeys = timeline.Keys.OrderBy(k => k).ToList();
            float lastKey = sortedKeys[sortedKeys.Count - 1];

            if(CompareLists(next, timeline[lastKey]))
            {
                return;
            }

            for (int i = 0; i < sortedKeys.Count - 1; i++)
            {
                float currentKey = sortedKeys[i];
                float nextKey = sortedKeys[i + 1];
                timeline[currentKey] = timeline[nextKey];
            }
            timeline[lastKey] = next;
        }
    }

    /// <summary>
    /// Acts like ChangePlaceInTime, however it always selects the last point in the timeline.
    /// </summary>
    void SelectLastPlaceInTime()
    {
        storedRigidbodies = new List<Rigidbody>();
        storedVelocities = new List<KeyValuePair<Rigidbody,Vector3>>();
        storedAngularVelocities = new List<KeyValuePair<Rigidbody,Vector3>>();
        List<float> sortedKeys = timeline.Keys.OrderBy(k => k).ToList();
        currentTime = sortedKeys.Last();
        previousCurrentTime = currentTime;

        List<ObjectState> l = timeline[sortedKeys.Last()];
        foreach(ObjectState o in l)
        {
            Rigidbody r = o.target.GetComponent<Rigidbody>();
            storedRigidbodies.Add(r);
            
            if(o.usePosition){r.isKinematic = true; r.position = o.position;}
            if(o.useRotation){r.rotation = o.rotation;}
            if(o.useVelocity){
                storedVelocities.Add(new KeyValuePair<Rigidbody, Vector3>(r,o.velocity));
                storedAngularVelocities.Add(new KeyValuePair<Rigidbody, Vector3>(r,o.angularVelocity));
            }
            if(o.useAnim){
                Animator a = o.target.GetComponent<Animator>();
                a.speed = 0f;
                var info = a.GetCurrentAnimatorClipInfo(0);
                a.Play(info[0].clip.name, 0, o.animPoint);
            }
        }
    }

    /// <summary>
    /// Records the current state after the timeline is cleared.
    /// </summary>
    public override void ResetTimeline()
    {
        base.ResetTimeline();
        Rigidbody rb = GetComponent<Rigidbody>();
        timeline[minTime] = recordChildren ? GetSelfAndChildren() : new List<ObjectState>() { GetSelf() };
        rb.isKinematic = false;
    }

    /// <summary>
    /// Removes all points in the timeline that are after currentTime.
    /// </summary>
    void DeleteFuture()
    {
        List<float> sortedKeys = timeline.Keys.OrderBy(k => k).ToList();
        foreach(float x in sortedKeys)
        {
            if(x > currentTime)
            {
                timeline.Remove(x);
            }
        }
    }

    /// <summary>
    /// Enables/Disables grab components as needed.
    /// Displays velocityVisual when object is selected.
    /// </summary>
    protected override void LateUpdate()
    {
        base.LateUpdate();
        if(grab != null)
        {
            grab.enabled = !selected;
        }
        if (grabTrans != null)
        {
            grab.enabled = !selected;
        }
        if(velocityVisual != null && storedVelocities.Count > 0)
        {
            if(selected)
            {
                velocityVisual.SetPosition(0, transform.position);
                velocityVisual.SetPosition(1, transform.position + storedVelocities.First().Value);
                velocityVisual.SetPosition(2, transform.position + storedVelocities.First().Value * 0.8f + new Vector3(-0.1f,0,0));
                velocityVisual.SetPosition(3, transform.position + storedVelocities.First().Value * 0.8f + new Vector3(0.1f,0,0));
                velocityVisual.SetPosition(4, transform.position + storedVelocities.First().Value);
            }
            else
            {
                for(int i = 0; i < 5; i++)
                {
                    velocityVisual.SetPosition(i, Vector3.zero);
                }
            }
        }
    }

    /// <summary>
    /// Adds recording functionality to base Update.
    /// </summary>
    protected override void Update()
    {
        if(selected)
        {
            if(GetComponent<Animator>() != null)
            {
                GetComponent<Animator>().enabled = false;
            }
            if(!wasSelected)
            {
                RecordSelf();
                SelectLastPlaceInTime(); // Current time == current max time in case the full length hasn't been recorded yet
            }
        }
        else
        {
            if(GetComponent<Animator>() != null)
            {
                GetComponent<Animator>().enabled = true;
            }
            if(wasSelected)
            {
                DeleteFuture();
            }
            tempTime += Time.deltaTime;
            if(tempTime >= step)
            {
                RecordSelf();
                tempTime -= step;
            }
            if(currentTime >= maxTime && noOverwrite)
            {
                SelectLastPlaceInTime();
            }
        }
        base.Update();
    }
}


