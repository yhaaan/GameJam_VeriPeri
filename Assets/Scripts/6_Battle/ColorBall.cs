using JetBrains.Annotations;
using System.Collections;
using UnityEngine;

public class ColorBall : MonoBehaviour
{
    public ColorType cType;
    public Color color { get; private set; }
    public int size { get; set; }

    float HP, maxHP;

    public void Init(Color c, int size)
    {
        // Set the color of the ball
        color = c;
        GetComponent<SpriteRenderer>().color = color;
        this.size = size;

        // initialize HP
        // for temporary
        maxHP = 
            size == 1? 1:
            size == 2? 2:
            size == 3? 3:
            size == 4? 8:
            size == 5? 10:
            1; // Example: max HP is 10 times the size
        HP = maxHP;
    }
    private void OnDisable()
    {
        HP = maxHP;
    }

    public float GetHP() => HP;
    public bool GetHPStatus()
        => HP <= 0 ? true : false;

    void CheckBallDeath()
    {
        if (HP > 0) return;
        if (transform.childCount > 0)
        {
            foreach (Hook hook in transform.GetComponentsInChildren<Hook>())
            {
                if (hook != null)
                {
                    hook.transform.SetParent(null);
                    hook.StartReturning();
                }
            }
            
        }
        (Managers.Battle.events[EventType.BattleKillEnemy] as BattleKillEnemy).deadBall = this;
        Managers.Battle.events[EventType.BattleKillEnemy].ExecuteEvent();
        // give score
    }


    public void ApplyDamage(float damage)
    {
        Debug.Log("Damaged! : "+ damage + " Hp: " + HP);
        Instantiate(Resources.Load<GameObject>("Prefabs/Battle/hit"), transform.position, Quaternion.identity);
        HP -= damage;
        CheckBallDeath();
    }
}
