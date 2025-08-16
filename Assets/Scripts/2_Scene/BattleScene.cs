using UnityEngine;

public class BattleScene: BaseScene
{
       public override SceneType sceneType { get; protected set; }
    protected override void Init()
    {
        base.Init();
        sceneType = SceneType.BattleScene;

        Managers.Pool.Clear();
        Managers.UI.ClearPopupStack();
        Managers.Battle.Init();
        Managers.Battle.events[EventType.BattleStart].ExecuteEvent();

        // map
        GameObject mapGO = Instantiate(Resources.Load<GameObject>("Prefabs/Battle/HexaMap"), Vector3.zero, Quaternion.identity);
        MapCreator mapCreator = mapGO.GetComponent<MapCreator>();
        mapCreator.Init();

        // score system & RGB system
        ScoreSystem score = gameObject.GetOrAddComponent<ScoreSystem>();
        score.Initialize();
        Managers.Battle.Score = score;

        RGBSystem rgb = gameObject.GetOrAddComponent<RGBSystem>();
        Managers.Battle.RGB = rgb;

        gameObject.GetOrAddComponent<GradeSystem>();
        gameObject.GetOrAddComponent<MemoryRepository>();
        Managers.Battle.eval = gameObject.GetOrAddComponent<RunResultEvaluator>();

        // Ball spawner
        GameObject spawnerGO = Object.Instantiate(Resources.Load<GameObject>("Prefabs/Battle/BallSpawner"), Vector3.zero, Quaternion.identity);
        BallSpawner spawner = spawnerGO.GetComponent<BallSpawner>();
        spawner.Init(mapGO.FindChild<SpriteRenderer>("BG"));

        // UI
        Managers.UI.ShowSceneUI<BattleSceneUI>().Init();

        // 운세 효과 적용
        FortuneEffectApplier.Instance.ApplyFromContext();

        Managers.Sound.PlayBGM("BGM", true);
    }
}