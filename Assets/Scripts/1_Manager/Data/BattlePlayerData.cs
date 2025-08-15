public class BattlePlayerData
{
    public int numberOfUSB;
    public float moveSpeed;
    public float damage;
    public float attackRate;
    public float skillDamage;
    public float skillRate;
    public float RExp;
    public float GExp;
    public float BExp;

    public BattlePlayerData()
    {
        numberOfUSB = 1;
        moveSpeed = 1.0f;
        damage = 1.0f;
        attackRate = 1.0f; // 1 attack per second
        skillDamage = 5.0f;
        skillRate = 5.0f; // 1 attack per 5 seconds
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
                numberOfUSB++;
                break;
            case RandomBoxEffectPlayer.MoveSpeed:
                moveSpeed /= 1.1f;
                break;
            case RandomBoxEffectPlayer.Damage:
                damage += 1;
                break;
            case RandomBoxEffectPlayer.AttackRate:
                attackRate *= 1.2f;
                break;
            case RandomBoxEffectPlayer.SkillDamage:
                skillDamage += 3;
                break;
            case RandomBoxEffectPlayer.SkillRate:
                skillRate /= 1.2f;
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