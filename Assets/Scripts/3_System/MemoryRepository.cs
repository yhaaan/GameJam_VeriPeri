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
    // PlayerPrefs 기반 영속 저장(복원 코드)
    private const string CountKey = "Memory_Count";

    public struct MemoryEntry
    {
        public int index;      // 1부터
        public string date;    // yy.MM.dd
        public int r, g, b;    // RGB (0-255)
        public int score;      // 최종 점수
    }

    /// <summary>현재 저장된 개수 반환.</summary>
    public static int GetCount()
    {
        return PlayerPrefs.GetInt(CountKey, 0);
    }

    /// <summary>새 항목을 추가 저장하고, 부여된 index를 반환.</summary>
    public static int Add(int r, int g, int b, int score)
    {
        int next = GetCount() + 1; // 1부터
        string prefix = $"Memory_{next}_";
        string date = DateTime.Now.ToString("yy.MM.dd");

        PlayerPrefs.SetString(prefix + "Date", date);
        PlayerPrefs.SetInt(prefix + "R", r);
        PlayerPrefs.SetInt(prefix + "G", g);
        PlayerPrefs.SetInt(prefix + "B", b);
        PlayerPrefs.SetInt(prefix + "Score", score);

        PlayerPrefs.SetInt(CountKey, next);
        PlayerPrefs.Save();
        return next;
    }

    /// <summary>모든 항목을 읽어옵니다.</summary>
    public static List<MemoryEntry> GetAll()
    {
        var list = new List<MemoryEntry>();
        int count = GetCount();
        for (int i = 1; i <= count; i++)
        {
            string prefix = $"Memory_{i}_";
            if (!PlayerPrefs.HasKey(prefix + "Date")) continue;
            var e = new MemoryEntry
            {
                index = i,
                date = PlayerPrefs.GetString(prefix + "Date", ""),
                r = PlayerPrefs.GetInt(prefix + "R", 0),
                g = PlayerPrefs.GetInt(prefix + "G", 0),
                b = PlayerPrefs.GetInt(prefix + "B", 0),
                score = PlayerPrefs.GetInt(prefix + "Score", 0)
            };
            list.Add(e);
        }
        return list;
    }

    /// <summary>
    /// 모든 추억구슬 데이터를 삭제합니다. (PlayerPrefs 상의 Memory_* 키만 정리)
    /// </summary>
    public static void ClearAll()
    {
        int count = GetCount();
        for (int i = 1; i <= count; i++)
        {
            string prefix = $"Memory_{i}_";
            PlayerPrefs.DeleteKey(prefix + "Date");
            PlayerPrefs.DeleteKey(prefix + "R");
            PlayerPrefs.DeleteKey(prefix + "G");
            PlayerPrefs.DeleteKey(prefix + "B");
            PlayerPrefs.DeleteKey(prefix + "Score");
        }
        PlayerPrefs.SetInt(CountKey, 0);
        PlayerPrefs.Save();
        Debug.Log($"MemoryRepository: Cleared all memories (was {count}).");
    }

    /// <summary>
    /// 임시(더미) 데이터를 n개 추가합니다. 테스트/에디터용.
    /// </summary>
    public static int AddDummyEntries(int count = 5)
    {
        int lastIndex = GetCount();
        for (int i = 0; i < count; i++)
        {
            int r = UnityEngine.Random.Range(0, 256);
            int g = UnityEngine.Random.Range(0, 256);
            int b = UnityEngine.Random.Range(0, 256);
            int score = UnityEngine.Random.Range(1000, 100000);
            lastIndex = Add(r, g, b, score);
        }
        Debug.Log($"MemoryRepository: Added {count} dummy entries. Total={GetCount()}.");
        return lastIndex;
    }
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
