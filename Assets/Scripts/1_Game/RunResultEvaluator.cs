using UnityEngine;

/// <summary>
/// 한 판 종료 시 결과를 평가하여 등급과 총점을 계산하고, 기억 보관소에 저장합니다.
/// 재사용 가능한 시스템 결합 예시.
/// </summary>
public class RunResultEvaluator : MonoBehaviour
{
    public ScoreSystem scoreSystem;
    public RGBSystem rgbSystem;
    public GradeSystem gradeSystem;
    public MemoryGrade grade;

    private int _lastR, _lastG, _lastB, _lastFinal;

    [ContextMenu("Evaluate Now")]
    public int EvaluateNow()
    {
        if (!scoreSystem) scoreSystem = FindObjectOfType<ScoreSystem>();
        if (!rgbSystem) rgbSystem = FindObjectOfType<RGBSystem>();
        if (!gradeSystem) gradeSystem = FindObjectOfType<GradeSystem>();

        if (!scoreSystem || !rgbSystem || !gradeSystem)
        {
            Debug.LogWarning("Evaluator: 필요한 시스템이 없습니다.");
            return 0;
        }

        if (scoreSystem.ExperienceScore < 1000)
        {
            Debug.Log("게임 실패: 경험 점수 미달");
            return 0;
        }

        int prelim = scoreSystem.ExperienceScore;
        int r = Mathf.RoundToInt(Mathf.Clamp(rgbSystem.R, 0, 255));
        int g = Mathf.RoundToInt(Mathf.Clamp(rgbSystem.G, 0, 255));
        int b = Mathf.RoundToInt(Mathf.Clamp(rgbSystem.B, 0, 255));
        var grd = gradeSystem.EvaluateGrade(r, g, b, scoreSystem.BlackScore, prelim);
        int bonus = gradeSystem.GetBonus(grd);
        int finalTotal = prelim + bonus;

        grade = grd;
        _lastR = r; _lastG = g; _lastB = b; _lastFinal = finalTotal;
        TryCreateMemoryFromLast();
        Debug.Log($"RunResult: Grade={grade}, Bonus={bonus}, Exp={scoreSystem.ExperienceScore}, Black={scoreSystem.BlackScore}, Final={finalTotal}");
        return bonus;
    }

    /// <summary>
    /// 등급별 확률로 추억구슬을 생성(PlayerPrefs 저장) 시도
    /// </summary>
    public bool TryCreateMemoryFromLast()
    {
        if (_lastFinal <= 0)
        {
            Debug.LogWarning("TryCreateMemoryFromLast: 먼저 EvaluateNow를 호출하세요.");
            return false;
        }
        float prob = GetMemoryProbability(grade);
        Debug.Log("추억구슬 생성 로직");
        if (Random.value >= prob) return false;
        Debug.Log($"추억구슬 생성 성공: R={_lastR}, G={_lastG}, B={_lastB}, Final={_lastFinal}");
        MemoryRepository.Add(_lastR, _lastG, _lastB, _lastFinal);
        return true;
    }

    private float GetMemoryProbability(MemoryGrade g)
    {
        // 기본 확률 맵(README 정책에 맞게 조정 가능)
        return g switch
        {
            MemoryGrade.SSS => 1.0f,
            MemoryGrade.SS  => 0.8f,
            MemoryGrade.S   => 0.6f,
            MemoryGrade.A   => 0.4f,
            _               => 0.25f,
        };
    }
}
