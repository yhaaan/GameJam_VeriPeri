using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 기억 보관소 시스템: 플레이 종료 시 생성되는 '기억 구슬'을 저장합니다.
/// (변경 사항) 즉시 '추억 구슬'로 변환 처리됩니다.
/// 실제 저장은 런타임 메모리 기준이며, 영속 저장은 필요 시 PlayerPrefs/파일로 확장하세요.
/// </summary>
public class MemoryRepository : MonoBehaviour
{
    [Serializable]
    public class MemoryRecord
    {
        public string id;            // 고유 ID
        public MemoryGrade grade;    // 등급
        public DateTime createdAt;   // 생성 시각(현지)
        public FortuneData source;   // 운세 등 부가 정보(선택)

        // 즉시 변환 정책: 생성과 동시에 성숙 처리
        public bool matured;         // 추억 구슬로 변환 완료 여부
        public DateTime maturedAt;   // 변환 시각
    }

    private readonly List<MemoryRecord> _memories = new();

    public IReadOnlyList<MemoryRecord> Memories => _memories;

    public MemoryRecord Add(MemoryGrade grade, FortuneData source = null)
    {
        var now = DateTime.Now;
        var rec = new MemoryRecord
        {
            id = Guid.NewGuid().ToString("N"),
            grade = grade,
            createdAt = now,
            source = source,
            matured = true,      // 즉시 변환
            maturedAt = now
        };
        _memories.Add(rec);
        return rec;
    }

    public List<MemoryRecord> GetMatured()
    {
        // 즉시 변환 정책: 추가된 모든 레코드가 성숙 상태
        return _memories.FindAll(m => m.matured);
    }
}
