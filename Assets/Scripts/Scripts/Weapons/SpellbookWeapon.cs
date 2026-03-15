using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DimensionRift.Player;
using DimensionRift.Utils;

namespace DimensionRift.Weapons
{
    /// <summary>
    /// 주문서 무기
    /// 기본 공격: 마우스에 가장 가까운 몬스터에게 유도 파이어볼 3발 발사
    /// 특수 스킬: 기본 공격 강화 - 파이어볼 적중 시 바닥 화염장판 도트 데미지
    /// </summary>
    public class SpellbookWeapon : WeaponBase
    {
        [Header("주문서 전용")]
        [SerializeField] private GameObject fireballPrefab;
        [SerializeField] private GameObject fireGroundPrefab; // 화염 장판
        [SerializeField] private Transform castPoint;

        private bool isEnhanced = false;
        private float enhancedTimer = 0f;

        private void Awake()
        {
            weaponType = WeaponType.Spellbook;
            baseDamage = GameConstants.SPELLBOOK_DAMAGE;
            baseAttackSpeed = GameConstants.SPELLBOOK_ATTACK_SPEED;
            skillCooldown = GameConstants.SPELLBOOK_SKILL_COOLDOWN;
        }

        private void Update()
        {
            if (isEnhanced)
            {
                enhancedTimer -= Time.deltaTime;
                if (enhancedTimer <= 0f)
                    isEnhanced = false;
            }
        }

        public override void Attack(Vector2 targetPosition)
        {
            if (!isInitialized) return;

            // 마우스 포인터에 가장 가까운 몬스터 찾기
            Transform nearestEnemy = FindNearestEnemyToMouse(targetPosition);

            if (nearestEnemy == null) return; // 타겟 없으면 공격 안함

            // 파이어볼 3발 연속 발사
            StartCoroutine(FireSequence(nearestEnemy));
        }

        private IEnumerator FireSequence(Transform target)
        {
            for (int i = 0; i < GameConstants.SPELLBOOK_FIREBALL_COUNT; i++)
            {
                if (target == null || !target.gameObject.activeInHierarchy) yield break;

                SpawnFireball(target);
                yield return new WaitForSeconds(0.15f); // 발사 간격
            }
        }

        private void SpawnFireball(Transform target)
        {
            if (fireballPrefab == null) return;

            // 약간 랜덤 오프셋으로 발사 (자율 추가: 시각적 다양성)
            Vector2 offset = Random.insideUnitCircle * 0.3f;
            Vector3 spawnPos = castPoint.position + (Vector3)offset;

            GameObject fireball = Instantiate(fireballPrefab, spawnPos, Quaternion.identity);
            HomingFireball fb = fireball.GetComponent<HomingFireball>();
            if (fb != null)
            {
                bool isCrit = playerStats.RollCritical();
                float damage = CalculateFinalDamage(isCrit);
                float speed = playerStats.MoveSpeed * GameConstants.SPELLBOOK_FIREBALL_SPEED_RATIO;
                fb.Setup(target, damage, isCrit, speed, isEnhanced, fireGroundPrefab);
            }
        }

        public override void SpecialSkill(Vector2 targetPosition)
        {
            if (!isInitialized) return;

            isEnhanced = true;
            enhancedTimer = GameConstants.SPELLBOOK_SKILL_DURATION;

            // TODO: 강화 이펙트 (캐릭터 주변 오라 등)
        }

        /// <summary>
        /// 마우스 위치에서 가장 가까운 적 찾기
        /// </summary>
        private Transform FindNearestEnemyToMouse(Vector2 mousePos)
        {
            Collider2D[] enemies = Physics2D.OverlapCircleAll(mousePos, 50f); // 맵 전체 범위
            Transform nearest = null;
            float minDist = float.MaxValue;

            foreach (var col in enemies)
            {
                if (col.CompareTag("Enemy") || col.CompareTag("Boss"))
                {
                    float dist = Vector2.Distance(mousePos, col.transform.position);
                    if (dist < minDist)
                    {
                        minDist = dist;
                        nearest = col.transform;
                    }
                }
            }

            return nearest;
        }
    }

    /// <summary>
    /// 유도 파이어볼 투사체
    /// </summary>
    public class HomingFireball : MonoBehaviour
    {
        private Transform target;
        private float damage;
        private bool isCrit;
        private float speed;
        private bool isEnhanced;
        private GameObject fireGroundPrefab;
        private float lifetime = 8f;
        private float homingStrength = 5f; // 유도 강도

        public void Setup(Transform tgt, float dmg, bool crit, float spd,
            bool enhanced, GameObject fireGround)
        {
            target = tgt;
            damage = dmg;
            isCrit = crit;
            speed = Mathf.Max(5f, spd); // 최소 속도 보장
            isEnhanced = enhanced;
            fireGroundPrefab = fireGround;

            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            if (target == null || !target.gameObject.activeInHierarchy)
            {
                // 타겟이 사라지면 직진
                transform.Translate(Vector3.up * speed * Time.deltaTime);
                return;
            }

            // 유도 로직
            Vector2 direction = ((Vector2)target.position - (Vector2)transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

            // 부드러운 회전
            Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
                homingStrength * Time.deltaTime);

            transform.Translate(Vector3.up * speed * Time.deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy") || other.CompareTag("Boss"))
            {
                IDamageable damageable = other.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    damageable.TakeDamage(damage, isCrit);
                    GameEvents.DamageDealt(damage, transform.position, isCrit);

                    // 강화 상태: 바닥에 화염 장판 생성
                    if (isEnhanced && fireGroundPrefab != null)
                    {
                        GameObject fire = Instantiate(fireGroundPrefab,
                            other.transform.position, Quaternion.identity);
                        FireGround fg = fire.GetComponent<FireGround>();
                        if (fg != null)
                        {
                            fg.Setup(GameConstants.SPELLBOOK_DOT_DAMAGE,
                                GameConstants.SPELLBOOK_DOT_DURATION,
                                GameConstants.SPELLBOOK_DOT_TICK_RATE);
                        }
                    }
                }
                Destroy(gameObject);
            }
            else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
            {
                // 강화 상태에서 바닥에 닿아도 장판 생성
                if (isEnhanced && fireGroundPrefab != null)
                {
                    GameObject fire = Instantiate(fireGroundPrefab,
                        transform.position, Quaternion.identity);
                    FireGround fg = fire.GetComponent<FireGround>();
                    if (fg != null)
                    {
                        fg.Setup(GameConstants.SPELLBOOK_DOT_DAMAGE,
                            GameConstants.SPELLBOOK_DOT_DURATION,
                            GameConstants.SPELLBOOK_DOT_TICK_RATE);
                    }
                }
                Destroy(gameObject);
            }
        }
    }

    /// <summary>
    /// 화염 장판 - 도트 데미지
    /// </summary>
    public class FireGround : MonoBehaviour
    {
        private float damagePerTick;
        private float duration;
        private float tickRate;
        private float tickTimer;
        private float lifetimeTimer;

        [SerializeField] private float radius = 1.5f;

        public void Setup(float damage, float dur, float tick)
        {
            damagePerTick = damage;
            duration = dur;
            tickRate = tick;
            lifetimeTimer = duration;
        }

        private void Update()
        {
            lifetimeTimer -= Time.deltaTime;
            if (lifetimeTimer <= 0)
            {
                Destroy(gameObject);
                return;
            }

            tickTimer += Time.deltaTime;
            if (tickTimer >= tickRate)
            {
                tickTimer = 0f;
                DealDamage();
            }
        }

        private void DealDamage()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Enemy") || hit.CompareTag("Boss"))
                {
                    IDamageable damageable = hit.GetComponent<IDamageable>();
                    if (damageable != null)
                    {
                        damageable.TakeDamage(damagePerTick, false);
                    }
                }
            }
        }
    }
}
