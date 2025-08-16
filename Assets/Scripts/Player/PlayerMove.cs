using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private BattleManager bm;

    private void Start()
    {
        bm = Managers.Battle;
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput.Normalize();
    }

    private void FixedUpdate()
    {
        // Move the player
        rb.MovePosition(rb.position + moveInput * bm.battlePlayerData.speed * Time.fixedDeltaTime);
    }
}