using UnityEngine;
using DimensionRift.Player;
using DimensionRift.Utils;

namespace DimensionRift.Weapons
{
    /// <summary>
    /// 석궁 무기
    /// 기본 공격: 바라보는 방향 일직선 화살 발사, 헤드샷 120% 치명타
    /// 특수 스킬: 마우스 위치에 화살비 (범위 5회 타격)
    /// </summary>
    public class CrossbowWeapon : WeaponBase
    {
        [Header("석궁 전용")]
        [SerializeField] private GameObject arrowPrefab;
        [SerializeField] private GameObject arrowRainPrefab;
        [SerializeField] private Transform firePoint;

        private void Awake()
        {
            weaponType = WeaponType.Crossbow;
            baseDamage = GameConstants.CROSSBOW_DAMAGE;
            baseAttackSpeed = GameConstants.CROSSBOW_ATTACK_SPEED;
            skillCooldown = GameConstants.CROSSBOW_SKILL_COOLDOWN;
        }

        public override void Attack(Vector2 targetPosition)
        {
            if (!isInitialized) return;

            // 바라보는 방향으로 화살 발사
            Vector2 direction = GetFacingDirection();

            if (arrowPrefab != null)
            {
                GameObject arrow = Instantiate(arrowPrefab, firePoint.position, Quaternion.identity);
                CrossbowArrow arrowComponent = arrow.GetComponent<CrossbowArrow>();
                if (arrowComponent != null)
                {
                    bool isCrit = playerStats.RollCritical();
                    float damage = CalculateFinalDamage(isCrit);
                    arrowComponent.Setup(direction, damage, isCrit,
                        GameConstants.CROSSBOW_PROJECTILE_SPEED,
                        GameConstants.CROSSBOW_HEADSHOT_MULTIPLIER);
                }
            }

            // TODO: 공격 애니메이션 트리거
        }

        public override void SpecialSkill(Vector2 targetPosition)
        {
            if (!isInitialized) return;

            // 마우스 위치에 화살비 생성
            if (arrowRainPrefab != null)
            {
                GameObject arrowRain = Instantiate(arrowRainPrefab, targetPosition, Quaternion.identity);
                ArrowRain rainComponent = arrowRain.GetComponent<ArrowRain>();
                if (rainComponent != null)
                {
                    float damage = CalculateFinalDamage(false); // 화살비는 기본 공격과 같은 데미지
                    rainComponent.Setup(damage, GameConstants.CROSSBOW_SKILL_HIT_COUNT,
                        GameConstants.CROSSBOW_SKILL_RADIUS);
                }
            }
        }
    }

    /// <summary>
    /// 석궁 화살 투사체
    /// </summary>
    public class CrossbowArrow : MonoBehaviour
    {
        private Vector2 direction;
        private float damage;
        private bool isCrit;
        private float speed;
        private float headshotMultiplier;
        private float lifetime = 5f;

        public void Setup(Vector2 dir, float dmg, bool crit, float spd, float headshot)
        {
            direction = dir;
            damage = dmg;
            isCrit = crit;
            speed = spd;
            headshotMultiplier = headshot;

            // 화살 회전
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);

            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy") || other.CompareTag("Boss"))
            {
                IDamageable damageable = other.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    float finalDamage = damage;

                    // 헤드샷 판정 (적의 상단 25% 영역에 맞으면 헤드샷)
                    Bounds bounds = other.bounds;
                    float headThreshold = bounds.center.y + bounds.extents.y * 0.5f;
                    if (transform.position.y >= headThreshold)
                    {
                        finalDamage *= headshotMultiplier;
                        isCrit = true;
                    }

                    damageable.TakeDamage(finalDamage, isCrit);
                    GameEvents.DamageDealt(finalDamage, transform.position, isCrit);
                }
                Destroy(gameObject);
            }
            else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
            {
                Destroy(gameObject);
            }
        }
    }

    /// <summary>
    /// 화살비 (석궁 특수 스킬)
    /// </summary>
    public class ArrowRain : MonoBehaviour
    {
        private float damagePerHit;
        private int hitCount;
        private float radius;
        private int currentHits = 0;
        private float hitInterval = 0.3f;
        private float hitTimer = 0f;

        public void Setup(float damage, int hits, float rad)
        {
            damagePerHit = damage;
            hitCount = hits;
            radius = rad;
        }

        private void Update()
        {
            hitTimer += Time.deltaTime;
            if (hitTimer >= hitInterval && currentHits < hitCount)
            {
                hitTimer = 0f;
                currentHits++;
                DealDamageInRadius();

                // TODO: 화살비 이펙트 생성
            }

            if (currentHits >= hitCount)
            {
                Destroy(gameObject, 0.5f);
            }
        }

        private void DealDamageInRadius()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Enemy") || hit.CompareTag("Boss"))
                {
                    IDamageable damageable = hit.GetComponent<IDamageable>();
                    if (damageable != null)
                    {
                        damageable.TakeDamage(damagePerHit, false);
                        GameEvents.DamageDealt(damagePerHit, hit.transform.position, false);
                    }
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, radius > 0 ? radius : GameConstants.CROSSBOW_SKILL_RADIUS);
        }
    }
}
