using UnityEngine;
using System.Collections;

public class Hook : MonoBehaviour
{
    // public 변수
    [SerializeField]
    private Transform playerTransform;

    // --- 추가된 변수 ---
    private LineRenderer lineRenderer; 
    // -----------------

    // private 변수
    private Vector2 startPosition;
    private Vector2 targetPosition;
    private float travelTime = 0.4f;
    private float elapsedTime = 0f;

    // 상태 관리를 위한 변수들
    private bool isReturning = false;
    private bool isStuck = false;
    private float stuckDuration = 3f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // --- LineRenderer 컴포넌트 찾아오기 추가 ---
        lineRenderer = GetComponentInChildren<LineRenderer>(); 
        // -----------------------------------------
        
        // playerTransform을 자동으로 찾는 로직은 그대로 유지
        if (playerTransform == null)
        {
            playerTransform = FindAnyObjectByType<PlayerMove>().transform;
        }
    }

    
    public void Fire(Transform player, Vector2 target, float time, float duration)
    {
        this.playerTransform = player;
        this.targetPosition = target;
        this.travelTime = time;
        this.startPosition = player.position;
        this.stuckDuration = duration;

        // --- 발사 시 LineRenderer 활성화 추가 ---
        if(lineRenderer != null)
        {
            lineRenderer.enabled = true;
        }
        // ---------------------------------------
    }

    private void Update()
    {
        // --- 선 그리기 로직 추가 ---
        // playerTransform이 있고 lineRenderer가 활성화 상태일 때만 선을 그림
        if (playerTransform != null && lineRenderer != null && lineRenderer.enabled)
        {
            lineRenderer.SetPosition(0, playerTransform.position); // 시작점: 플레이어
            // 끝점: 갈고리 위치에서 플레이어 방향으로 0.4f 만큼 이동한 지점
            Vector3 endPoint = Vector3.MoveTowards(transform.position, playerTransform.position, 0f);
            lineRenderer.SetPosition(1, endPoint);
        }
        // -------------------------

        if (isStuck)
        {
            return;
        }

        if (isReturning)
        {
            HandleReturnMovement();
        }
        else
        {
            HandleFlyingMovement();
        }
    }

    // OnTriggerEnter2D는 제공해주신 코드 그대로 유지 (Player, ColorBall 태그 사용)
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isReturning || isStuck || other.CompareTag("Player"))
        {
            return;
        }

        if (other.CompareTag("ColorBall"))
        {
            StickToEnemy(other.transform);
        }
        else
        {
            StartReturning();
        }
    }

    // --- 오브젝트 파괴 시 호출될 OnDestroy 추가 ---
    private void OnDestroy()
    {
        // 갈고리가 사라질 때 선도 함께 보이지 않게 처리
        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }
    }
    // ------------------------------------------

    // 아래의 다른 메서드들은 제공해주신 코드와 동일하게 유지됩니다.
    private void HandleFlyingMovement()
    {
        elapsedTime += Time.deltaTime;
        float t = Mathf.Clamp01(elapsedTime / travelTime);
        float easedT = 1 - Mathf.Pow(1 - t, 3);
        transform.position = Vector2.Lerp(startPosition, targetPosition, easedT);
        if (t >= 1f)
        {
            StartReturning();
        }
    }
    
    private void HandleReturnMovement()
    {
        float returnSpeed = 20f;
        Vector2 directionToPlayer = (playerTransform.position - transform.position).normalized;
        rb.velocity = directionToPlayer * returnSpeed;
        if (Vector2.Distance(playerTransform.position, transform.position) < 0.5f)
        {
            Destroy(gameObject);
        }
    }

    private void StickToEnemy(Transform enemy)
    {
        isStuck = true;
        rb.isKinematic = true;
        rb.velocity = Vector2.zero;
        transform.SetParent(enemy);
        StartCoroutine(StuckTimer());
    }

    private IEnumerator StuckTimer()
    {
        yield return new WaitForSeconds(stuckDuration);
        transform.SetParent(null);
        isStuck = false;
        StartReturning();
    }

    private void StartReturning()
    {
        isReturning = true;
        rb.isKinematic = false;
        rb.velocity = Vector2.zero;
    }
}