using UnityEngine;
using UnityEngine.EventSystems;

public class TestScene : BaseScene
{
    public override SceneType sceneType { get; protected set; }

    protected override void Init()
    {
        base.Init();
        Managers.UI.FindCanvas();
    }
}