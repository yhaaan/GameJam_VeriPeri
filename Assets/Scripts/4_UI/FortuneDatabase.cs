using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 오늘의 운세 데이터베이스. 10개 내외의 FortuneData를 참조합니다.
/// </summary>
[CreateAssetMenu(fileName = "FortuneDatabase", menuName = "Game/Fortune Database", order = 1)]
// 랜덤 생성
public class FortuneDatabase : ScriptableObject
{
    public List<FortuneData> items = new List<FortuneData>();
}
