public class BattleEnd : GameEvent
{
    public BattleEnd()
    {
        evt += GameEnd;
    }
    
    protected override bool Condition()
    {
        return true;
    }
    void GameEnd()
    {
        // end logic, the variables relating "Playing" should be set here
        Managers.Battle.isPlaying = false;
        Managers.UI.ShowPopupUI<UIPopupEndOfBattle>().Init();
    }
}
