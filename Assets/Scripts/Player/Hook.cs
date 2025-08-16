using System;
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
    private float skilldamage;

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

    private void Start()
    {
        skilldamage = Managers.Battle.battlePlayerData.skillAttack;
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
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isReturning || isStuck || other.CompareTag("Player") || other.CompareTag("Building"))
        {
            return;
        }

        if (other.CompareTag("ColorBall"))
        {
            StickToEnemy(other.transform);
            Managers.Sound.PlaySFX(nameof(SFX.ConnectUSB));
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

    // StickToEnemy는 이제 ColorBall 컴포넌트를 직접 넘겨줍니다.
    private void StickToEnemy(Transform enemyTransform)
    {
        isStuck = true;
        rb.isKinematic = true;
        rb.velocity = Vector2.zero;
        transform.SetParent(enemyTransform);

        ColorBall enemyComponent = enemyTransform.GetComponent<ColorBall>();
        if (enemyComponent != null)
        {
            StartCoroutine(StuckTimer(enemyComponent));
        }
        else
        {
            // 예외 처리: ColorBall 스크립트가 없다면 그냥 복귀
            StartReturning();
        }   
    }

    private IEnumerator StuckTimer(ColorBall enemy)
    {
        float elapsedTime = 0f;
        float damageInterval = 0.25f;

        while (elapsedTime < stuckDuration)
        {
            // 적이 살아있다면 데미지를 줍니다.
            enemy.ApplyDamage(skilldamage * damageInterval);

            // 0.25초 동안 대기
            yield return new WaitForSeconds(damageInterval);

            // 경과 시간에 주기를 더함
            elapsedTime += damageInterval;
        }

        // 루프가 정상적으로(시간이 다 되어서) 끝나면 원래 로직 수행
        transform.SetParent(null);
        isStuck = false;
        StartReturning();
    }

    public void StartReturning()
    {
        transform.SetParent(null);
        isStuck = false;
        isReturning = true;
        rb.isKinematic = false;
        rb.velocity = Vector2.zero;
    }
}