using UnityEngine;

public class BattleStart : GameEvent
{
    public BattleStart()
    {
        evt += GameStart;
    }
    protected override bool Condition()
    {
        return true;
    }

    void GameStart()
    {
        // start logic, the variables relating "Playing" should be set here
        Managers.Battle.isPlaying = true;

        // Ball spawner
        GameObject spawnerGO = Object.Instantiate(Resources.Load<GameObject>("Prefabs/Battle/BallSpawner"), Vector3.zero, Quaternion.identity);
        BallSpawner spawner = spawnerGO.GetComponent<BallSpawner>();
        spawner.Init();

    }
}
