using UnityEngine;

public class Bullet : MonoBehaviour
{
    // public 변수
    public float speed = 10f;
    public float lifeTime = 3f; // 탄환 수명 (3초)

    // private 변수
    private Vector2 direction;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // lifeTime 이후에 스스로 파괴되도록 예약
        Destroy(gameObject, lifeTime);
    }

    // PlayerAttack 스크립트가 호출하여 발사 방향을 지정해주는 함수
    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
    }

    private void Update()
    {
        // 지정된 방향으로 계속 이동
        rb.velocity = direction * speed;
    }

    // 다른 Trigger Collider와 충돌했을 때 호출됨
    private void OnTriggerEnter2D(Collider2D other)
    {
        // ColorBall 태그를 가진 적과 부딪혔을 때
        if (other.CompareTag("ColorBall"))
        {
            // 여기에 적에게 데미지를 주는 코드를 나중에 추가할 수 있습니다.
            // Debug.Log(other.name + " 을 맞췄습니다!");

            // 적과 부딪히면 즉시 파괴
            Destroy(gameObject);
        }
    }
}