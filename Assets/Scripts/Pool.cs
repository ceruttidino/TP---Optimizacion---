using System.Collections.Generic;
using UnityEngine;

public class Pool
{
    private GameObject prefab;
    private Transform parent;
    private Stack<GameObject> _free = new Stack<GameObject>();

    public Pool(GameObject prefab, Transform parent)
    {
        this.prefab = prefab;
        this.parent = parent;
    }

    public GameObject Get(Vector2 position)
    {
        GameObject obj;
        if (_free.Count > 0)
            obj = _free.Pop();                            // reciclo uno apagado
        else
            obj = Object.Instantiate(prefab, parent);   // no hay: creo uno nuevo

        obj.transform.position = position;
        obj.SetActive(true);
        return obj;
    }

    public void Release(GameObject obj)
    {
        obj.SetActive(false);
        _free.Push(obj);
    }
}
