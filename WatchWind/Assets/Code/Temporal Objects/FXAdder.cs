#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

/// <summary>
/// Adds hovered and selected effects to a temporal object in the unity editor.
/// </summary>
public class FXAdder : MonoBehaviour
{
    /// <summary>
    /// Determines whether the particle effect should be kept on each instance of the selected effect.
    /// </summary>
    [SerializeField]bool removeParticles = false;
    /// <summary>
    /// Adds hovered and selected effects to a temporal object.
    /// </summary>
    [ContextMenu("Generate")]
    public void DoSomething()
    {
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Context Menu Function Ran!");

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Objects/Temporal Objects/SelectedFx.prefab");
        if (prefab == null)
        {
            Debug.LogError("Prefab not found");
            return;
        }

        GameObject hover = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Objects/Temporal Objects/HoveredFx.prefab");
        if (hover== null)
        {
            Debug.LogError("Prefab not found");
            return;
        }

        TemporalObject tmp = GetComponent<TemporalObject>();
        if(tmp == null)
        {
            Debug.Log("Temporal Object not found");
            return;
        }


        for(int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            Transform a = ((GameObject)PrefabUtility.InstantiatePrefab(prefab)).transform;
            Transform b = ((GameObject)PrefabUtility.InstantiatePrefab(hover)).transform;

            a.SetParent(child);
            b.SetParent(child);

            a.GetComponent<MeshFilter>().sharedMesh = child.GetComponent<MeshFilter>().sharedMesh;
            b.GetComponent<MeshFilter>().sharedMesh = child.GetComponent<MeshFilter>().sharedMesh;

            a.localPosition = Vector3.zero;
            a.localEulerAngles = Vector3.zero;
            a.localScale = new Vector3(1.1f,1.1f,1.1f);

            b.localPosition = Vector3.zero;
            b.localEulerAngles = Vector3.zero;
            b.localScale = new Vector3(1.1f,1.1f,1.1f);

            tmp.fx.Add(a.gameObject);
            tmp.hover.Add(b.gameObject);

            if(removeParticles)
            {
                if(a.GetComponent<ParticleSystem>() == null || b.GetComponent<ParticleSystem>() == null)
                {
                    Debug.Log("Particle System Not Found");
                }
                DestroyImmediate(a.GetComponent<ParticleSystem>(),true);
                DestroyImmediate(b.GetComponent<ParticleSystem>(),true);
            }

            a.gameObject.SetActive(false);
            b.gameObject.SetActive(false);
        }

        if(GetComponent<MeshFilter>() != null)
        {
            Transform a = ((GameObject)PrefabUtility.InstantiatePrefab(prefab)).transform;
            Transform b = ((GameObject)PrefabUtility.InstantiatePrefab(hover)).transform;

            a.SetParent(transform);
            b.SetParent(transform);

            a.GetComponent<MeshFilter>().sharedMesh = transform.GetComponent<MeshFilter>().sharedMesh;
            b.GetComponent<MeshFilter>().sharedMesh = transform.GetComponent<MeshFilter>().sharedMesh;

            a.localPosition = Vector3.zero;
            a.localEulerAngles = Vector3.zero;
            a.localScale = new Vector3(1.1f,1.1f,1.1f);

            b.localPosition = Vector3.zero;
            b.localEulerAngles = Vector3.zero;
            b.localScale = new Vector3(1.1f,1.1f,1.1f);

            tmp.fx.Add(a.gameObject);
            tmp.hover.Add(b.gameObject);

            if(removeParticles)
            {
                if(a.GetComponent<ParticleSystem>() == null || b.GetComponent<ParticleSystem>() == null)
                {
                    Debug.Log("Particle System Not Found");
                }
                DestroyImmediate(a.GetComponent<ParticleSystem>(),true);
                DestroyImmediate(b.GetComponent<ParticleSystem>(),true);
            }

            a.gameObject.SetActive(false);
            b.gameObject.SetActive(false);
        }

    }
    /// <summary>
    /// Removes hovered and selected effects from a temporal object.
    /// </summary>
    [ContextMenu("Clean")]
    public void Clean()
    {
        TemporalObject tmp = GetComponent<TemporalObject>();
        if(tmp == null)
        {
            Debug.Log("Temporal Object not found");
            return;
        }
        foreach(var x in tmp.fx)
        {
            DestroyImmediate(x);
        }
        foreach(var x in tmp.hover)
        {
            DestroyImmediate(x);
        }
        tmp.fx.Clear();
        tmp.hover.Clear();
    }
}
#endif
