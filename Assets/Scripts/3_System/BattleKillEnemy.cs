using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BattleKillEnemy : GameEvent
{
    static Dictionary<string, Color> colorDic = new();
    public ColorBall deadBall;
    public BattleKillEnemy()
    {
        evt += OnEnemyKilled;

        if(colorDic.Count == 0)
        {
            colorDic.Add("R", Color.red);
            colorDic.Add("G", Color.green);
            colorDic.Add("B",Color.blue);
            colorDic.Add("M", Color.magenta);
            colorDic.Add("C", Color.cyan);
            colorDic.Add("Y", Color.yellow);
            colorDic.Add("D", Color.black);
        }
    }
    protected override bool Condition()
    {
        if (deadBall.GetHPStatus())
            return true;
        return false;
    }

    void OnEnemyKilled()
    {
        Color c = deadBall.color;
        string id = JudgeClosestColorID(c);
        Managers.Effect.ShowEffect(id,deadBall.transform.position,1f);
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

    private string JudgeClosestColorID(Color c)
    {
        float distance = 100f;
        string result = "";
        foreach(var sCpair in colorDic)
        {
            string id = sCpair.Key;
            Color color = sCpair.Value;
            Vector3 vec = new Vector3(color.r, color.g, color.b);
            Vector3 v = new Vector3(c.r, c.g, c.b);
            Debug.Log(Vector3.Distance(vec, v));
            if(Vector3.Distance(vec,v) < distance)
            {
                distance = Vector3.Distance(vec, v);
                result = id;
            }
        }
        return result;
    }
}
