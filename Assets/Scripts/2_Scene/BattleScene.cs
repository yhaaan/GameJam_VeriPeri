using UnityEngine;

public class BattleScene: BaseScene
{
       public override SceneType sceneType { get; protected set; }
    protected override void Init()
    {
        base.Init();
        sceneType = SceneType.BattleScene;

        Managers.Battle.Init();
        Managers.Battle.events[EventType.BattleStart].ExecuteEvent();

        // UI
        Managers.UI.ShowSceneUI<BattleSceneUI>().Init();
    }
}