using UnityEngine;
using DimensionRift.Utils;

namespace DimensionRift.Player
{
    /// <summary>
    /// 플레이어 이동 컨트롤러
    /// A/D 이동, Space 점프/더블점프, S 하단 플랫폼 이동, Shift 대쉬
    /// 마우스 방향으로 캐릭터 좌우 반전
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(PlayerStats))]
    public class PlayerController : MonoBehaviour
    {
        [Header("컴포넌트 참조")]
        private Rigidbody2D rb;
        private PlayerStats stats;
        private SpriteRenderer spriteRenderer;
        private Animator animator;

        [Header("Ground Check")]
        [SerializeField] private Transform groundCheckPoint;
        [SerializeField] private float groundCheckRadius = 0.2f;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private LayerMask platformLayer;

        [Header("점프")]
        private int jumpCount = 0;
        private bool isGrounded = false;

        [Header("대쉬")]
        private bool isDashing = false;
        private float dashTimer = 0f;
        private float dashCooldownTimer = 0f;
        private Vector2 dashDirection;

        [Header("플랫폼 드롭")]
        private Collider2D currentPlatform;
        private float platformDropTimer = 0f;

        [Header("마우스 방향")]
        private bool facingRight = true;
        public bool FacingRight => facingRight;
        public Vector2 AimDirection { get; private set; }

        // 외부 접근용
        public bool IsGrounded => isGrounded;
        public bool IsDashing => isDashing;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            stats = GetComponent<PlayerStats>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            animator = GetComponentInChildren<Animator>();
        }

        private void Start()
        {
            stats.Initialize();
        }

        private void Update()
        {
            if (stats.IsDead) return;

            UpdateGroundCheck();
            UpdateMouseDirection();
            UpdateTimers();

            if (!isDashing)
            {
                HandleMovement();
                HandleJump();
                HandlePlatformDrop();
            }
            HandleDash();
            UpdateAnimations();
        }

        private void FixedUpdate()
        {
            if (isDashing)
            {
                rb.linearVelocity = dashDirection * GameConstants.DASH_SPEED;
            }
        }

        #region Ground Check

        private void UpdateGroundCheck()
        {
            bool wasGrounded = isGrounded;
            isGrounded = Physics2D.OverlapCircle(
                groundCheckPoint.position,
                groundCheckRadius,
                groundLayer | platformLayer
            );

            if (isGrounded && !wasGrounded)
            {
                jumpCount = 0; // 착지 시 점프 카운트 리셋
            }
        }

        #endregion

        #region Movement

        private void HandleMovement()
        {
            float moveInput = 0f;
            if (Input.GetKey(KeyCode.A)) moveInput = -1f;
            if (Input.GetKey(KeyCode.D)) moveInput = 1f;

            rb.linearVelocity = new Vector2(moveInput * stats.MoveSpeed, rb.linearVelocity.y);
        }

        #endregion

        #region Jump

        private void HandleJump()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (isGrounded)
                {
                    Jump();
                    jumpCount = 1;
                }
                else if (jumpCount < GameConstants.MAX_JUMP_COUNT)
                {
                    Jump();
                    jumpCount++;
                }
            }
        }

        private void Jump()
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f); // 이전 y속도 리셋
            rb.AddForce(Vector2.up * GameConstants.BASE_JUMP_FORCE, ForceMode2D.Impulse);
        }

        #endregion

        #region Platform Drop

        private void HandlePlatformDrop()
        {
            if (platformDropTimer > 0)
            {
                platformDropTimer -= Time.deltaTime;
                if (platformDropTimer <= 0 && currentPlatform != null)
                {
                    Physics2D.IgnoreCollision(GetComponent<Collider2D>(), currentPlatform, false);
                    currentPlatform = null;
                }
            }

            if (Input.GetKeyDown(KeyCode.S) && isGrounded)
            {
                // 현재 서있는 플랫폼 감지
                Collider2D platform = Physics2D.OverlapCircle(
                    groundCheckPoint.position,
                    groundCheckRadius,
                    platformLayer
                );

                if (platform != null)
                {
                    currentPlatform = platform;
                    Physics2D.IgnoreCollision(GetComponent<Collider2D>(), currentPlatform, true);
                    platformDropTimer = GameConstants.PLATFORM_DROP_DURATION;
                }
            }
        }

        #endregion

        #region Dash

        private void HandleDash()
        {
            if (Input.GetKeyDown(KeyCode.LeftShift) && dashCooldownTimer <= 0f && !isDashing)
            {
                // 이동 방향으로 대쉬 (입력이 없으면 바라보는 방향)
                float moveInput = 0f;
                if (Input.GetKey(KeyCode.A)) moveInput = -1f;
                if (Input.GetKey(KeyCode.D)) moveInput = 1f;

                if (Mathf.Abs(moveInput) < 0.1f)
                    moveInput = facingRight ? 1f : -1f;

                // 수직 입력도 포함 (점프 중 대쉬 시)
                float verticalInput = 0f;
                if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W)) verticalInput = 1f;
                if (Input.GetKey(KeyCode.S)) verticalInput = -1f;

                dashDirection = new Vector2(moveInput, verticalInput).normalized;
                if (dashDirection == Vector2.zero)
                    dashDirection = facingRight ? Vector2.right : Vector2.left;

                isDashing = true;
                dashTimer = GameConstants.DASH_DURATION;
                dashCooldownTimer = GameConstants.DASH_COOLDOWN;

                // 대쉬 중 무적 (자율 추가: 대쉬의 실용성 확보)
                stats.TakeDamage(0); // 무적 트리거가 아닌 별도 처리 필요
            }

            if (isDashing)
            {
                dashTimer -= Time.deltaTime;
                if (dashTimer <= 0f)
                {
                    isDashing = false;
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.5f, rb.linearVelocity.y);
                }
            }
        }

        #endregion

        #region Mouse Direction

        private void UpdateMouseDirection()
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos.z = 0;

            AimDirection = (mouseWorldPos - transform.position).normalized;

            bool shouldFaceRight = mouseWorldPos.x > transform.position.x;
            if (shouldFaceRight != facingRight)
            {
                facingRight = shouldFaceRight;
                // 캐릭터 반전
                Vector3 scale = transform.localScale;
                scale.x = facingRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
                transform.localScale = scale;
            }
        }

        #endregion

        #region Timers

        private void UpdateTimers()
        {
            if (dashCooldownTimer > 0f)
            {
                dashCooldownTimer -= Time.deltaTime;
                GameEvents.DashCooldownChanged(dashCooldownTimer, GameConstants.DASH_COOLDOWN);
            }
        }

        #endregion

        #region Animations

        private void UpdateAnimations()
        {
            if (animator == null) return;

            animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetFloat("VerticalVelocity", rb.linearVelocity.y);
            animator.SetBool("IsDashing", isDashing);
        }

        #endregion

        #region Collision

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // 몬스터 접촉 데미지 처리는 각 몬스터 스크립트에서 처리
        }

        #endregion

        #region Gizmos

        private void OnDrawGizmosSelected()
        {
            if (groundCheckPoint != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(groundCheckPoint.position, groundCheckRadius);
            }
        }

        #endregion
    }
}
