using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> prefabs;
    [SerializeField] private int initialPoolSize = 5;
    private Dictionary<GameObject, List<GameObject>> pools = new();
    public static Spawner instance;
    
    private void Awake()
    {
        instance = this;
        foreach (GameObject prefab in prefabs)
        {
            pools[prefab] = new List<GameObject>();
            for (int i = 0; i < initialPoolSize; i++)
            {
                GameObject obj = CreateObject(prefab);
                obj.transform.parent = this.transform;
            }
        }
    }

    private GameObject CreateObject(GameObject prefab)
    {
        GameObject obj = Instantiate(prefab);
        obj.SetActive(false);

        pools[prefab].Add(obj);

        return obj;
    }

    public static GameObject Spawn(
        GameObject prefab,
        Vector3 position,
        Quaternion rotation)
    {
        if (!instance.pools.TryGetValue(prefab, out var pool))
            return null;

        GameObject obj = pool.Find(x => !x.activeInHierarchy);
        if (obj == null)
            obj = instance.CreateObject(prefab);

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.transform.parent = null;
        obj.SetActive(true);

        return obj;
    }

    public void Despawn(GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.parent = this.transform;
    }

}
