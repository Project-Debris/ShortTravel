using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("컴포넌트")]
    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;
    private Health health;
    private PlayerHit playerHit;
    private Repair repair;

    [Header("이동 설정")]
    [SerializeField] private float maxSpeed = 7f;
    [SerializeField] private float acceleration = 35f;
    [SerializeField] private float deceleration = 25f;
    private float moveInput;
    public float MoveInput => moveInput;

    [Header("점프 설정")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float jumpGravity = 1f;
    [SerializeField] private float fallGravity = 4f;
    [SerializeField] private float jumpCutGravity = 10f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBuffer = 0.12f;
    // 타이머용 변수 2개
    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    [Header("충돌 감지 설정")]
    [SerializeField] private float collisionCheckDistance = 0.05f;
    [SerializeField] private LayerMask groundLayer;

    [Header("현재 상태")]
    [SerializeField] private bool isJumping;
    [SerializeField] private bool isGrounded;
    public bool IsGrounded => isGrounded;
    [SerializeField] private bool isTouchingCeiling;

    private PlayerInputActions inputActions;
    public bool CanControl => !PauseManager.IsPaused && !MapManager.IsMapLocked
                            && (playerHit == null || !playerHit.IsStunned)
                            && (repair == null || !repair.IsRepairing)
                            && (health == null || !health.IsDead);
    public event Action OnJumped;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        health = GetComponent<Health>();
        playerHit = GetComponent<PlayerHit>();
        repair = GetComponent<Repair>();

        inputActions = new PlayerInputActions();
    }

    void OnEnable()
    {
        inputActions.Player.Enable();

        // 점프 키를 누르는 순간 OnJumpStarted 함수 실행
        inputActions.Player.Jump.started += OnJumpStarted;
        // 점프 키를 떼는 순간 OnJumpCanceled 함수 실행
        inputActions.Player.Jump.canceled += OnJumpCanceled;

        if (health != null)
        {
            health.OnDeath += OnPlayerDied;
        }
    }

    void OnDisable()
    {
        // 이벤트 구독 해제
        inputActions.Player.Jump.started -= OnJumpStarted;
        inputActions.Player.Jump.canceled -= OnJumpCanceled;

        inputActions.Player.Disable();

        if (health != null)
        {
            health.OnDeath -= OnPlayerDied;
        }
    }

    void Update()
    {
        // 일시정지 시 정지
        if (PauseManager.IsPaused || MapManager.IsMapLocked) return;

        if (!repair.IsRepairing)
        {
            moveInput = inputActions.Player.Move.ReadValue<float>();
            FlipSprite();
        }

        CheckCollisions();

        if (isGrounded && rb.linearVelocity.y <= 0.01f)
        {
            isJumping = false;
        }

        // 천장에 부딫힐 때
        if (isTouchingCeiling && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        }

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (jumpBufferCounter > 0f)
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        // 조건 만족 시 점프
        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
        {
            ExecuteJump();
        }
    }

    void FixedUpdate()
    {
        if (!repair.IsRepairing)
        {
            HandleMovement();
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

        // 중력
        if (rb.linearVelocity.y < 0)
        {
            rb.gravityScale = fallGravity;
        }
        else if (rb.linearVelocity.y > 0 && !isJumping)
        {
            rb.gravityScale = jumpCutGravity;
        }
        else if (rb.linearVelocity.y > 0 && isJumping)
        {
            float progress = Mathf.InverseLerp(jumpForce, 0f, rb.linearVelocity.y);

            rb.gravityScale = Mathf.Lerp(jumpGravity, fallGravity, progress);
        }
        else
        {
            rb.gravityScale = jumpGravity;
        }
    }

    private void OnJumpStarted(InputAction.CallbackContext context)
    {
        if (PauseManager.IsPaused || MapManager.IsMapLocked || playerHit.IsStunned || repair.IsRepairing) return;

        isJumping = true;
        jumpBufferCounter = jumpBuffer;
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        isJumping = false;
    }

    private void OnPlayerDied()
    {
        inputActions.Player.Disable();
    }

    private void ExecuteJump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        isJumping = inputActions.Player.Jump.IsPressed();

        jumpBufferCounter = 0f;
        coyoteTimeCounter = 0f;

        OnJumped?.Invoke();
    }

    // 이동 방향에 맞게 플레이어 방향 수정
    private void FlipSprite()
    {
        if (moveInput > 0f)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveInput < 0f)
        {
            spriteRenderer.flipX = true;
        }
    }

    // 플레이어 이동 함수
    private void HandleMovement()
    {
        if (playerHit.IsStunned) return;

        float targetSpeed = moveInput * maxSpeed;
        float accelRate = (Mathf.Abs(moveInput) > 0.01f) ? acceleration : deceleration;
        float newSpeedX = Mathf.MoveTowards(
            rb.linearVelocity.x,
            targetSpeed,
            accelRate * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector2(newSpeedX, rb.linearVelocity.y);
    }

    // 충돌 감지 함수
    private void CheckCollisions()
    {
        Bounds bounds = boxCollider.bounds;

        // 바닥 감지
        RaycastHit2D groundHit = Physics2D.BoxCast(
            bounds.center,
            new Vector2(bounds.size.x * 0.9f, bounds.size.y),
            0f,
            Vector2.down,
            collisionCheckDistance,
            groundLayer
        );
        isGrounded = groundHit.collider != null;

        // 천장 감지
        RaycastHit2D ceilingHit = Physics2D.BoxCast(
            bounds.center,
            new Vector2(bounds.size.x * 0.9f, bounds.size.y),
            0f,
            Vector2.up,
            collisionCheckDistance,
            groundLayer
        );
        isTouchingCeiling = ceilingHit.collider != null;
    }
}