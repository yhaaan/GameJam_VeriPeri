using UnityEngine;

/// <summary>
/// 한 판 종료 시 결과를 평가하여 등급과 총점을 계산합니다.
/// - EvaluateNow: 등급/보너스/최종 점수 계산만 수행(추억구슬 생성은 별도 메서드에서 처리)
/// - TryCreateMemoryFromLast / TryCreateMemory: 등급별 확률로 추억구슬 생성 로직 분리
/// </summary>
public class RunResultEvaluator : Singleton<RunResultEvaluator>
{
    public ScoreSystem scoreSystem;
    public RGBSystem rgbSystem;

    public GradeSystem.MemoryGrade grade; // 마지막 계산 등급

    // 마지막 계산 결과(추억구슬 생성 시 사용)
    private int _lastR, _lastG, _lastB;
    private int _lastFinalScore;

    [ContextMenu("Evaluate Now")]
    public int EvaluateNow()
    {
        if (!scoreSystem) scoreSystem = FindObjectOfType<ScoreSystem>();
        if (!rgbSystem) rgbSystem = FindObjectOfType<RGBSystem>();

        if (!scoreSystem || !rgbSystem)
        {
            Debug.LogWarning("Evaluator: 필요한 시스템이 없습니다.");
            return 0;
        }

        // 경험 점수 미달 체크(실패 처리 지점은 게임 규칙에 맞춰 확장)
        if (scoreSystem.ExperienceScore < 1000)
        {
            Debug.Log("게임 실패: 경험 점수 미달");
            return 0;
        }

        int preliminaryTotal = scoreSystem.ExperienceScore;

        // 등급 계산(README 정책)
        int r = Mathf.RoundToInt(Mathf.Clamp(rgbSystem.R, 0, 255));
        int g = Mathf.RoundToInt(Mathf.Clamp(rgbSystem.G, 0, 255));
        int b = Mathf.RoundToInt(Mathf.Clamp(rgbSystem.B, 0, 255));
        var computedGrade = GradeSystem.EvaluateGrade(r, g, b, scoreSystem.BlackScore, preliminaryTotal);
        int bonus = GradeSystem.GetBonus(computedGrade);
        int finalTotal = preliminaryTotal + bonus;

        // 상태 저장(추후 추억구슬 생성 분리 로직에서 사용)
        grade = computedGrade;
        _lastR = r; _lastG = g; _lastB = b;
        _lastFinalScore = finalTotal;

        Debug.Log($"RunResult: Grade={grade}, Bonus={bonus}, Exp={scoreSystem.ExperienceScore}, Black={scoreSystem.BlackScore}, Final={finalTotal}");
        return bonus;
    }

    /// <summary>
    /// 마지막 EvaluateNow 결과를 기반으로 등급별 확률로 추억구슬 생성.
    /// 저장에 성공하면 true 반환.
    /// </summary>
    public bool TryCreateMemoryFromLast()
    {
        if (_lastFinalScore <= 0)
        {
            Debug.LogWarning("TryCreateMemoryFromLast: 먼저 EvaluateNow를 호출해 결과를 계산하세요.");
            return false;
        }
        return TryCreateMemory(grade, _lastR, _lastG, _lastB, _lastFinalScore);
    }

    /// <summary>
    /// 전달된 등급/RGB/최종점수로 등급별 확률을 굴려 저장을 시도합니다.
    /// </summary>
    public bool TryCreateMemory(GradeSystem.MemoryGrade g, int r, int gVal, int b, int finalScore)
    {
        float prob = GradeSystem.GetMemoryProbability(g);
        bool create = Random.value < prob;
        if (!create)
        {
            Debug.Log($"추억구슬 미생성 (등급={g}, 확률={prob:P0})");
            return false;
        }

        int index = MemoryRepository.Add(r, gVal, b, finalScore);
        Debug.Log($"추억구슬 생성됨 #{index} 날짜={System.DateTime.Now:yy.MM.dd} RGB=({r},{gVal},{b}) 점수={finalScore} 등급={g}");
        return true;
    }
}
