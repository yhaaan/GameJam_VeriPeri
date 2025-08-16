using Cysharp.Threading.Tasks;
using System.Collections.Generic;

public class BattleManager : GameManager
{
    public BattlePlayerData battlePlayerData { get; set; }
    public BallSpawner battleBallSpawner { get; set; }
    public bool isPlaying { get; set; }
    public int maxBallCount { get; set; } = 200;

    public RGBSystem RGB {get;set;}
    public ScoreSystem Score { get; set; }
    public int CompletedScore { get; set; }
    public RunResultEvaluator eval { get; set; }

    public override void Init()
    {
        battlePlayerData = new BattlePlayerData();
        RGB = null;
        Score = null;
        isPlaying = false;
        events = new Dictionary<EventType, GameEvent>();
        events.Add(EventType.BattleStart, new BattleStart());
        events.Add(EventType.BattleEnd, new BattleEnd());
        events.Add(EventType.BattleKillEnemy, new BattleKillEnemy());
        events.Add(EventType.BattleSpawnRandomBox, new BattleSpawnRandomBox());
        var additionalBallCount = FortuneEffectApplier.Instance?.MaxBallPlus;
        maxBallCount = 200 + (additionalBallCount ?? 0); // Initial value, can be set dynamically
//        BattleGrowth(300, 50).Forget();
//        BattleGrowth(600, 50).Forget();
    }
    async UniTaskVoid BattleGrowth(int scoreThres, int addingValue)
    {
        await UniTask.WaitUntil(() => isPlaying); // delay for the game to start
        await UniTask.WaitUntil(() => Score.ExperienceScore >= scoreThres || !isPlaying);
        maxBallCount += addingValue;
    }
}
