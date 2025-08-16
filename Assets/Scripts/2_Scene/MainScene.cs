using UnityEngine.UI;
using UnityEngine;

public class MainScene : BaseScene
{
    public override SceneType sceneType { get => throw new System.NotImplementedException(); protected set => throw new System.NotImplementedException(); }

    protected override void Init()
    {
        base.Init();
        Managers.Sound.PlayBGM("BGM");
    }

    public void PlayButtonBGM() => Managers.Sound.PlaySFX(nameof(SFX.ButtonEffect));
    
}