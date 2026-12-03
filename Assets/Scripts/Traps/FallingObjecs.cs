using UnityEngine;

public class FallingObject : MonoBehaviour
{
    [Min(3)]
    public int TallCount = 3;

    public GameObject Top;
    public GameObject Middle;
    public GameObject Bottom;

    void Start()
    {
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

        Vector3 spawnPosition = transform.position + Vector3.down * (index * 0.5f);

        Instantiate(prefab, spawnPosition, Quaternion.identity, transform);
    }
}