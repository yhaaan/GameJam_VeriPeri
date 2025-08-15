public class RandomBoxUse : GameEvent
{
    public TableRandomBox table;
    public RandomBoxUse()
    {
        evt += ApplyItem;
    }
    protected override bool Condition()
    {
        return true;
    }

    void ApplyItem()
    {
        if (table.target == RandomBoxTarget.Player)
            Managers.Battle.battlePlayerData.GiveBuff(table.effectPlayer);
        else if (table.target == RandomBoxTarget.ColorBall)
            Managers.Battle.battleBallSpawner.UseRandomItemOnBallSpawner(table.effectBall);
    }
}