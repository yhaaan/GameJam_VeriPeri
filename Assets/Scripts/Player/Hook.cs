using UnityEngine;
using System.Collections;

public class Hook : MonoBehaviour
{
    // public 변수
    [SerializeField]
    private Transform playerTransform;

    // private 변수
    private Vector2 startPosition;
    private Vector2 targetPosition;
    private float travelTime = 0.4f;
    private float elapsedTime = 0f;

    // 상태 관리를 위한 변수들
    private bool isReturning = false;
    private bool isStuck = false; // 적에게 박혔는지 확인
    private float stuckDuration = 3f; // 박혀있을 시간 (3초)

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerTransform = FindAnyObjectByType<PlayerMove>().transform;
    }

    public void Fire(Transform player, Vector2 target, float time, float struckDuration)
    {
        this.playerTransform = player;
        this.targetPosition = target;
        this.travelTime = time;
        this.startPosition = player.position;
        this.stuckDuration = struckDuration;
    }

    private void Update()
    {
        // 만약 적에게 박혀있다면, 아무것도 하지 않고 대기
        if (isStuck)
        {
            return;
        }

        // 돌아오는 중이라면
        if (isReturning)
        {
            HandleReturnMovement();
        }
        // 날아가는 중이라면
        else
        {
            HandleFlyingMovement();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 이미 돌아오고 있거나 박혀있다면 충돌 무시
        if (isReturning || isStuck || other.CompareTag("Player"))
        {
            return;
        }

        // "Enemy" 태그를 가진 오브젝트와 충돌했다면
        if (other.CompareTag("Enemy"))
        {
            StickToEnemy(other.transform);
        }
        // 그 외의 것과 충돌했다면 (벽 등)
        else
        {
            StartReturning();
        }
    }

    // 날아가는 움직임 처리
    private void HandleFlyingMovement()
    {
        elapsedTime += Time.deltaTime;
        float t = Mathf.Clamp01(elapsedTime / travelTime);
        float easedT = 1 - Mathf.Pow(1 - t, 3); // EaseOutCubic

        transform.position = Vector2.Lerp(startPosition, targetPosition, easedT);

        // 목표 지점에 도달하면 돌아오기 시작
        if (t >= 1f)
        {
            StartReturning();
        }
    }
    
    // 돌아오는 움직임 처리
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

    // 적에게 갈고리를 고정시키는 함수
    private void StickToEnemy(Transform enemy)
    {
        isStuck = true;
        rb.isKinematic = true; // 모든 물리 움직임 정지
        rb.velocity = Vector2.zero;
        transform.SetParent(enemy); // 적의 자식으로 만들어 함께 움직이게 함

        // 3초 후에 회수를 시작하는 코루틴 호출
        StartCoroutine(StuckTimer());
    }

    // 3초를 기다렸다가 회수를 시작하는 코루틴
    private IEnumerator StuckTimer()
    {
        yield return new WaitForSeconds(stuckDuration);

        transform.SetParent(null); // 다시 부모-자식 관계 해제
        isStuck = false;
        StartReturning();
    }

    // 회수 상태로 전환하는 함수
    private void StartReturning()
    {
        isReturning = true;
        rb.isKinematic = false; // 다시 물리엔진 영향 받도록 설정
        rb.velocity = Vector2.zero;
    }
}