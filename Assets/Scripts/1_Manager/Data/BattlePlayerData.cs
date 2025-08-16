public class BattlePlayerData
{
    public float attack; //평타 공격력
    public float attackRate; //평타 공격 주기 *
    public float attackRange; //평타 공격 범위 *
    public float speed; //이동 속도 *
    public float skillAttack; //스킬 공격력
    public float skillRange; //스킬 공격 범위 *
    public int skillUsbCount; // 최대 사용개수 *
    
    public float RExp;
    public float GExp;
    public float BExp;

    public BattlePlayerData()
    {
        attack = 0.5f;
        attackRate = 1.0f;
        attackRange = 3.0f;
        speed = 3.0f;
        skillAttack = 1.0f; 
        skillRange = 5.0f; 
        skillUsbCount = 1;
        RExp = 0.0f;
        GExp = 0.0f;
        BExp = 0.0f;
    }
    public void AddColorExp(ColorBall ball)
    {

    }
    public void GiveBuff(RandomBoxEffectPlayer effect)
    {
        switch(effect)
        {
            case RandomBoxEffectPlayer.NumberOfUSB:
                skillUsbCount++;
                break;
            case RandomBoxEffectPlayer.MoveSpeed:
                speed += 1f;
                break;
            case RandomBoxEffectPlayer.Damage:
                attack += 1;
                break;
            case RandomBoxEffectPlayer.AttackRate:
                attackRate += 1f;
                break;
            case RandomBoxEffectPlayer.SkillDamage:
                skillAttack += 3;
                break;
            case RandomBoxEffectPlayer.ResetR:
                RExp.Equals(0.0f);
                break;
            case RandomBoxEffectPlayer.ResetG:
                GExp.Equals(0.0f);
                break;
            case RandomBoxEffectPlayer.ResetB:
                BExp.Equals(0.0f);
                break;
        }
    }
}