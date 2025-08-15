using UnityEngine;

public class PlayerHook : MonoBehaviour
{
    [Header("Hook Prefab")]
    public GameObject hookPrefab;

    [Header("Hook Settings")]
    public float maxDistance = 7f;      // 최대 사거리
    public float travelTime = 0.4f;     // 갈고리가 최대 사거리까지 가는 데 걸리는 시간
    public float stuckDuration = 1.5f;    // 갈고리가 적에게 박혀있을 시간

    private LineRenderer lineRenderer;
    [SerializeField]
    private GameObject currentHook;

    // ... Start(), Update(), DrawLine() 함수는 이전과 동일 ...
    private void Start() { lineRenderer = GetComponent<LineRenderer>(); }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            FireHook();
        } 
        DrawLine();
    }
    // --- 이 함수를 수정합니다 ---
    private void FireHook()
    {
        if (currentHook == null)
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = (mousePosition - (Vector2)transform.position).normalized;
            
            // 갈고리의 최종 목표 위치 계산
            Vector2 targetPosition = (Vector2)transform.position + direction * maxDistance;

            currentHook = Instantiate(hookPrefab, transform.position, Quaternion.identity);

            // Hook 스크립트의 Fire 함수를 호출하여 필요한 정보를 전달
            currentHook.GetComponent<Hook>().Fire(transform, targetPosition, travelTime, stuckDuration);
        }
    }
    // (DrawLine 함수는 이전과 동일하게 유지)
    private void DrawLine()
    {
        if (currentHook != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, currentHook.transform.position);
        }
        else
        {
            lineRenderer.enabled = false;
        }
    }
}