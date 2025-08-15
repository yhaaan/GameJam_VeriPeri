using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 오늘의 운세 선택 씬에서 10개 데이터 중 4개를 랜덤으로 골라 카드로 표시하고,
/// 사용자가 하나를 선택하면 GameContext에 기록 후 게임 씬으로 전환합니다.
/// </summary>
public class FortuneSelectionUI : MonoBehaviour
{
    [Header("Data")]
    public FortuneDatabase database;
    [Tooltip("한 번에 보여줄 카드 수")] public int displayCount = 4;

    [Header("UI Refs")]
    public Transform cardsParent;
    public FortuneCardView cardPrefab;
    public Button rerollButton; // 선택지 다시 뽑기(선택 사항)

    [Header("Scene")] public SceneLoader sceneLoader;

    private List<FortuneData> _current;

    [Header("Shuffle Animation")]
    [Tooltip("카드 등장 애니메이션 사용 여부")]
    public bool animateShuffle = true;
    [Tooltip("카드 한 장당 애니메이션 시간(초)")]
    public float shuffleDuration = 0.6f;
    [Tooltip("카드별 시작 지연(초)")]
    public float shuffleStagger = 0.08f;
    [Tooltip("시작 오프셋(anchoredPosition 기준). 예: 아래에서 올라옴")]
    public Vector2 startOffset = new Vector2(0f, -400f);
    [Tooltip("시작 스케일")]
    public Vector3 startScale = new Vector3(0.85f, 0.85f, 0.85f);
    [Tooltip("살짝 튀어오르는 오버슈트 스케일")]
    public float overshootScale = 1.06f;

    [Header("Layout")]
    [Tooltip("카드 사이 간격(px)")]
    public float horizontalSpacing = 20f;
    [Tooltip("행의 Y 위치(anchoredPosition.y)")]
    public float rowY = 0f;
    [Tooltip("자식 카드의 앵커/피벗을 Center로 강제 설정")]
    public bool centerAnchorChildren = true;

    private void Start()
    {
        BuildCards();
        if (rerollButton)
        {
            rerollButton.onClick.RemoveAllListeners();
            rerollButton.onClick.AddListener(BuildCards);
        }
    }

    private void BuildCards()
    {
        // 기존 카드 정리
        if (cardsParent)
        {
            for (int i = cardsParent.childCount - 1; i >= 0; i--)
                Destroy(cardsParent.GetChild(i).gameObject);
        }

        // 후보 고르기
        var list = new List<FortuneData>();
        if (database && database.items != null)
            list.AddRange(database.items);
        Shuffle(list);
        _current = list.GetRange(0, Mathf.Min(displayCount, list.Count));

        // 카드 생성 및 바인딩 + 애니메이션 대상 수집
        var created = new List<RectTransform>();
        foreach (var f in _current)
        {
            var view = Instantiate(cardPrefab, cardsParent);
            view.Bind(f, OnSelect);
            var rt = view.GetComponent<RectTransform>();
            if (rt)
            {
                if (centerAnchorChildren)
                {
                    rt.anchorMin = new Vector2(0.5f, 0.5f);
                    rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                }
                created.Add(rt);
            }
        }

        if (created.Count > 0)
        {
            // 레이아웃 갱신 후 목표 위치 계산(부모 중앙 기준 균등 배치)
            Canvas.ForceUpdateCanvases();

            // 카드 폭 추정 (첫 카드 기준)
            float cardWidth = created[0].rect.width;
            if (cardWidth <= 0f) cardWidth = created[0].sizeDelta.x;
            if (cardWidth <= 0f) cardWidth = 100f;

            int n = created.Count;
            float total = n * cardWidth + (n - 1) * horizontalSpacing;
            float startX = -total * 0.5f + cardWidth * 0.5f; // 부모 중앙 기준

            var targets = new List<Vector2>(n);
            for (int i = 0; i < n; i++)
            {
                float x = startX + i * (cardWidth + horizontalSpacing);
                targets.Add(new Vector2(x, rowY));
            }

            if (animateShuffle)
            {
                // 시작 상태 적용 후 애니메이션
                for (int i = 0; i < created.Count; i++)
                {
                    var rt = created[i];
                    rt.anchoredPosition = targets[i] + startOffset;
                    rt.localScale = startScale;
                    var cg = rt.GetComponent<CanvasGroup>();
                    if (!cg) cg = rt.gameObject.AddComponent<CanvasGroup>();
                    cg.alpha = 0f;
                }
                StopAllCoroutines();
                StartCoroutine(AnimateCardsIn(created, targets));
            }
            else
            {
                // 애니메이션 없이 즉시 배치
                for (int i = 0; i < created.Count; i++)
                {
                    var rt = created[i];
                    rt.anchoredPosition = targets[i];
                    rt.localScale = Vector3.one;
                    var cg = rt.GetComponent<CanvasGroup>();
                    if (cg) cg.alpha = 1f;
                }
            }
        }
    }

    private void OnSelect(FortuneData data)
    {
        if (data == null) return;
        if (!GameContext.Instance)
        {
            var go = new GameObject("GameContext");
            go.AddComponent<GameContext>();
        }
        GameContext.Instance.selectedFortune = data;
        SceneLoader.Instance.LoadAdditive(SceneType.BattleScene);
    }

    private void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    private System.Collections.IEnumerator AnimateCardsIn(List<RectTransform> cards, List<Vector2> targetPositions)
    {
        for (int i = 0; i < cards.Count; i++)
        {
            var rt = cards[i];
            var cg = rt.GetComponent<CanvasGroup>();
            Vector2 startPos = rt.anchoredPosition;
            Vector2 endPos = targetPositions[i];

            float t = 0f;
            float dur = Mathf.Max(0.01f, shuffleDuration);
            float delay = shuffleStagger * i;
            if (delay > 0f) yield return new WaitForSeconds(delay);

            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                // 부드러운 커브 (EaseOutCubic)
                float e = 1f - Mathf.Pow(1f - p, 3f);
                rt.anchoredPosition = Vector2.LerpUnclamped(startPos, endPos, e);
                // 살짝 튀는 스케일(EaseOutBack 느낌)
                float s = EaseOutBack(p, 1f, overshootScale - 1f);
                rt.localScale = Vector3.LerpUnclamped(startScale, Vector3.one * s, e);
                if (cg) cg.alpha = Mathf.Lerp(0f, 1f, e);
                yield return null;
            }
            rt.anchoredPosition = endPos;
            rt.localScale = Vector3.one;
            if (cg) cg.alpha = 1f;
        }
    }

    private float EaseOutBack(float t, float start, float overshoot)
    {
        // start + (1 - (1 - t)^2) with overshoot factor (approximate)
        float s = 1.70158f; // back overshoot constant
        float c = 1f;
        t = Mathf.Clamp01(t) - 1f;
        return start + (t * t * ((s + 1f) * t + s) + 1f) * c + overshoot * 0f; // start anchored externally
    }
}
