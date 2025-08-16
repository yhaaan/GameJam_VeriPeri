using System;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// 오늘의 운세 데이터 한 항목. ScriptableObject로 10개 정도 만들어 사용합니다.
/// </summary>
// [CreateAssetMenu(fileName = "FortuneData", menuName = "Game/Fortune Data", order = 0)]
[Serializable]
public class FortuneData
{
    [TextArea(1, 2)] public string title;  // 카드 제목
    [TextArea(2, 5)] public string description; // 설명
    public float scale = 1f;
    public FortuneDataType type;
    [Tooltip("카드 표시 색(예: #FFDF7D). TMP <color>에 사용")]
    public string colorHex = "#FFFFFF";
}

public enum FortuneDataType
{
    // 1 나는야 럭키가이~ 랜덤 박스 소환 2배!!
    [InspectorName("랜덤 박스 소환 배수")] RandomBoxCountMultiplier,
    // 2 빠빠빨간맛~ 얻는 R값 3배!
    [InspectorName("R 채널 획득 배수")] RGBRedGainMultiplier,
    // 3 초록인간의 초록한 하루 얻는 G값 3배!
    [InspectorName("G 채널 획득 배수")] RGBGreenGainMultiplier,
    // 4 블루웬즈데이 얻는 B값 3배!
    [InspectorName("B 채널 획득 배수")] RGBBlueGainMultiplier,
    // 5 내 심장의 색깔은 블랙 검은 구슬의 점수 2배 증가!
    [InspectorName("블랙 구슬 점수 배수")] BlackScoreMultiplier,
    // 6 강인한 하루 플레이어의 모든 기본 수치 +1
    [InspectorName("플레이어 기본 스탯 +N")] PlayerAllBaseStatsPlus,
    // 7 USB 업데이트 처음 USB 수 3개로 시작
    [InspectorName("시작 USB 개수")] InitialUSBCount,
    // 8 구슬구슬구슬 최대 구슬 생성 +100
    [InspectorName("최대 구슬 생성 +N")] MaxOrbsPlus,
    // 9 묻고 떠블로 가! 얻는 R,G,B 값 2배!
    [InspectorName("RGB 전체 획득 배수")] RGBAllGainMultiplier,
    // 10 고민하지 말고 ㄱ 게임 중 한 번 RGB 값 초기화 가능
    // [InspectorName("1회 RGB 초기화 해금")] OneTimeRGBResetUnlock,
}