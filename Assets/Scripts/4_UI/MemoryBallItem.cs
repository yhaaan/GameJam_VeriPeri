using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 메모리(추억구슬) 하나를 UI로 표시하는 아이템 컴포넌트.
/// Prefab에 붙여서 사용. 외부에서 Setup(entry) 호출로 내용 갱신.
/// </summary>
public class MemoryBallItem : MonoBehaviour
{
    [Header("UI Refs")]
    public RawImage colorBall;           // 색 프리뷰 (원형 RawImage 권장)
    public TMP_Text indexText;
    public TMP_Text rgbText;             // 정보 표시용 텍스트(멀티라인)

    [Header("Options")]
    [Tooltip("RGB(0-255)을 0-1로 변환해 색상으로 표시합니다.")]
    public bool applyRGBToColor = true;

    private MemoryRepository.MemoryEntry entry;

    /// <summary>
    /// 저장소 항목을 UI에 반영합니다.
    /// </summary>
    public void Setup(MemoryRepository.MemoryEntry e)
    {
        entry = e;

        if (indexText) indexText.text = "추억구슬 " + e.index.ToString("D2");
        if (rgbText)
        {
            // 각 항목별 줄바꿈 적용
            rgbText.text = $"생성날짜: {e.date}\nR: {e.r}\nG: {e.g}\nB: {e.b}\n점수: {e.score:N0}";
        }

        if (applyRGBToColor && colorBall)
        {
            colorBall.color = new Color(e.r / 255f, e.g / 255f, e.b / 255f, 1f);
        }
    }

    // 에디터에서 참조 누락 시 최소한의 자동 찾기 시도
    private void Reset()
    {
        if (!colorBall) colorBall = GetComponentInChildren<RawImage>();
        if (!indexText) indexText = GetComponentInChildren<TMP_Text>();
        if (!rgbText)
        {
            // 두 번째 TMP_Text를 정보 텍스트로 가정
            var texts = GetComponentsInChildren<TMP_Text>();
            if (texts != null && texts.Length > 1) rgbText = texts[1];
        }
    }
}
