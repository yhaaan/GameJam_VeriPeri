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
}

public enum BallType
{
    None,
    Black,
    RGB,
    Mix,
}