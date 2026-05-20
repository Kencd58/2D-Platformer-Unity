using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Windows;

public class Enemy : Enity
{

    private bool playerDetected;

    protected override void Update()
    {
        HandleCollision();
        HandleMovement();
        HandleAnimation();
        HandleAttack(); 
    }

    protected override void HandleAttack()
    {
        if (playerDetected)
        {
            anim.SetTrigger("Attack");
        }
    }

    protected override void HandleMovement()
    {
        if (canMove)
        {
            rb.linearVelocity = new Vector2(facingDir * moveSpeed, rb.linearVelocity.y);
            Flip();
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    protected override void Flip()
    {
        if (facingDir > 0)
        {
            transform.localScale = new Vector3(
                Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );
        }
        else if (facingDir < 0)
        {
            transform.localScale = new Vector3(
                -Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );
        }
    }
    protected override void HandleCollision()
    {
        base.HandleCollision();
        playerDetected = Physics2D.OverlapCircle(attackPoint.position,attackRadius, whatIsTarget);
    }
}
