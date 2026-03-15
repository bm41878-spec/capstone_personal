using UnityEngine;
using System.Collections;
using DimensionRift.Player;
using DimensionRift.Utils;

namespace DimensionRift.Weapons
{
    /// <summary>
    /// 카타나 무기
    /// 기본 공격: 앞 1~2칸 범위 베기, 겹친 적 모두 피격, 5% 치명타
    /// 특수 스킬: 마우스 방향 빠른 거합, 적 1초간 기절
    /// </summary>
    public class KatanaWeapon : WeaponBase
    {
        [Header("카타나 전용")]
        [SerializeField] private Transform slashPoint;
        [SerializeField] private Vector2 slashSize = new Vector2(2f, 1.5f);
        [SerializeField] private GameObject slashEffectPrefab;
        [SerializeField] private GameObject iaiSlashEffectPrefab; // 거합 이펙트

        private void Awake()
        {
            weaponType = WeaponType.Katana;
            baseDamage = GameConstants.KATANA_DAMAGE;
            baseAttackSpeed = GameConstants.KATANA_ATTACK_SPEED;
            skillCooldown = GameConstants.KATANA_SKILL_COOLDOWN;
        }

        public override void Attack(Vector2 targetPosition)
        {
            if (!isInitialized) return;

            // 앞 1~2칸 범위 공격
            Vector2 attackCenter = (Vector2)slashPoint.position + GetFacingDirection() * (slashSize.x * 0.5f);

            Collider2D[] hits = Physics2D.OverlapBoxAll(attackCenter, slashSize, 0f);

            bool isCrit = playerStats.RollCritical(GameConstants.KATANA_CRIT_CHANCE);
            float damage = CalculateFinalDamage(isCrit);

            foreach (var hit in hits)
            {
                if (hit.CompareTag("Enemy") || hit.CompareTag("Boss"))
                {
                    IDamageable damageable = hit.GetComponent<IDamageable>();
                    if (damageable != null)
                    {
                        damageable.TakeDamage(damage, isCrit);
                        GameEvents.DamageDealt(damage, hit.transform.position, isCrit);

                        // 생명력 흡수
                        playerStats.ApplyLifesteal(damage);
                    }
                }
            }

            // 베기 이펙트
            if (slashEffectPrefab != null)
            {
                GameObject effect = Instantiate(slashEffectPrefab, slashPoint.position, Quaternion.identity);
                effect.transform.localScale = new Vector3(
                    playerController.FacingRight ? 1 : -1, 1, 1);
                Destroy(effect, 0.5f);
            }

            // TODO: 공격 애니메이션 트리거
        }

        public override void SpecialSkill(Vector2 targetPosition)
        {
            if (!isInitialized) return;
            StartCoroutine(IaiSlash(targetPosition));
        }

        /// <summary>
        /// 거합 (Iai Slash) - 마우스 방향으로 빠른 베기, 범위 내 적 1초간 기절
        /// </summary>
        private IEnumerator IaiSlash(Vector2 targetPosition)
        {
            Vector2 direction = ((Vector2)targetPosition - (Vector2)transform.position).normalized;
            float range = GameConstants.KATANA_SKILL_RANGE;

            // 거합 범위에 있는 모든 적 감지
            RaycastHit2D[] hits = Physics2D.BoxCastAll(
                transform.position,
                new Vector2(1f, 2f),
                0f,
                direction,
                range
            );

            // 거합 이펙트
            if (iaiSlashEffectPrefab != null)
            {
                Vector3 effectPos = transform.position + (Vector3)(direction * range * 0.5f);
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                GameObject effect = Instantiate(iaiSlashEffectPrefab, effectPos,
                    Quaternion.Euler(0, 0, angle));
                Destroy(effect, 1f);
            }

            foreach (var hit in hits)
            {
                if (hit.collider.CompareTag("Enemy") || hit.collider.CompareTag("Boss"))
                {
                    // 기절 적용
                    IStunnable stunnable = hit.collider.GetComponent<IStunnable>();
                    if (stunnable != null)
                    {
                        stunnable.Stun(GameConstants.KATANA_SKILL_STUN_DURATION);
                    }

                    // 데미지도 적용 (자율 추가: 거합이 데미지 없이 기절만 하면 밸런스상 약함)
                    IDamageable damageable = hit.collider.GetComponent<IDamageable>();
                    if (damageable != null)
                    {
                        float damage = CalculateFinalDamage(true); // 거합은 항상 치명타
                        damageable.TakeDamage(damage, true);
                        GameEvents.DamageDealt(damage, hit.point, true);
                    }
                }
            }

            yield return null;
        }

        private void OnDrawGizmosSelected()
        {
            if (slashPoint != null)
            {
                Gizmos.color = Color.red;
                Vector2 center = (Vector2)slashPoint.position +
                    (Application.isPlaying && playerController != null ?
                        GetFacingDirection() : Vector2.right) * (slashSize.x * 0.5f);
                Gizmos.DrawWireCube(center, slashSize);
            }
        }
    }
}
