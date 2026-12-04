using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class FallingObject : MonoBehaviour
{
    [Min(3)]
    public int TallCount = 3;
    public float DownAmount = 1f;

    public GameObject Top;
    public GameObject Middle;
    public GameObject Bottom;

    void Start()
    {
        ClearParts();
        
        for (int i = 0; i < TallCount; i++)
        {
            if (i == 0)
            {
                PlacePart(1, i);
            }
            else if (i == TallCount - 1)
            {
                PlacePart(3, i);
            }
            else
            {
                PlacePart(2, i);
            }
        }
    }

    public void PlacePart(int which, int index)
    {
        GameObject prefab;

        if (which == 1)
            prefab = Top;
        else if (which == 2)
            prefab = Middle;
        else
            prefab = Bottom;

        Vector3 spawnPosition = transform.position + Vector3.down * (index * DownAmount);

        Instantiate(prefab, spawnPosition, Quaternion.identity, transform);
    }

    void OnValidate()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).localPosition = Vector3.down * (i * DownAmount);
        }
    }
    void ClearParts()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;

            if (Application.isPlaying)
                Destroy(child);
            else
                DestroyImmediate(child);
        }
    }
}