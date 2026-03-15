using UnityEngine;
using System.Collections;
using DimensionRift.Utils;

namespace DimensionRift.Enemies
{
    /// <summary>
    /// 궁수 고블린
    /// 체력 35, 공격력 5, 공격속도 2초, 사거리 10
    /// 정해진 위치에서 가만히 대기, 사거리 내 플레이어에게 화살 발사
    /// 드랍: 2~3 골드(100%), 화살(10%)
    /// </summary>
    public class ArcherGoblinEnemy : EnemyBase
    {
        [Header("궁수 고블린 전용")]
        [SerializeField] private GameObject arrowPrefab;
        [SerializeField] private Transform firePoint;
        private float attackTimer = 0f;

        protected override void Awake()
        {
            base.Awake();
            enemyType = EnemyType.ArcherGoblin;
            maxHealth = GameConstants.ARCHER_GOBLIN_HEALTH;
            damage = GameConstants.ARCHER_GOBLIN_DAMAGE;
            attackSpeed = GameConstants.ARCHER_GOBLIN_ATTACK_SPEED;
            attackRange = GameConstants.ARCHER_GOBLIN_RANGE;
            detectionRange = GameConstants.ARCHER_GOBLIN_RANGE;
            moveSpeed = 0f; // 움직이지 않음
        }

        protected override void Update()
        {
            base.Update();

            if (attackTimer > 0)
                attackTimer -= Time.deltaTime;
        }

        /// <summary>
        /// 순찰 안 함 (가만히 서있음)
        /// </summary>
        protected override void PatrolBehavior()
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        protected override void CombatBehavior()
        {
            FacePlayer();
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

            if (attackTimer <= 0 && IsPlayerInRange(attackRange))
            {
                ShootArrow();
                attackTimer = attackSpeed;
            }
        }

        private void ShootArrow()
        {
            if (arrowPrefab == null || firePoint == null) return;

            if (animator != null)
                animator.SetTrigger("Attack");

            Vector2 direction = DirectionToPlayer();
            GameObject arrow = Instantiate(arrowPrefab, firePoint.position, Quaternion.identity);

            EnemyArrow arrowComp = arrow.GetComponent<EnemyArrow>();
            if (arrowComp != null)
            {
                arrowComp.Setup(direction, damage * damageMultiplier,
                    GameConstants.ARCHER_GOBLIN_ARROW_SPEED);
            }
        }
    }

    /// <summary>
    /// 적 화살 투사체
    /// </summary>
    public class EnemyArrow : MonoBehaviour
    {
        private Vector2 direction;
        private float damage;
        private float speed;

        public void Setup(Vector2 dir, float dmg, float spd)
        {
            direction = dir.normalized;
            damage = dmg;
            speed = spd;

            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);

            Destroy(gameObject, 5f);
        }

        private void Update()
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                var playerStats = other.GetComponent<Player.PlayerStats>();
                if (playerStats != null)
                {
                    playerStats.TakeDamage(damage);
                }
                Destroy(gameObject);
            }
            else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
            {
                Destroy(gameObject);
            }
        }
    }
}
