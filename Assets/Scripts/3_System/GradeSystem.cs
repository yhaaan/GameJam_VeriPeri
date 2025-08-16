using UnityEngine;

/// <summary>
/// 등급 판정 및 보너스 계산.
/// README 규칙에 따라 RGB 패턴 거리와 블랙 점수, 총점 조건을 반영합니다.
/// </summary>
public static class GradeSystem
{
    public enum MemoryGrade { B, A, S, SS, SSS }

    /// <summary>
    /// RGB, 블랙 점수, 총 경험 점수 기준으로 등급을 판정합니다.
    /// </summary>
    public static MemoryGrade EvaluateGrade(int r, int g, int b, int blackScore, int experienceScore)
    {
        // 최소 총점 1000 미만이면 B로 강등
        if (experienceScore < 1000)
            return MemoryGrade.B;

        int dStar = MinChebyshevToTargets(r, g, b);

        // 정확 일치
        if (dStar == 0)
            return MemoryGrade.SSS;

        // 밴드별 RGB 등급
        bool isSSRGB = dStar <= 20;
        bool isSRGB = dStar <= 50;
        bool isARGB = dStar <= 70;

        // 블랙 점수 조건 결합
        if (isSSRGB && blackScore >= 700) return MemoryGrade.SSS;
        if (isSRGB && blackScore >= 500) return MemoryGrade.SS;
        if (isARGB && blackScore >= 300) return MemoryGrade.S;

        if (isSSRGB) return MemoryGrade.SS;
        if (isSRGB) return MemoryGrade.S;
        if (isARGB) return MemoryGrade.A;
        return MemoryGrade.B;
    }

    /// <summary>
    /// 등급별 추가 점수.
    /// </summary>
    public static int GetBonus(MemoryGrade grade)
    {
        switch (grade)
        {
            case MemoryGrade.SSS: return 10000;
            case MemoryGrade.SS: return 3000;
            case MemoryGrade.S: return 1000;
            case MemoryGrade.A: return 50;
            default: return 0;
        }
    }

    /// <summary>
    /// 추억 구슬 생성 확률(등급별).
    /// </summary>
    public static float GetMemoryProbability(MemoryGrade grade)
    {
        switch (grade)
        {
            case MemoryGrade.SSS: return 1.0f; // 100%
            case MemoryGrade.SS: return 0.8f;  // 80%
            case MemoryGrade.S: return 0.6f;   // 60%
            case MemoryGrade.A: return 0.3f;   // 30%
            default: return 0.1f;              // 10%
        }
    }

    // 내부: 타겟 패턴 집합에 대한 Chebyshev 거리 최소값(d*)
    private static int MinChebyshevToTargets(int r, int g, int b)
    {
        Vector3Int[] P = new Vector3Int[]
        {
            new Vector3Int(255,255,255),
            new Vector3Int(255,0,0),
            new Vector3Int(0,255,0),
            new Vector3Int(0,0,255),
        };
        int min = int.MaxValue;
        foreach (var p in P)
        {
            int d = Mathf.Max(Mathf.Abs(r - p.x), Mathf.Abs(g - p.y), Mathf.Abs(b - p.z));
            if (d < min) min = d;
        }
        return min;
    }
}
