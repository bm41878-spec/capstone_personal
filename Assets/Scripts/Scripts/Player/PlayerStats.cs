using UnityEngine;
using DimensionRift.Utils;

namespace DimensionRift.Player
{
    /// <summary>
    /// 플레이어 스탯 관리
    /// 기본값 + 영구 강화 + 런 내 버프를 모두 계산
    /// </summary>
    public class PlayerStats : MonoBehaviour
    {
        [Header("현재 스탯 (런타임 - 읽기 전용)")]
        [SerializeField] private float currentHealth;
        [SerializeField] private float maxHealth;
        [SerializeField] private float moveSpeed;
        [SerializeField] private float attackPower;
        [SerializeField] private float attackSpeed;
        [SerializeField] private float defense;
        [SerializeField] private float critChance;
        [SerializeField] private float critMultiplier;
        [SerializeField] private float lifesteal;
        [SerializeField] private float goldBonus;

        [Header("업그레이드 당 증가량")]
        [SerializeField] private float moveSpeedPerLevel = 0.3f;
        [SerializeField] private float attackSpeedPerLevel = 0.05f;
        [SerializeField] private float attackPowerPerLevel = 2f;
        [SerializeField] private float maxHealthPerLevel = 10f;
        [SerializeField] private float defensePerLevel = 1f;
        [SerializeField] private float critChancePerLevel = 0.02f;
        [SerializeField] private float lifestealPerLevel = 0.01f;
        [SerializeField] private float goldBonusPerLevel = 0.1f;

        [Header("무적 시간")]
        [SerializeField] private float invincibilityDuration = GameConstants.INVINCIBILITY_DURATION;
        private float invincibilityTimer = 0f;
        public bool IsInvincible => invincibilityTimer > 0f;

        [Header("부활")]
        private int reviveCount = 0;
        public bool CanRevive => reviveCount > 0;

        // === 프로퍼티 ===
        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        public float MoveSpeed => moveSpeed;
        public float AttackPower => attackPower;
        public float AttackSpeed => attackSpeed;
        public float Defense => defense;
        public float CritChance => critChance;
        public float CritMultiplier => critMultiplier;
        public float Lifesteal => lifesteal;
        public float GoldBonus => goldBonus;
        public bool IsDead => currentHealth <= 0;

        public void Initialize()
        {
            var save = SaveSystem.Data;

            // 기본값 + 영구 강화
            maxHealth = GameConstants.BASE_HEALTH + save.maxHealthLevel * maxHealthPerLevel;
            moveSpeed = GameConstants.BASE_MOVE_SPEED + save.moveSpeedLevel * moveSpeedPerLevel;
            attackPower = save.attackPowerLevel * attackPowerPerLevel; // 무기별 기본 공격력에 더해짐
            attackSpeed = save.attackSpeedLevel * attackSpeedPerLevel; // 비율로 적용
            defense = GameConstants.BASE_DEFENSE + save.defenseLevel * defensePerLevel;
            critChance = GameConstants.BASE_CRIT_CHANCE + save.critChanceLevel * critChancePerLevel;
            critMultiplier = GameConstants.BASE_CRIT_MULTIPLIER;
            lifesteal = GameConstants.BASE_LIFESTEAL + save.lifestealLevel * lifestealPerLevel;
            goldBonus = save.goldBonusLevel * goldBonusPerLevel;
            reviveCount = save.reviveCount;

            currentHealth = maxHealth;

            GameEvents.PlayerHealthChanged(currentHealth, maxHealth);
        }

        private void Update()
        {
            if (invincibilityTimer > 0f)
                invincibilityTimer -= Time.deltaTime;
        }

        /// <summary>
        /// 데미지 처리
        /// </summary>
        public void TakeDamage(float rawDamage)
        {
            if (IsDead || IsInvincible) return;

            float finalDamage = Mathf.Max(0, rawDamage - defense);
            currentHealth = Mathf.Max(0, currentHealth - finalDamage);
            invincibilityTimer = invincibilityDuration;

            GameEvents.PlayerDamaged(finalDamage);
            GameEvents.PlayerHealthChanged(currentHealth, maxHealth);

            if (currentHealth <= 0)
            {
                if (CanRevive)
                {
                    Revive();
                }
                else
                {
                    Die();
                }
            }
        }

        /// <summary>
        /// 체력 회복
        /// </summary>
        public void Heal(float amount)
        {
            if (IsDead) return;
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            GameEvents.PlayerHealthChanged(currentHealth, maxHealth);
        }

        /// <summary>
        /// 생명력 흡수 처리
        /// </summary>
        public void ApplyLifesteal(float damageDealt)
        {
            if (lifesteal <= 0) return;
            float healAmount = damageDealt * lifesteal;
            Heal(healAmount);
        }

        /// <summary>
        /// 치명타 판정
        /// </summary>
        public bool RollCritical(float bonusCritChance = 0f)
        {
            return Random.value < (critChance + bonusCritChance);
        }

        /// <summary>
        /// 최종 데미지 계산 (무기 기본 공격력 + 강화 보너스)
        /// </summary>
        public float CalculateDamage(float weaponBaseDamage, bool isCrit, float bonusMultiplier = 1f)
        {
            float totalDamage = (weaponBaseDamage + attackPower) * bonusMultiplier;
            if (isCrit)
                totalDamage *= critMultiplier;
            return totalDamage;
        }

        private void Revive()
        {
            reviveCount--;
            currentHealth = maxHealth * 0.5f; // 50% 체력으로 부활
            invincibilityTimer = 3f; // 부활 후 3초 무적
            GameEvents.PlayerRevive();
            GameEvents.PlayerHealthChanged(currentHealth, maxHealth);
        }

        private void Die()
        {
            GameEvents.PlayerDeath();
        }

        /// <summary>
        /// 런 내 임시 버프 (스테이지 내 아이템 효과 등)
        /// </summary>
        public void ApplyTempBuff(UpgradeType type, float value)
        {
            switch (type)
            {
                case UpgradeType.MoveSpeed: moveSpeed += value; break;
                case UpgradeType.AttackSpeed: attackSpeed += value; break;
                case UpgradeType.AttackPower: attackPower += value; break;
                case UpgradeType.MaxHealth:
                    maxHealth += value;
                    currentHealth += value;
                    GameEvents.PlayerHealthChanged(currentHealth, maxHealth);
                    break;
                case UpgradeType.Defense: defense += value; break;
                case UpgradeType.CritChance: critChance += value; break;
                case UpgradeType.Lifesteal: lifesteal += value; break;
            }
        }
    }
}
