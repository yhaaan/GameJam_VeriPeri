using UnityEngine;

/// <summary>
/// 씬 간 공유되는 게임 컨텍스트(오늘의 운세 선택 결과 등)를 보관하는 싱글턴.
/// </summary>
public class GameContext : Singleton<GameContext>
{

    [Header("Fortune Selection")]
    public FortuneData selectedFortune; // 사용자가 고른 카드 결과
}
