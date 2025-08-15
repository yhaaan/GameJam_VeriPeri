using System.Collections.Generic;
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

        // 카드 생성 및 바인딩
        foreach (var f in _current)
        {
            var view = Instantiate(cardPrefab, cardsParent);
            view.Bind(f, OnSelect);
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
        if (sceneLoader) sceneLoader.LoadGame();
        else UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }

    private void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
