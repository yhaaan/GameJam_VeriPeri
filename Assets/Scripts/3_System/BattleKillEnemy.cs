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
//        Managers.Battle.ExpScore += deadBall.size;
        Managers.Battle.Score.AddExperience(deadBall.cType, deadBall.size);
//        Managers.Battle.RGB.AddColorRGB((int)(deadBall.color.r*255), (int)(deadBall.color.g*255), (int)(deadBall.color.b*255));
        Managers.Battle.RGB.AddColor(deadBall.color,deadBall.size);
        Managers.Battle.battlePlayerData.AddColorExp(deadBall);
        (Managers.Battle.events[EventType.BattleSpawnRandomBox] as BattleSpawnRandomBox).position = deadBall.transform.position;
        Managers.Battle.events[EventType.BattleSpawnRandomBox].ExecuteEvent();
        (Managers.UI.sceneUI as BattleSceneUI)?.UpdateScoreTxt();
        Managers.Pool.Push(deadBall.gameObject);
    }
}
