using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // public 변수
    public float speed = 10f;
    public float lifeTime = 3f;
    private float damage;

    // private 변수
    private Vector2 direction;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifeTime);
    }

    private void Start()
    {
        damage = Managers.Battle.battlePlayerData.attack;
    }

    // PlayerAttack 스크립트가 호출하여 발사 방향을 지정해주는 함수
    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;

        // --- 추가된 각도 설정 로직 ---
        // 1. 방향 벡터(direction)를 사용하여 각도(angle)를 라디안 단위로 계산
        // 2. Mathf.Rad2Deg를 곱해 각도를 디그리 단위로 변환
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
        // 3. 쿼터니언으로 변환 후 transform.rotation에 적용하여 Z축을 중심으로 회전
        transform.rotation = Quaternion.Euler(0, 0, angle+90f);
        // -------------------------
    }

    private void Update()
    {
        // 지정된 방향으로 계속 이동
        rb.velocity = direction * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("ColorBall"))
        {
            other.GetComponent<ColorBall>().ApplyDamage(damage);
            Destroy(gameObject);
        }
    }
}