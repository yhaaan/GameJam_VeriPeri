using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// MemoryRepository 데이터를 읽어 MemoryBallItem 프리팹을 생성/갱신하는 뷰.
/// </summary>
public class MemoryBallListView : MonoBehaviour
{
    [Header("Prefab & Parent")]
    public MemoryBallItem itemPrefab;
    public Transform contentParent; // Grid/VerticalLayout 등

    [Header("Options")]
    public bool clearBeforePopulate = true;
    public bool populateOnEnable = true;
    [Tooltip("첫 활성화 시 contentParent의 모든 자식을 초기화(삭제)")]
    public bool clearChildrenOnFirstEnable = true;

    private readonly List<MemoryBallItem> _items = new List<MemoryBallItem>();
    private bool _didFirstInit = false;

    private void OnEnable()
    {
        if (!_didFirstInit && clearChildrenOnFirstEnable && contentParent)
        {
            ClearAllContentChildren();
            _didFirstInit = true;
        }
        if (populateOnEnable) PopulateFromRepository();
    }

    /// <summary>
    /// 저장소의 모든 항목으로 리스트를 구성합니다.
    /// </summary>
    public void PopulateFromRepository()
    {
        if (!itemPrefab || !contentParent)
        {
            Debug.LogWarning("MemoryBallListView: Prefab 또는 Parent가 비어있습니다.");
            return;
        }

        if (clearBeforePopulate) ClearItems();

        var all = MemoryRepository.GetAll();
        foreach (var e in all)
        {
            var item = Instantiate(itemPrefab, contentParent);
            item.Setup(e);
            _items.Add(item);
        }
    }

    public void ClearItems()
    {
        foreach (var it in _items)
        {
            if (it) Destroy(it.gameObject);
        }
        _items.Clear();
    }

    /// <summary>
    /// contentParent 하위의 모든 자식을 제거합니다. (항목/플레이스홀더 포함)
    /// </summary>
    public void ClearAllContentChildren()
    {
        if (!contentParent) return;
        for (int i = contentParent.childCount - 1; i >= 0; i--)
        {
            var child = contentParent.GetChild(i);
            if (child) Destroy(child.gameObject);
        }
        _items.Clear();
    }

    // 편의: 에디터/디버그용 메뉴
    [ContextMenu("Memory/Populate From Repository")]
    private void CtxPopulate() => PopulateFromRepository();

    [ContextMenu("Memory/Clear Items (View Only)")]
    private void CtxClearItems() => ClearItems();

    [ContextMenu("Memory/Clear All Content Children (All)")]
    private void CtxClearAllChildren() => ClearAllContentChildren();

    [ContextMenu("Memory/Add Dummy 5 And Refresh")]
    private void CtxAddDummyAndRefresh()
    {
        MemoryRepository.AddDummyEntries(5);
        PopulateFromRepository();
    }

    [ContextMenu("Memory/Clear All Repository And Refresh")]
    private void CtxClearAllAndRefresh()
    {
        MemoryRepository.ClearAll();
        PopulateFromRepository();
    }
}
