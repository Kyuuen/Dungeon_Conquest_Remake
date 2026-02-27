using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_AnimationController : MonoBehaviour
{
    Animator animator;

    Transform playerGFX;

    Rigidbody2D rb;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        playerGFX = GetComponent<Transform>();
    }

    private void FixedUpdate()
    {
        if (playerGFX == null) return;
        if (rb.velocity.x >= 0)
        {
            playerGFX.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (rb.velocity.y <= 0)
        {
            playerGFX.localScale = new Vector3(-1f, 1f, 1f);
        }
    }
}
