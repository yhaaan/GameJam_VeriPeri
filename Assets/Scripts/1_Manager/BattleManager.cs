using Cysharp.Threading.Tasks;

public class BattleManager : GameManager
{
    public bool isPlaying { get; set; }
    public int maxBallCount { get; set; } = 200;
    public int ExpScore { get; set; }

    public override void Init()
    {
        ExpScore = 0;
        events.Add(EventType.BattleStart, new BattleStart());
        events.Add(EventType.BattleEnd, new BattleEnd());
        events.Add(EventType.BattleKillEnemy, new BattleKillEnemy());
        maxBallCount = 200; // Initial value, can be set dynamically
        BattleGrowth(300, 50).Forget();
        BattleGrowth(600, 50).Forget();
    }
    async UniTaskVoid BattleGrowth(int scoreThres, int addingValue)
    {
        await UniTask.WaitUntil(() => isPlaying); // delay for the game to start
        await UniTask.WaitUntil(() => ExpScore >= scoreThres || !isPlaying);
        maxBallCount += addingValue;
    }
}
