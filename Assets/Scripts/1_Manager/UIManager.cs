using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UIManager
{
    public UIScene sceneUI;
    Stack<UIPopup> popupStack = new();
    Canvas canvas;

    public Canvas FindCanvas()
    {
        if (canvas == null)
        {
            foreach (var item in Object.FindObjectsOfType<Canvas>())
            {
                if (item.transform.parent == null)
                {
                    canvas = item;
                    break;
                }
            }
        }
        // secondly instantiate canvas from resources
        if (canvas == null)
            canvas = Object.Instantiate(Resources.Load<GameObject>("Prefabs/UI/Canvas")).GetComponent<Canvas>();
        return canvas;
    }

    #region Invoke ui from resources
    public T ShowSceneUI<T>(string name = null, Transform canvasTr = null) where T : UIScene
    {
        if (string.IsNullOrEmpty(name))
            name = typeof(T).Name;
        if (canvasTr == null)
            canvasTr = FindCanvas().transform;

        GameObject go =
            Object.Instantiate(Resources.Load<GameObject>($"Prefabs/UI/Scene/{name}"), canvasTr);
        T ui = go.GetOrAddComponent<T>();
//        foreach (var item in ui.gameObject.GetComponentsInChildren<Button>())
//        {
//            item.onClick.AddListener(() => Managers.Sound.PlaySFX(nameof(SFX.ButtonEffect)));
//        }
        sceneUI = ui;

        return ui;
    }

    public T ShowPopupUI<T>(string name = null, Transform canvasTr = null) where T : UIPopup
    {
        if (string.IsNullOrEmpty(name))
            name = typeof(T).Name;
        if (popupStack.Any(p => p is T))
        {
            Debug.LogWarning($"Popup {name} is already opened.");
            return popupStack.FirstOrDefault(p => p is T) as T;
        }
        if (canvasTr == null)
            canvasTr = FindCanvas().transform;
        GameObject go =
            Object.Instantiate(Resources.Load<GameObject>($"Prefabs/UI/Popup/{name}"), canvasTr);
        T ui = go.GetOrAddComponent<T>();
        foreach (var item in ui.gameObject.GetComponentsInChildren<Button>())
        {
            item.onClick.AddListener(() => Managers.Sound.PlaySFX(nameof(SFX.ButtonEffect)));
        }
        popupStack.Push(ui);
        return ui;
    }

    public T ShowSlotUI<T>(Transform parent, string name = null) where T : UISlot
    {
        if (string.IsNullOrEmpty(name))
            name = typeof(T).Name;
        GameObject go =
            Object.Instantiate(Resources.Load<GameObject>($"Prefabs/UI/Slot/{name}"), parent);
        T ui = go.GetOrAddComponent<T>();
        foreach (var item in ui.gameObject.GetComponentsInChildren<Button>())
        {
            item.onClick.AddListener(() => Managers.Sound.PlaySFX(nameof(SFX.ButtonEffect)));
        }
        return ui;
    }
    #endregion

    public T FindPopup<T>() where T : UIPopup
    => popupStack.FirstOrDefault(p => p is T) as T;

    public void ClosePopupUI<T>() where T : UIPopup
    {
        if (popupStack.Count == 0)
            return;

        if (popupStack.Peek() is T popup)
        {
            Object.Destroy(popup.gameObject);
            popupStack.Pop();
        }
        else
        {
            Debug.LogWarning($"Popup {typeof(T).Name} is not on the top of the stack.");
        }
    }

    public void ClosePopupUI()
    {
        if(popupStack.Count == 0)
            return;
        Object.Destroy(popupStack.Pop().gameObject);
    }

    public void CloseAllPopupUI()
    {
        while (popupStack.Count > 0) 
            CloseAllPopupUI();
    }

    // below method is required when the scene is changed
    public void ClearPopupStack()
    {
        popupStack.Clear();
    }

}
