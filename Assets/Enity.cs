using System;
using System.Collections;
using UnityEngine;

public class Enity : MonoBehaviour
{
    protected Animator anim;
    protected Rigidbody2D rb;
    protected Collider2D col;
    protected SpriteRenderer sr;

    [Header("Attack details")]
    [SerializeField] protected float attackRadius;
    [SerializeField] protected Transform attackPoint;
    [SerializeField] protected LayerMask whatIsTarget;

    [Header("Health details")]
    [SerializeField] protected int maxHealth = 1;
    [SerializeField] protected int currentHealth;
    [SerializeField] private Material damageMaterial;
    [SerializeField] private float damageMaterialDuration = .2f;
    private Coroutine damageFeedbackCoroutine;

    [Header("Movement details")]
    [SerializeField] private float jumpForce;
    [SerializeField] protected float moveSpeed = 5f;
    private float xInput;
    protected bool canMove = true;
    private bool canJump = true;
    protected float facingDir = 1;

    [Header("Ground check")]
    [SerializeField] private bool isGrounded;
    [SerializeField] private float groundCheckDistance ;
    [SerializeField] private LayerMask whatIsGround;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        anim = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();
        currentHealth = maxHealth;
        
    }

    protected virtual void Update()
    {
        HandleCollision();
        HandleInput();
        HandleMovement();
        HandleAnimation();
    }

    protected virtual void HandleCollision()
    {

        isGrounded = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            groundCheckDistance,
            whatIsGround
        );
    }

    public void DamageTargets()
    {
        Collider2D[] targetColliders = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRadius,
            whatIsTarget
        );

        foreach (Collider2D targetCollider in targetColliders)
        {
            Enity entityTarget = targetCollider.GetComponent<Enity>();

            if (entityTarget != null)
            {
                entityTarget.TakeDamage();
            }
        }
    }

    protected virtual void TakeDamage()
    {
        currentHealth -= 1;

        PlayDamageFeedback();
        if (currentHealth <= 0)
        {
            Die();
            DamageFeedbackCoroutine();
        }
    }

    private void PlayDamageFeedback()
    {
        if (damageFeedbackCoroutine != null)
        {
            StopCoroutine(damageFeedbackCoroutine);
        }
        StartCoroutine(DamageFeedbackCoroutine());
    }

    private IEnumerator DamageFeedbackCoroutine()
    {
        Material originalMaterial = sr.material;
        sr.material = damageMaterial;
        yield return new WaitForSeconds(damageMaterialDuration);
        sr.material = originalMaterial;
    }

    private void Die()
    {
        anim.enabled = false;
        col.enabled = false;
        rb.gravityScale = 12;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15);
    }

    public void SetCanMoveAndJump(bool enable)
    {
        canMove = enable;
        canJump = enable;

    }

    protected virtual void HandleInput()
    {
        xInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            HandleAttack();
        }
    }

    protected virtual void HandleMovement()
    {
        if (canMove)
        {
            rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);
            Flip();
        }
    }

    protected virtual void Jump()
    {
        if (canJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }
    }

    protected virtual void HandleAnimation()
    {
        anim.SetBool("isGrounded", isGrounded);
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
        anim.SetFloat("xVelocity", rb.linearVelocity.x);
    }

    protected virtual void Flip()
    {
        if (xInput > 0)
        {
            transform.localScale = new Vector3(
                Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );
        }
        else if (xInput < 0)
        {
            transform.localScale = new Vector3(
                -Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );
        }
    }

    protected virtual void HandleAttack()
    {
        if (isGrounded)
        {
            anim.SetTrigger("Attack");
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    private void OnDrawGizmos()
    {
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
        Gizmos.DrawLine(transform.position, transform.position + new Vector3 (0, -groundCheckDistance));
    }
}