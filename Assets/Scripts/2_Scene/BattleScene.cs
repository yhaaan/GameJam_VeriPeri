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

        // map
        GameObject mapGO = Instantiate(Resources.Load<GameObject>("Prefabs/Battle/MapTemp"), Vector3.zero, Quaternion.identity);
        MapCreator mapCreator = mapGO.GetComponent<MapCreator>();
        mapCreator.Init();

        // Ball spawner
        GameObject spawnerGO = Object.Instantiate(Resources.Load<GameObject>("Prefabs/Battle/BallSpawner"), Vector3.zero, Quaternion.identity);
        BallSpawner spawner = spawnerGO.GetComponent<BallSpawner>();
        spawner.Init(mapGO.GetComponent<SpriteRenderer>());

        // score system & RGB system
        ScoreSystem score = gameObject.GetOrAddComponent<ScoreSystem>();
        score.Initialize();
        Managers.Battle.Score = score;

        RGBSystem rgb = gameObject.GetOrAddComponent<RGBSystem>();
        Managers.Battle.RGB = rgb;
    }
}