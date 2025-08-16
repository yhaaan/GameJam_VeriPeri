using System.Collections.Generic;
using UnityEngine;

public class EffectManager
{
    Dictionary<string,GameObject> effectDic = new();
    Transform EffectParentTr;
    public void Init()
    {
        EffectParentTr = new GameObject("EffectParent").transform;
        Object.DontDestroyOnLoad(EffectParentTr);
        LoadEffects();
    }

    void LoadEffects()
    {
        effectDic.Clear();
        foreach (var item in Resources.LoadAll<GameObject>("Prefabs/Effects"))
            effectDic.Add(item.name.Replace("Explosion",""),item);
    }

    public GameObject GetEffect(string name)
    {
        if (effectDic.ContainsKey(name))
            return effectDic[name];
        return null;
    }
    public void ShowEffect(string ID, Vector2 position, float duration, Transform parent = null)
    {
        GameObject eff = GameObject.Instantiate(effectDic[ID], position, Quaternion.identity, parent??EffectParentTr);
        eff.GetComponent<ParticleSystem>().Play();
        Object.Destroy(eff, duration);
    }
}
