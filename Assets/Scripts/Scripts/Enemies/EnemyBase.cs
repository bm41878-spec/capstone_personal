using UnityEngine;
using System.Collections;
using DimensionRift.Utils;
using DimensionRift.Items;

namespace DimensionRift.Enemies
{
    /// <summary>
    /// 몬스터 기본 추상 클래스
    /// 모든 일반 몬스터와 보스는 이 클래스를 상속받습니다.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class EnemyBase : MonoBehaviour, IDamageable, IStunnable, IKnockbackable
    {
        [Header("기본 스탯")]
        [SerializeField] protected float maxHealth;
        [SerializeField] protected float currentHealth;
        [SerializeField] protected float damage;
        [SerializeField] protected float moveSpeed;
        [SerializeField] protected float attackSpeed;
        [SerializeField] protected float attackRange;
        [SerializeField] protected float detectionRange;
        [SerializeField] protected EnemyType enemyType;

        [Header("순찰")]
        [SerializeField] protected float patrolRange = 3f;
        protected Vector2 spawnPosition;
        protected bool movingRight = true;

        [Header("드랍 테이블")]
        [SerializeField] protected DropTable dropTable;

        [Header("컴포넌트")]
        protected Rigidbody2D rb;
        protected SpriteRenderer spriteRenderer;
        protected Animator animator;

        [Header("상태")]
        protected bool isStunned = false;
        protected float stunTimer = 0f;
        protected bool isDead = false;
        protected Transform playerTransform;

        // 난이도 스케일링 배율
        protected float healthMultiplier = 1f;
        protected float damageMultiplier = 1f;

        // === IDamageable ===
        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsDead => isDead;

        // === IStunnable ===
        public bool IsStunned => isStunned;

        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            animator = GetComponentInChildren<Animator>();
        }

        protected virtual void Start()
        {
            spawnPosition = transform.position;
            playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
            currentHealth = maxHealth * healthMultiplier;
        }

        protected virtual void Update()
        {
            if (isDead) return;

            UpdateStun();

            if (isStunned) return;

            if (playerTransform != null && IsPlayerInRange(detectionRange))
            {
                CombatBehavior();
            }
            else
            {
                PatrolBehavior();
            }
        }

        #region Core Behaviors

        /// <summary>
        /// 순찰 행동 - 스폰 지점 주변을 좌우로 이동
        /// </summary>
        protected virtual void PatrolBehavior()
        {
            float targetX = movingRight ?
                spawnPosition.x + patrolRange :
                spawnPosition.x - patrolRange;

            float directionX = targetX - transform.position.x;

            if (Mathf.Abs(directionX) < 0.2f)
            {
                movingRight = !movingRight;
                return;
            }

            rb.linearVelocity = new Vector2(Mathf.Sign(directionX) * moveSpeed, rb.linearVelocity.y);
            UpdateFacing(directionX > 0);
        }

        /// <summary>
        /// 전투 행동 - 하위 클래스에서 구현
        /// </summary>
        protected abstract void CombatBehavior();

        #endregion

        #region Damage & Death

        public virtual void TakeDamage(float incomingDamage, bool isCrit = false)
        {
            if (isDead) return;

            currentHealth -= incomingDamage;

            // 피격 이펙트
            StartCoroutine(FlashRed());

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        protected virtual void Die()
        {
            isDead = true;
            rb.linearVelocity = Vector2.zero;

            // 아이템 드랍
            if (dropTable != null)
            {
                dropTable.DropItems(transform.position);
            }

            GameEvents.EnemyKilled(enemyType);

            // 사망 애니메이션 후 제거
            if (animator != null)
                animator.SetTrigger("Die");

            // 콜라이더 비활성화
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            Destroy(gameObject, 1f);
        }

        protected IEnumerator FlashRed()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.red;
                yield return new WaitForSeconds(0.1f);
                if (spriteRenderer != null)
                    spriteRenderer.color = Color.white;
            }
        }

        #endregion

        #region Stun

        public void Stun(float duration)
        {
            isStunned = true;
            stunTimer = duration;
            rb.linearVelocity = Vector2.zero;

            if (animator != null)
                animator.SetBool("IsStunned", true);
        }

        private void UpdateStun()
        {
            if (isStunned)
            {
                stunTimer -= Time.deltaTime;
                if (stunTimer <= 0)
                {
                    isStunned = false;
                    if (animator != null)
                        animator.SetBool("IsStunned", false);
                }
            }
        }

        #endregion

        #region Knockback

        public void ApplyKnockback(Vector2 direction, float force)
        {
            if (isDead) return;
            rb.AddForce(direction.normalized * force, ForceMode2D.Impulse);
        }

        #endregion

        #region Helpers

        protected bool IsPlayerInRange(float range)
        {
            if (playerTransform == null) return false;
            return Vector2.Distance(transform.position, playerTransform.position) <= range;
        }

        protected float DistanceToPlayer()
        {
            if (playerTransform == null) return float.MaxValue;
            return Vector2.Distance(transform.position, playerTransform.position);
        }

        protected Vector2 DirectionToPlayer()
        {
            if (playerTransform == null) return Vector2.zero;
            return ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
        }

        protected void UpdateFacing(bool faceRight)
        {
            Vector3 scale = transform.localScale;
            scale.x = faceRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }

        protected void FacePlayer()
        {
            if (playerTransform == null) return;
            UpdateFacing(playerTransform.position.x > transform.position.x);
        }

        /// <summary>
        /// 난이도 스케일링 적용
        /// </summary>
        public void ApplyDifficultyScaling(int stageNumber)
        {
            healthMultiplier = Mathf.Pow(GameConstants.STAGE_HEALTH_MULTIPLIER, stageNumber - 1);
            damageMultiplier = Mathf.Pow(GameConstants.STAGE_DAMAGE_MULTIPLIER, stageNumber - 1);
            maxHealth *= healthMultiplier;
            currentHealth = maxHealth;
            damage *= damageMultiplier;
        }

        #endregion

        #region Contact Damage

        protected virtual void OnCollisionStay2D(Collision2D collision)
        {
            if (isDead || isStunned) return;

            if (collision.gameObject.CompareTag("Player"))
            {
                var playerStats = collision.gameObject.GetComponent<Player.PlayerStats>();
                if (playerStats != null)
                {
                    playerStats.TakeDamage(damage * damageMultiplier);
                }
            }
        }

        #endregion

        protected virtual void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
            Gizmos.color = Color.blue;
            Vector2 pos = Application.isPlaying ? spawnPosition : (Vector2)transform.position;
            Gizmos.DrawLine(pos + Vector2.left * patrolRange, pos + Vector2.right * patrolRange);
        }
    }
}
