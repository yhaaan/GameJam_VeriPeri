using System;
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
    [Range(0, 100)] public int luck; // 운세 수치(선택적)
}
