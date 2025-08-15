using System.Linq;
using UnityEngine;

public static class Extension
{
    public static T FindChild<T>(this GameObject go, string name) where T : Object
    {
        return go.GetComponentsInChildren<T>().FirstOrDefault(child => child.name == name);
    }
    public static T GetOrAddComponent<T>(this GameObject go) where T : Component
    {
        T comp = go.GetComponent<T>();
        if(comp == null)
            comp = go.AddComponent<T>();
        return comp;
    }
}