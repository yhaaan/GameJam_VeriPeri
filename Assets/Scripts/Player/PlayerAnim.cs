using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // 키보드 입력을 받음 (-1, 0, 또는 1)
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        // Animator의 파라미터 값을 현재 입력값으로 설정
        // 이 값들이 블렌드 트리로 전달되어 적절한 애니메이션이 재생됨
        animator.SetFloat("Horizontal", horizontalInput);
        animator.SetFloat("Vertical", verticalInput);
        
        // 좌우 방향 전환 로직
        HandleSpriteFlip(horizontalInput);
    }

    private void HandleSpriteFlip(float horizontalInput)
    {
        // 오른쪽으로 이동 중일 때 (스프라이트 기본 방향)
        if (horizontalInput > 0)
        {
            spriteRenderer.flipX = true;
        }
        // 왼쪽으로 이동 중일 때
        else if (horizontalInput < 0)
        {
            spriteRenderer.flipX = false; // 스프라이트를 좌우로 뒤집음
        }
        // 수직 이동 중에는 마지막 방향을 유지
    }
}