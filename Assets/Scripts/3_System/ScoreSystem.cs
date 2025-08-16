using System;
using UnityEngine;

/// <summary>
/// 점수 시스템 (경험 점수와 블랙 구슬 점수 누적 관리).
/// - 경험 점수: 경험 구슬의 크기 합(크기 1~5 그대로). 기본 테이블은 [1,2,3,4,5].
/// - 블랙 점수: 블랙 타입 구슬에서 획득한 경험 점수의 누적 합.
/// - 외부에서 사용할 수 있는 변경 이벤트 제공.
/// </summary>
public class ScoreSystem : MonoBehaviour
{
    [Header("Score Settings")]
    [Tooltip("크기별 점수 테이블 (index 0=크기1, 4=크기5)")]
    public int[] scoreBySize = new int[5] { 1000, 20, 30, 40, 50 };
    [Tooltip("블랙 구슬 점수 배수(운세 적용용). 경험 점수 자체는 이 배수의 영향을 받지 않습니다.")]
    public float blackScoreMul = 1f;

    /// <summary>총 경험 점수(크기 합)</summary>
    public int ExperienceScore { get; private set; }
    /// <summary>블랙 구슬로 획득한 경험 점수</summary>
    public int BlackScore { get; private set; }
    /// <summary>수집한 구슬 수</summary>
    public int OrbsCollected { get; private set; }

    /// <summary>
    /// 점수 변경 이벤트 (경험 점수, 블랙 점수)
    /// </summary>
    public event Action<int, int> OnScoresChanged;

    // 하위 호환(사용 중이면 유지): 단일 점수 변경 이벤트
    public event Action<int> OnScoreChanged;

    public void Initialize()
    {
        ExperienceScore = 0;
        BlackScore = 0;
        OrbsCollected = 0;
        blackScoreMul = blackScoreMul * FortuneEffectApplier.Instance.BlackScoreMultiplier;
        OnScoresChanged?.Invoke(ExperienceScore, BlackScore);
        OnScoreChanged?.Invoke(ExperienceScore);
    }

    /// <summary>
    /// 크기(1~5)에 따른 점수를 반환합니다.
    /// </summary>
    public int GetPointsForSize(int size)
    {
        int clamped = Mathf.Clamp(size, 1, 5);
        int idx = clamped - 1;
        return (scoreBySize != null && scoreBySize.Length >= 5) ? scoreBySize[idx] : clamped;
    }

    /// <summary>
    /// 경험 점수를 추가합니다. (색 타입 포함 → 블랙 점수 누적용)
    /// </summary>
    public void AddExperience(ColorType colorType, int size)
    {
        int add = GetPointsForSize(size);
        ExperienceScore = Mathf.Max(0, ExperienceScore + add);
        if (colorType == ColorType.Black)
        {
            // 블랙 점수도 크기 테이블(scoreBySize)을 그대로 활용
            int blackAdd = Mathf.RoundToInt(add * Mathf.Max(0f, blackScoreMul));
            BlackScore = Mathf.Max(0, BlackScore + blackAdd);
        }
        OrbsCollected++;
        OnScoresChanged?.Invoke(ExperienceScore, BlackScore);
        OnScoreChanged?.Invoke(ExperienceScore);
    }

    /// <summary>
    /// (하위 호환) 색 타입 없이 크기만으로 경험 점수를 추가합니다.
    /// </summary>
    public void AddScoreForSize(int size)
    {
        int add = GetPointsForSize(size);
        ExperienceScore = Mathf.Max(0, ExperienceScore + add);
        OrbsCollected++;
        OnScoresChanged?.Invoke(ExperienceScore, BlackScore);
        OnScoreChanged?.Invoke(ExperienceScore);
    }
}
