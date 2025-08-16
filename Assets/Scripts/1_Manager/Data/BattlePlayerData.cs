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
        attack = 0.5f + FortuneEffectApplier.Instance.PlayerAllBaseStatsPlusValue;
        attackRate = 1.0f + FortuneEffectApplier.Instance.PlayerAllBaseStatsPlusValue;
        attackRange = 3.0f + FortuneEffectApplier.Instance.PlayerAllBaseStatsPlusValue;
        speed = 3.0f + FortuneEffectApplier.Instance.PlayerAllBaseStatsPlusValue;
        skillAttack = 1.0f + FortuneEffectApplier.Instance.PlayerAllBaseStatsPlusValue;
        skillRange = 5.0f + FortuneEffectApplier.Instance.PlayerAllBaseStatsPlusValue;
        skillUsbCount = FortuneEffectApplier.Instance.InitialUSBCount + FortuneEffectApplier.Instance.PlayerAllBaseStatsPlusValue;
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