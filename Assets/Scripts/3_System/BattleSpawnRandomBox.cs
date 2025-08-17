using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class BattleSpawnRandomBox : GameEvent
{
    GameObject boxPref;
    public Vector2 position;
    int[] spawnScoreCondition = {50,100,200,500,1000,1100, 1200,1500,2000};
    int[] grantBoxCount = { 1, 1, 1, 2, 3, 1, 1, 2, 3 };
    int currentAchievedIndex = -1;
    public BattleSpawnRandomBox()
    {
        boxPref = Resources.Load<GameObject>("Prefabs/Battle/RandomBox");
        Managers.Pool.CreatePool(boxPref);
        currentAchievedIndex = -1;
        evt += SpawnRandomBox;
    }
    protected override bool Condition()
    {
        if (position == null) return false;
        if (currentAchievedIndex+1 >= grantBoxCount.Length) return false;
        if(Managers.Battle.Score.ExperienceScore > Managers.Table.tableSpawnBox[currentAchievedIndex+1].thresholdScore)
        //if(Managers.Battle.ExpScore > spawnScoreCondition[currentAchievedIndex+1])
        {
            currentAchievedIndex++;
            return true;
        }
        return false;
    }
    void SpawnRandomBox()
    {
        // Logic to spawn a random box in the battle
        List<Vector2> positionList = new();
        var scale = FortuneEffectApplier.Instance.RandomBoxCountMultiplier;
        for (int i = 0; i < Managers.Table.tableSpawnBox[currentAchievedIndex].numberOfBox * scale; i++)
        {
            Vector2 pos;
            bool CloseToExistingBox = false;
            do
            {
                CloseToExistingBox = false;
                pos = position + new Vector2(Random.Range(-7, 7), Random.Range(-7, 7));
                foreach (var existingPos in positionList)
                    if (Vector2.Distance(pos, existingPos) < Mathf.Sqrt(2f))
                        CloseToExistingBox = true;

            } while (CloseToExistingBox);
            positionList.Add(pos);
            Managers.Pool.Pop(boxPref, null, pos).GetComponent<RandomBox>().Init();
            Managers.Sound.PlayBGM(nameof(SFX.SpawnRandomBox));
//            GameObject box = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/Battle/RandomBox"), pos, Quaternion.identity);
//            box.GetComponent<RandomBox>().Init();
        }
//        Debug.Log("Spawn random box at player position");
//        Managers.Battle.SpawnRandomBox();
    }
}
