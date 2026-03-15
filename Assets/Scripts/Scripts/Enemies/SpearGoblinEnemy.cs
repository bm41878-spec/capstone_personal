using UnityEngine;
using System.Collections;
using DimensionRift.Utils;

namespace DimensionRift.Enemies
{
    /// <summary>
    /// 창 고블린
    /// 체력 50, 공격력 10, 공격속도 0.8초
    /// 좌우 순찰, 플레이어 방향으로 창 찌르기 공격
    /// 드랍: 2~4 골드(100%), 강화보석(5%)
    /// </summary>
    public class SpearGoblinEnemy : EnemyBase
    {
        [Header("창 고블린 전용")]
        [SerializeField] private Transform spearPoint;
        [SerializeField] private Vector2 spearHitbox = new Vector2(2f, 1f);
        private float attackTimer = 0f;
        private bool isAttacking = false;

        protected override void Awake()
        {
            base.Awake();
            enemyType = EnemyType.SpearGoblin;
            maxHealth = GameConstants.SPEAR_GOBLIN_HEALTH;
            damage = GameConstants.SPEAR_GOBLIN_DAMAGE;
            moveSpeed = GameConstants.SPEAR_GOBLIN_MOVE_SPEED;
            attackSpeed = GameConstants.SPEAR_GOBLIN_ATTACK_SPEED;
            attackRange = GameConstants.SPEAR_GOBLIN_ATTACK_RANGE;
            detectionRange = 6f;
        }

        protected override void Update()
        {
            base.Update();

            if (attackTimer > 0)
                attackTimer -= Time.deltaTime;
        }

        protected override void CombatBehavior()
        {
            if (isAttacking) return;

            FacePlayer();
            float dist = DistanceToPlayer();

            if (dist <= attackRange && attackTimer <= 0)
            {
                // 공격 범위 내: 창 찌르기
                StartCoroutine(SpearAttack());
            }
            else if (dist > attackRange)
            {
                // 접근
                Vector2 dir = DirectionToPlayer();
                rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }
        }

        private IEnumerator SpearAttack()
        {
            isAttacking = true;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

            // 공격 준비 (짧은 딜레이)
            if (animator != null)
                animator.SetTrigger("Attack");

            yield return new WaitForSeconds(0.2f);

            // 창 공격 판정
            Vector2 attackCenter = spearPoint != null ?
                (Vector2)spearPoint.position :
                (Vector2)transform.position + DirectionToPlayer() * attackRange * 0.5f;

            Collider2D[] hits = Physics2D.OverlapBoxAll(attackCenter, spearHitbox, 0f);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    var playerStats = hit.GetComponent<Player.PlayerStats>();
                    if (playerStats != null)
                    {
                        playerStats.TakeDamage(damage * damageMultiplier);
                    }
                }
            }

            attackTimer = attackSpeed;
            isAttacking = false;
        }

        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();

            if (spearPoint != null)
            {
                Gizmos.color = Color.magenta;
                Gizmos.DrawWireCube(spearPoint.position, spearHitbox);
            }
        }
    }
}
