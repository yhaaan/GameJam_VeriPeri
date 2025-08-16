using UnityEngine;

public enum MemoryGrade { B, A, S, SS, SSS }

/// <summary>
/// 등급 산출 시스템: RGB 도달치와 블랙 점수를 기반으로 기억 구슬 등급 및 보너스를 계산합니다.
/// README의 규칙을 코드로 반영합니다.
/// </summary>
public class GradeSystem : MonoBehaviour
{
    [Header("Bonus By Grade")]
    public int bonusB = 0;
    public int bonusA = 50;
    public int bonusS = 1000;
    public int bonusSS = 3000;
    public int bonusSSS = 10000;

    /// <summary>
    /// RGB와 블랙 점수, 플레이 총점 등을 입력 받아 최종 등급을 계산합니다.
    /// </summary>
    public MemoryGrade EvaluateGrade(int R, int G, int B, int blackScore, int totalScore)
    {
        // RGB 등급 판정
        var rgbBand = GetRgbBand(R, G, B); // 0=SSS(정확), 1=SS, 2=S, 3=A, 4=B

        // SSS 직접 조건
        if (rgbBand == 0)
            return MemoryGrade.SSS;

        // 블랙 점수와 밴드 기반 업그레이드
        if (rgbBand == 1 && blackScore >= 700) // SS급 + 블랙≥700 → SSS
            return MemoryGrade.SSS;
        if (rgbBand == 2 && blackScore >= 500) // S급 + 블랙≥500 → SS
            return MemoryGrade.SS;
        if (rgbBand == 3 && blackScore >= 300) // A급 + 블랙≥300 → S
            return MemoryGrade.S;
        if (rgbBand == 4 && blackScore >= 300) // B급 + 블랙≥300 → A
            return MemoryGrade.A;

        // 밴드에 따른 기본 등급 매핑
        switch (rgbBand)
        {
            case 1: return MemoryGrade.SS;
            case 2: return MemoryGrade.S;
            case 3: return MemoryGrade.A;
            default:
                // B 조건: 최소 플레이 총 점수 1000 이상이어야 B, 아니면 B 유지(실패는 별도 처리)
                if (totalScore >= 1000) return MemoryGrade.B;
                return MemoryGrade.B;
        }
    }

    /// <summary>등급에 따른 추가 점수(보너스)를 반환합니다.</summary>
    public int GetBonus(MemoryGrade grade)
    {
        return grade switch
        {
            MemoryGrade.SSS => bonusSSS,
            MemoryGrade.SS => bonusSS,
            MemoryGrade.S => bonusS,
            MemoryGrade.A => bonusA,
            _ => bonusB
        };
    }

    /// <summary>
    /// RGB 밴드 계산: 목표 패턴과의 채널별 오차 max로 구간화
    /// 0=정확일치(SSS), 1=±20(SS), 2=±50(S), 3=±70(A), 4=그 외(B)
    /// </summary>
    public int GetRgbBand(int R, int G, int B)
    {
        Vector3Int[] targets =
        {
            new Vector3Int(255,255,255),
            new Vector3Int(255,0,0),
            new Vector3Int(0,255,0),
            new Vector3Int(0,0,255),
        };

        int best = int.MaxValue;
        foreach (var t in targets)
        {
            int d = Mathf.Max(Mathf.Abs(R - t.x), Mathf.Abs(G - t.y), Mathf.Abs(B - t.z));
            if (d < best) best = d;
        }

        if (best == 0) return 0;
        if (best <= 20) return 1;
        if (best <= 50) return 2;
        if (best <= 70) return 3;
        return 4;
    }
}
