using System.Collections.Generic;
using UnityEngine;

public class Pool
{
    public static bool PoolingEnabled = true;

    private GameObject prefab;
    private Transform parent;
    private Stack<GameObject> free = new Stack<GameObject>();

    public Pool(GameObject prefab, Transform parent)
    {
        this.prefab = prefab;
        this.parent = parent;
    }

    public GameObject Get(Vector2 position)
    {
        GameObject obj;
        if (PoolingEnabled && free.Count > 0)               
            obj = free.Pop();
        else
            obj = Object.Instantiate(prefab, parent);

        obj.transform.position = position;
        obj.SetActive(true);
        return obj;
    }

    public void Release(GameObject obj)
    {
        if (!PoolingEnabled)
        {
            Object.Destroy(obj);
            return;
        }

        obj.SetActive(false);
        free.Push(obj);
    }
}