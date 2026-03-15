using UnityEngine;
using System.Collections;
using DimensionRift.Utils;

namespace DimensionRift.Enemies
{
    /// <summary>
    /// 슬라임 몬스터
    /// 체력 20, 공격력 3, 좌우 순찰
    /// 접촉 시 데미지, 30% 확률 특수공격 (몸통 박치기 3배 데미지)
    /// 드랍: 1~3 골드(100%), 슬라임 점액(20%)
    /// </summary>
    public class SlimeEnemy : EnemyBase
    {
        [Header("슬라임 전용")]
        [SerializeField] private float chargeSpeed = 8f;
        private bool isCharging = false;
        private bool isPreparingCharge = false;
        private Vector2 chargeTarget;
        private float specialAttackCooldown = 3f;
        private float specialAttackTimer = 0f;

        protected override void Awake()
        {
            base.Awake();
            enemyType = EnemyType.Slime;
            maxHealth = GameConstants.SLIME_HEALTH;
            damage = GameConstants.SLIME_DAMAGE;
            moveSpeed = GameConstants.SLIME_MOVE_SPEED;
            detectionRange = GameConstants.SLIME_DETECTION_RANGE;
            attackRange = 1f;
        }

        protected override void Update()
        {
            base.Update();

            if (specialAttackTimer > 0)
                specialAttackTimer -= Time.deltaTime;
        }

        protected override void CombatBehavior()
        {
            if (isCharging || isPreparingCharge) return;

            FacePlayer();

            // 특수공격 판정
            if (specialAttackTimer <= 0 && IsPlayerInRange(detectionRange))
            {
                if (Random.value < GameConstants.SLIME_SPECIAL_CHANCE)
                {
                    StartCoroutine(ChargeAttack());
                    return;
                }
                specialAttackTimer = specialAttackCooldown;
            }

            // 일반 이동: 플레이어 방향으로 접근
            Vector2 dir = DirectionToPlayer();
            rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);
        }

        /// <summary>
        /// 특수공격: 0.8초 집중 후 플레이어 위치로 몸통 박치기
        /// </summary>
        private IEnumerator ChargeAttack()
        {
            isPreparingCharge = true;
            rb.linearVelocity = Vector2.zero;

            // 정신집중 (0.8초) - 시각적 피드백
            if (spriteRenderer != null)
                spriteRenderer.color = new Color(1f, 0.5f, 0.5f);

            if (animator != null)
                animator.SetTrigger("ChargePrep");

            yield return new WaitForSeconds(GameConstants.SLIME_CHARGE_DELAY);

            // 인식된 위치로 돌진
            if (playerTransform != null)
                chargeTarget = playerTransform.position;

            isPreparingCharge = false;
            isCharging = true;

            if (spriteRenderer != null)
                spriteRenderer.color = Color.red;

            Vector2 direction = (chargeTarget - (Vector2)transform.position).normalized;
            rb.linearVelocity = direction * chargeSpeed;

            // 돌진 지속 시간
            yield return new WaitForSeconds(0.5f);

            isCharging = false;
            rb.linearVelocity = Vector2.zero;
            specialAttackTimer = specialAttackCooldown;

            if (spriteRenderer != null)
                spriteRenderer.color = Color.white;
        }

        protected override void OnCollisionStay2D(Collision2D collision)
        {
            if (isDead || isStunned) return;

            if (collision.gameObject.CompareTag("Player"))
            {
                float finalDamage = isCharging ?
                    damage * GameConstants.SLIME_CHARGE_DAMAGE_MULT * damageMultiplier :
                    damage * damageMultiplier;

                var playerStats = collision.gameObject.GetComponent<Player.PlayerStats>();
                if (playerStats != null)
                {
                    playerStats.TakeDamage(finalDamage);
                }

                if (isCharging)
                {
                    isCharging = false;
                    rb.linearVelocity = Vector2.zero;
                }
            }
        }
    }
}
