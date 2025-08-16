using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PoolManager
{
    Dictionary<string, Pool> pools = new();
    Transform root;

    public Transform FindPoolRoot(Poolable p)
    {
        Pool pool = pools[p.name.Replace("(Clone)", "")];
        return pool.root;
    }
    public void Init()
    {
        if (root != null) return;
        root = new GameObject("PoolRoot").transform;
        Object.DontDestroyOnLoad(root);
    }

    public void CreatePool(GameObject origin, int count = 10)
    {
        if (pools.ContainsKey(origin.name))
        {
            Debug.LogWarning($"Pool for {origin.name} already exists.");
            return;
        }
        Pool pool = new Pool();
        pools.Add(origin.name, pool);
        Transform sRoot = new GameObject($"{origin.name}PoolRoot").transform;
        sRoot.SetParent(root);
        pool.Init(origin, sRoot, count);
    }
    public void Push(GameObject go)
    {
        if (go == null) return;
        string name = go.name;
        name.Replace("(Clone)", "");
        if (!pools.ContainsKey(name))
        {
            Debug.LogWarning($"Pool for {name} does not exist.");
            return;
        }
        Poolable poolable = go.GetOrAddComponent<Poolable>();
        pools[name].Push(poolable);
    }
    public Poolable Pop(GameObject origin, Transform parent, Vector2 pos)
    {
        if (origin == null) return null;
        string name = origin.name;
        name.Replace("(Clone)", "");
        if (!pools.ContainsKey(name))
            CreatePool(origin);
        Poolable p = pools[name].Pop(parent); 
        p.transform.localPosition = pos;
        return p;
    }

    public void Clear()
    {
        if(root != null)
            for(int i = 0; i < root?.childCount; i++)
                Object.Destroy(root?.GetChild(i)?.gameObject);
        pools.Clear();
    }
}

public class Pool
{
    public GameObject origin { get; private set; }
    public Transform root { get;private set; }
    Queue<Poolable> poolQueue= new();

    public void Init(GameObject origin, Transform parent, int count)
    {
        this.origin = origin;
        root = parent ?? new GameObject($"{origin.name}PoolRoot").transform;
        for (int i = 0; i < count; i++)
            Push(Create());
    }
    Poolable Create()
    {
        GameObject go = Object.Instantiate(origin, root);
        go.name = origin.name;
        return go.GetOrAddComponent<Poolable>();
    }
    public void Push(Poolable p)
    {
        if (p == null) return;
        p.gameObject.SetActive(false);
        p.transform.SetParent(root);
        p.IsUsing = false;
        poolQueue.Enqueue(p);
    }
    public Poolable Pop(Transform parent)
    {
        Poolable p;
        if(poolQueue.Count > 0)
            p = poolQueue.Dequeue();
        else
            p = Create();

        p.gameObject.SetActive(true);
        p.IsUsing = true;
        p.transform.SetParent(parent);
        return p;
    }

}
public class Poolable : MonoBehaviour
{
    public bool IsUsing;
    static bool IsQuitting = false;
    private void OnApplicationQuit()
    {
        IsQuitting = true;
    }
    private void OnDisable()
    {
        if (IsQuitting) return;
        if(Managers.Pool.FindPoolRoot(this) == null ||
          !Managers.Pool.FindPoolRoot(this).gameObject.activeSelf ||
          !transform.parent.gameObject.activeSelf) return;
        Managers.Pool.Push(gameObject);
    }
}
