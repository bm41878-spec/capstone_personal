using UnityEngine;
using System.Collections;
using DimensionRift.Utils;

namespace DimensionRift.Enemies
{
    /// <summary>
    /// 보스 기본 클래스
    /// 페이즈 시스템 내장, 새 보스 추가 시 이 클래스를 상속
    /// 자율 추가: 보스 몬스터가 미정이었으므로 기본 골렘 킹 보스 설계
    /// </summary>
    public abstract class BossBase : EnemyBase
    {
        [Header("보스 전용")]
        [SerializeField] protected int currentPhase = 1;
        [SerializeField] protected int maxPhase = 3;
        [SerializeField] protected string bossName = "Boss";

        protected bool isPhaseTransitioning = false;

        public string BossName => bossName;
        public int CurrentPhase => currentPhase;

        protected override void Start()
        {
            base.Start();
            OnPhaseStart(1);
        }

        public override void TakeDamage(float incomingDamage, bool isCrit = false)
        {
            base.TakeDamage(incomingDamage, isCrit);

            if (!isDead)
                CheckPhaseTransition();
        }

        protected virtual void CheckPhaseTransition()
        {
            float healthRatio = currentHealth / maxHealth;
            int newPhase = CalculatePhase(healthRatio);

            if (newPhase > currentPhase && !isPhaseTransitioning)
            {
                StartCoroutine(TransitionPhase(newPhase));
            }
        }

        protected abstract int CalculatePhase(float healthRatio);

        private IEnumerator TransitionPhase(int newPhase)
        {
            isPhaseTransitioning = true;
            OnPhaseEnd(currentPhase);

            // 페이즈 전환 연출
            rb.linearVelocity = Vector2.zero;
            if (animator != null)
                animator.SetTrigger("PhaseTransition");

            yield return new WaitForSeconds(1f);

            currentPhase = newPhase;
            OnPhaseStart(newPhase);
            isPhaseTransitioning = false;
        }

        protected abstract void OnPhaseStart(int phase);
        protected abstract void OnPhaseEnd(int phase);

        protected override void Die()
        {
            GameEvents.BossDefeated();
            base.Die();
        }
    }

    /// <summary>
    /// 골렘 킹 보스
    /// 자율 추가: 근접/원거리/범위 공격을 모두 활용하는 복합형 보스
    ///
    /// 페이즈 1 (100%-60%): 기본 패턴
    ///   - 느린 이동, 주먹 내려찍기 (근접 범위 데미지)
    ///   - 돌 던지기 (원거리 투사체)
    ///
    /// 페이즈 2 (60%-30%): 분노 모드
    ///   - 이동속도 증가
    ///   - 지면 충격파 추가 (바닥을 쳐서 충격파가 좌우로 이동)
    ///   - 돌 3방향 발사
    ///
    /// 페이즈 3 (30%-0%): 폭주 모드
    ///   - 전 패턴 강화
    ///   - 돌비 공격 (천장에서 돌 떨어짐)
    ///   - 체력 회복 1회 (전체 체력의 10%)
    /// </summary>
    public class GolemKingBoss : BossBase
    {
        [Header("골렘 킹 전용")]
        [SerializeField] private GameObject rockProjectilePrefab;
        [SerializeField] private GameObject shockwavePrefab;
        [SerializeField] private GameObject rockRainPrefab;
        [SerializeField] private Transform fistPoint;
        [SerializeField] private float smashRadius = 3f;
        [SerializeField] private float smashDamageMultiplier = 2f;

        private float actionTimer = 0f;
        private float actionCooldown = 2f;
        private bool hasHealed = false;

        protected override void Awake()
        {
            base.Awake();
            enemyType = EnemyType.GolemKing;
            bossName = "골렘 킹";
            maxHealth = GameConstants.GOLEM_KING_HEALTH;
            damage = GameConstants.GOLEM_KING_DAMAGE;
            moveSpeed = GameConstants.GOLEM_KING_MOVE_SPEED;
            detectionRange = 20f;
            attackRange = 3f;
            maxPhase = 3;
        }

        protected override void Update()
        {
            base.Update();

            if (actionTimer > 0)
                actionTimer -= Time.deltaTime;
        }

        protected override int CalculatePhase(float healthRatio)
        {
            if (healthRatio <= GameConstants.GOLEM_KING_PHASE3_THRESHOLD) return 3;
            if (healthRatio <= GameConstants.GOLEM_KING_PHASE2_THRESHOLD) return 2;
            return 1;
        }

        protected override void OnPhaseStart(int phase)
        {
            switch (phase)
            {
                case 2:
                    moveSpeed = GameConstants.GOLEM_KING_MOVE_SPEED * 1.3f;
                    actionCooldown = 1.5f;
                    // 분노 시각 이펙트
                    if (spriteRenderer != null)
                        spriteRenderer.color = new Color(1f, 0.7f, 0.7f);
                    break;
                case 3:
                    moveSpeed = GameConstants.GOLEM_KING_MOVE_SPEED * 1.5f;
                    actionCooldown = 1f;
                    if (spriteRenderer != null)
                        spriteRenderer.color = new Color(1f, 0.4f, 0.4f);
                    // 1회 체력 회복
                    if (!hasHealed)
                    {
                        hasHealed = true;
                        currentHealth += maxHealth * 0.1f;
                        currentHealth = Mathf.Min(currentHealth, maxHealth);
                    }
                    break;
            }
        }

        protected override void OnPhaseEnd(int phase) { }

        protected override void CombatBehavior()
        {
            if (isPhaseTransitioning) return;

            FacePlayer();
            float dist = DistanceToPlayer();

            if (actionTimer <= 0)
            {
                // 행동 선택
                ChooseAction(dist);
                return;
            }

            // 기본적으로 플레이어에게 접근
            if (dist > attackRange)
            {
                Vector2 dir = DirectionToPlayer();
                rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }
        }

        private void ChooseAction(float dist)
        {
            float rand = Random.value;

            switch (currentPhase)
            {
                case 1:
                    if (dist <= attackRange)
                        StartCoroutine(FistSmash());
                    else
                        StartCoroutine(ThrowRock());
                    break;

                case 2:
                    if (dist <= attackRange)
                    {
                        if (rand < 0.5f) StartCoroutine(FistSmash());
                        else StartCoroutine(Shockwave());
                    }
                    else
                    {
                        StartCoroutine(ThrowRockSpread());
                    }
                    break;

                case 3:
                    if (rand < 0.3f) StartCoroutine(RockRain());
                    else if (dist <= attackRange)
                    {
                        if (rand < 0.6f) StartCoroutine(FistSmash());
                        else StartCoroutine(Shockwave());
                    }
                    else
                    {
                        StartCoroutine(ThrowRockSpread());
                    }
                    break;
            }

            actionTimer = actionCooldown;
        }

        /// <summary>
        /// 주먹 내려찍기 (근접 범위)
        /// </summary>
        private IEnumerator FistSmash()
        {
            rb.linearVelocity = Vector2.zero;
            if (animator != null) animator.SetTrigger("Smash");

            yield return new WaitForSeconds(0.5f);

            Vector2 smashPos = fistPoint != null ? (Vector2)fistPoint.position : (Vector2)transform.position;
            Collider2D[] hits = Physics2D.OverlapCircleAll(smashPos, smashRadius);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    var stats = hit.GetComponent<Player.PlayerStats>();
                    if (stats != null)
                        stats.TakeDamage(damage * smashDamageMultiplier * damageMultiplier);
                }
            }

            // 카메라 쉐이크 (자율 추가: 임팩트 연출)
            // CameraShake.Instance?.Shake(0.2f, 0.3f);
        }

        /// <summary>
        /// 돌 던지기 (단일)
        /// </summary>
        private IEnumerator ThrowRock()
        {
            if (animator != null) animator.SetTrigger("Throw");
            yield return new WaitForSeconds(0.3f);

            SpawnRock(DirectionToPlayer());
        }

        /// <summary>
        /// 돌 3방향 발사 (페이즈 2+)
        /// </summary>
        private IEnumerator ThrowRockSpread()
        {
            if (animator != null) animator.SetTrigger("Throw");
            yield return new WaitForSeconds(0.3f);

            Vector2 dir = DirectionToPlayer();
            SpawnRock(dir);
            SpawnRock(Quaternion.Euler(0, 0, 20) * dir);
            SpawnRock(Quaternion.Euler(0, 0, -20) * dir);
        }

        private void SpawnRock(Vector2 direction)
        {
            if (rockProjectilePrefab == null) return;

            Vector3 spawnPos = transform.position + Vector3.up * 1.5f;
            GameObject rock = Instantiate(rockProjectilePrefab, spawnPos, Quaternion.identity);

            EnemyArrow rockComp = rock.GetComponent<EnemyArrow>();
            if (rockComp != null)
            {
                rockComp.Setup(direction, damage * damageMultiplier, 6f);
            }
        }

        /// <summary>
        /// 지면 충격파 (페이즈 2+)
        /// </summary>
        private IEnumerator Shockwave()
        {
            rb.linearVelocity = Vector2.zero;
            if (animator != null) animator.SetTrigger("Smash");
            yield return new WaitForSeconds(0.5f);

            if (shockwavePrefab != null)
            {
                // 좌우 양쪽으로 충격파 발사
                Instantiate(shockwavePrefab, transform.position, Quaternion.identity)
                    .GetComponent<ShockwaveProjectile>()?.Setup(Vector2.right, damage * damageMultiplier);
                Instantiate(shockwavePrefab, transform.position, Quaternion.identity)
                    .GetComponent<ShockwaveProjectile>()?.Setup(Vector2.left, damage * damageMultiplier);
            }
        }

        /// <summary>
        /// 돌비 (페이즈 3)
        /// </summary>
        private IEnumerator RockRain()
        {
            if (animator != null) animator.SetTrigger("RockRain");
            yield return new WaitForSeconds(0.5f);

            for (int i = 0; i < 8; i++)
            {
                if (rockRainPrefab != null)
                {
                    float randomX = Random.Range(-8f, 8f) + transform.position.x;
                    Vector3 spawnPos = new Vector3(randomX, transform.position.y + 10f, 0);
                    GameObject rock = Instantiate(rockRainPrefab, spawnPos, Quaternion.identity);
                    EnemyArrow rockComp = rock.GetComponent<EnemyArrow>();
                    if (rockComp != null)
                        rockComp.Setup(Vector2.down, damage * 0.8f * damageMultiplier, 8f);
                }
                yield return new WaitForSeconds(0.2f);
            }
        }
    }

    /// <summary>
    /// 충격파 투사체 (골렘 킹 전용)
    /// </summary>
    public class ShockwaveProjectile : MonoBehaviour
    {
        private Vector2 direction;
        private float damage;
        private float speed = 7f;

        public void Setup(Vector2 dir, float dmg)
        {
            direction = dir;
            damage = dmg;
            Destroy(gameObject, 3f);
        }

        private void Update()
        {
            transform.Translate(direction * speed * Time.deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                var stats = other.GetComponent<Player.PlayerStats>();
                if (stats != null)
                    stats.TakeDamage(damage);
                // 충격파는 관통함 (Destroy 안 함)
            }
        }
    }
}
