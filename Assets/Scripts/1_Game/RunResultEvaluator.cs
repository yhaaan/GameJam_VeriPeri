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
    public MemoryRepository memoryRepository;
    public MemoryGrade grade;

    [ContextMenu("Evaluate Now")]
    public int EvaluateNow()
    {
        if (!scoreSystem) scoreSystem = FindObjectOfType<ScoreSystem>();
        if (!rgbSystem) rgbSystem = FindObjectOfType<RGBSystem>();
        if (!gradeSystem) gradeSystem = FindObjectOfType<GradeSystem>();
        if (!memoryRepository) memoryRepository = FindObjectOfType<MemoryRepository>();

        if (!scoreSystem || !rgbSystem || !gradeSystem || !memoryRepository)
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

        // 우선 등급 없이 경험 점수만으로 총점 시작
        int preliminaryTotal = scoreSystem.ExperienceScore;

        // 등급 계산(README 정책)
        var grade = gradeSystem.EvaluateGrade(
            (int)Mathf.Clamp(rgbSystem.R,0,255),
            (int)Mathf.Clamp(rgbSystem.G,0,255),
            (int)Mathf.Clamp(rgbSystem.B,0,255),
            scoreSystem.BlackScore, preliminaryTotal);
        int bonus = gradeSystem.GetBonus(grade);

        int finalTotal = preliminaryTotal + bonus;

        // 결과 저장(기억 보관소)
        var data = GameContext.Instance ? GameContext.Instance.selectedFortune : null;
        var record = memoryRepository.Add(grade, data);

        Debug.Log($"RunResult: Grade={grade}, Bonus={bonus}, Exp={scoreSystem.ExperienceScore}, Black={scoreSystem.BlackScore}, Final={finalTotal}, MemoryId={record.id}");
        this.grade = grade;
        return bonus;
    }
}
