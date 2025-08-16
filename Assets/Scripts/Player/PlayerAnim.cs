using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerAnim : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    // --- 추가된 변수 ---
    // 마지막으로 이동했던 방향을 저장하기 위한 변수
    private float lastHorizontal = 0f;
    private float lastVertical = -1f; // 기본적으로 아래를 보도록 설정 (혹은 원하는 방향)
    // -----------------

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // --- 이동 애니메이션 처리 ---
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        // 이동 입력이 있을 때만 마지막 방향을 업데이트
        if (horizontalInput != 0 || verticalInput != 0)
        {
            lastHorizontal = horizontalInput;
            lastVertical = verticalInput;
        }

        // Animator의 파라미터를 현재 '입력'이 아닌 '마지막 방향' 기준으로 설정
        // 이렇게 하면 멈춰있을 때도 마지막으로 보던 방향의 Idle 애니메이션이 나옴
        animator.SetFloat("Horizontal", horizontalInput);
        animator.SetFloat("Vertical", verticalInput);
        
        HandleSpriteFlip(horizontalInput);

        // --- 추가된 공격 애니메이션 처리 ---
        // 마우스 왼쪽 버튼을 클릭했을 때
        if (Input.GetMouseButtonDown(0))
        {
            // 공격 시에는 '마지막으로 보던 방향'을 기준으로 애니메이션을 결정하도록 파라미터 임시 설정
            animator.SetFloat("Horizontal", lastHorizontal);
            animator.SetFloat("Vertical", lastVertical);
            
            // "Attack" 트리거를 발동시켜 공격 애니메이션 재생
            animator.SetTrigger("Attack");
        }
        // --------------------------------
    }

    private void HandleSpriteFlip(float horizontalInput)
    {
        // 일반적인 스프라이트 플립 방식: 왼쪽일 때 flipX = true
        if (horizontalInput > 0)
        {
            spriteRenderer.flipX = true; // 오른쪽 볼 때 (기본)
        }
        else if (horizontalInput < 0)
        {
            spriteRenderer.flipX = false;  // 왼쪽 볼 때 (뒤집기)
        }
    }
}