using UnityEngine;
using UnityEngine.EventSystems;

public abstract class BaseScene : MonoBehaviour
{
    public abstract SceneType sceneType { get; protected set; }

    void Start() => Init();

    protected virtual void Init()
    {
        EventSystem evtSystem = GameObject.FindObjectOfType<EventSystem>();
        if (evtSystem == null)
            Instantiate(Resources.Load("Prefabs/UI/EventSystem")).name = "@EventSystem";
    }
}