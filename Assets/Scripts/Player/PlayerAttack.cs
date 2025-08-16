using System;
using UnityEngine;
using System.Linq; // 가장 가까운 적을 찾기 위해 Linq 사용

public class PlayerAttack : MonoBehaviour
{
    [Header("공격 설정")]
    private GameObject bulletPrefab; // 위에서 만든 Bullet 프리팹을 연결
    private BattleManager bm;

    private float fireTimer = 0f; // 다음 발사까지의 시간을 추적하는 타이머
    private GameObject bulletBox;
    private PlayerHook playerHook;

    private void Awake()
    {
        bulletPrefab = Resources.Load<GameObject>("Prefabs/Battle/Bullet");
        bulletBox = GameObject.Find("PrefabBox");
        playerHook = GetComponentInChildren<PlayerHook>();
    }

    private void Start()
    {
        bm = Managers.Battle;
    }

    private void Update()
    {
        // 타이머 감소
        fireTimer -= Time.deltaTime;

        // 타이머가 0 이하로 내려가면 공격 시도
        if (fireTimer <= 0f)
        {
            // 공격 후 타이머를 다시 공격 속도만큼으로 초기화
            fireTimer = 1/bm.battlePlayerData.attackRate;
            
            // 주변의 적을 찾아 공격하는 함수 호출
            FindAndShootAtClosestEnemy();
        }
    }

    private void FindAndShootAtClosestEnemy()
    {
        
        if(playerHook.ActiveHooks.Count > 0) return;// usb가 활성화면 작동 안함
        
        // 1. 공격 범위 내의 모든 ColorBall 태그를 가진 적을 찾음
        Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(transform.position, bm.battlePlayerData.attackRange)
                                              .Where(c => c.CompareTag("ColorBall"))
                                              .ToArray();
        
        // 2. 범위 내에 적이 없다면 함수 종료
        if (enemiesInRange.Length == 0)
        {
            return;
        }

        // 3. 가장 가까운 적 찾기
        Transform closestEnemy = enemiesInRange
            .OrderBy(c => Vector2.Distance(transform.position, c.transform.position))
            .First()
            .transform;

        // 4. 탄환 발사
        if (closestEnemy != null)
        {
            // 발사 방향 계산 (적 위치 - 내 위치)
            Vector2 direction = (closestEnemy.position - transform.position).normalized;

            // 탄환 프리팹을 내 위치에 생성
            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            
            // 생성된 탄환에게 발사 방향을 알려줌
        
            bullet.transform.SetParent(bulletBox.transform);
            bullet.GetOrAddComponent<Bullet>().SetDirection(direction);
        }
    }

    // 공격 범위를 시각적으로 확인하기 위한 Gizmo (Scene 뷰에서만 보임)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, bm.battlePlayerData.attackRange);
    }
}