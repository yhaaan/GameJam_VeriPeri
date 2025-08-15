using System.Collections.Generic;
using System.Linq;

public class BattleKillEnemy : GameEvent
{
    public ColorBall deadBall;
    public BattleKillEnemy()
    {
        evt += OnEnemyKilled;
    }
    protected override bool Condition()
    {
        if (deadBall.GetHPStatus())
            return true;
        return false;
    }

    void OnEnemyKilled()
    {
        // Logic for when an enemy is killed
        Managers.Battle.ExpScore += deadBall.size;
        (Managers.UI.sceneUI as BattleSceneUI)?.UpdateScoreTxt();
    }
}
