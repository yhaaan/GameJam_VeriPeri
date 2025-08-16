public enum SceneType
{
    StartScene,
    MainScene,
    BattleScene,
    /// <summary>
    /// 운세 선택 씬
    /// </summary>
    FortuneScene,
    MemoryScene,
}

public enum Tags
{
    
}
public enum Layers
{
    Building,
    Ball,
    Boundary,
}

public enum  AudioType
{
    Master,
    BGM,
    SFX,
}

public enum EventType
{
    BattleStart,
    BattleEnd,
    BattleKillEnemy,
    BattleSpawnRandomBox,
}

public enum BallType
{
    None,
    Black,
    RGB,
    Mix,
}

public enum RandomBoxTarget
{
    Player,
    ColorBall,
}

public enum RandomBoxEffectPlayer
{
    None = 0,
    NumberOfUSB,
    MoveSpeed,
    Damage,
    AttackRate,
    SkillDamage,
    ResetR,
    ResetG,
    ResetB,
    IncreaseAttackRange,
    IncreaseSkillRange,
}

public enum RandomBoxEffectColorBall
{
    None = 0,
    Spawn50BlackBallOfSize3,
    Spawn30BlackBallOfSize5,
    Spawn50PRedBallOfSize3,
    Spawn30PRedBallOfSize5,
    Spawn50PBlueBallOfSize3,
    Spawn30PBlueBallOfSize5,
    Spawn50PGreenBallOfSize3,
    Spawn30PGreenBallOfSize5,
    IncreaseMaxBall30,
    IncreaseMaxBall50,
    ReGenerateHalfBalls,
}

public enum EffectType
{
    Orb
}

public enum SFX
{
    None = 0,
    ButtonEffect,
    ConnectUSB,
    NormalAttack,
    SelectCard,
    SpawnRandomBox,
    ThrowUSB,

}