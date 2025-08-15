public class BattleManager : GameManager
{
    public bool isPlaying { get; set; }

    public override void Init()
    {
        events.Add(EventType.BattleStart, new BattleStart());
        events.Add(EventType.BattleEnd, new BattleEnd());
    }
}
