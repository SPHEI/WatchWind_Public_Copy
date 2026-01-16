using UnityEngine;

/// <summary>
/// Replaces the shattered key with a real key when the composite temporal object it's monitoring is set to a specific period of time.
/// </summary>
public class GlassBoxKeyReplacer : MonoBehaviour
{
    /// <summary>
    /// The non-shattered version of the box.
    /// </summary>
    [SerializeField]private GameObject fullBox;
    /// <summary>
    /// The shattered version of the box.
    /// </summary>
    [SerializeField]private TemporalObject box;
    /// <summary>
    /// The non-grabbable key that is visible when the box is not broken.
    /// </summary>
    [SerializeField]private GameObject fakeKey;
    /// <summary>
    /// The grabbable key.
    /// </summary>
    [SerializeField]private GameObject key;
    /// <summary>
    /// The shattered key
    /// </summary>
    [SerializeField]private GameObject brokenKey;
    /// <summary>
    /// Selected fx for the grabbable key.
    /// </summary>
    [SerializeField]private GameObject keyFx;
    
    /// <summary>
    /// Replaces the shattered key with a real key when the composite temporal object it's monitoring is set to a specific period of time.
    /// Only active if the box is shattered.
    /// </summary>
    void FixedUpdate()
    {
        if(!fullBox.activeSelf)
        {
            if(box.GetCurrentTime() < 0.1f)
            {
                if(brokenKey.activeSelf)
                {
                    key.transform.localPosition = new Vector3(0,0,-0.14f);
                    brokenKey.SetActive(false);
                }
            }
            else if(!brokenKey.activeSelf)
            {
                key.transform.localPosition = new Vector3(0,-999,-0.14f);
                brokenKey.GetComponent<TemporalObject>().SetCurrentTime(0);
                brokenKey.SetActive(true);
            }

            if(!fakeKey.activeSelf && !brokenKey.activeSelf  && key.transform.localPosition != new Vector3(0,0,-0.14f))
            {
                keyFx.SetActive(false);
                key.GetComponent<NotKinematicForcer>().enabled = true;
                key.transform.parent = null;
                brokenKey.SetActive(false);
                Destroy(this);
            }
        }
    }
}
