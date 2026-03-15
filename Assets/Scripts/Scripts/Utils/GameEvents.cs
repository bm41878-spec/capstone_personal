using System;

namespace DimensionRift.Utils
{
    /// <summary>
    /// 이벤트 시스템 - 컴포넌트간 느슨한 결합을 위한 이벤트 버스
    /// 자율 추가: 매니저-UI-플레이어 간 직접 참조를 줄여 유지보수성 향상
    /// </summary>
    public static class GameEvents
    {
        // === 플레이어 이벤트 ===
        public static event Action<float, float> OnPlayerHealthChanged;       // current, max
        public static event Action OnPlayerDeath;
        public static event Action OnPlayerRevive;
        public static event Action<float> OnPlayerDamaged;                    // damage amount

        // === 전투 이벤트 ===
        public static event Action<float, UnityEngine.Vector3, bool> OnDamageDealt; // damage, position, isCrit
        public static event Action<EnemyType> OnEnemyKilled;
        public static event Action OnBossDefeated;

        // === 아이템/재화 이벤트 ===
        public static event Action<int> OnGoldChanged;                        // total gold
        public static event Action<ItemType, int> OnItemPickedUp;            // item type, amount

        // === 게임 상태 이벤트 ===
        public static event Action<int> OnStageChanged;                       // stage number
        public static event Action<RoomType> OnRoomEntered;
        public static event Action OnGameOver;
        public static event Action OnGameClear;
        public static event Action OnGamePaused;
        public static event Action OnGameResumed;

        // === 스킬 이벤트 ===
        public static event Action<float, float> OnDashCooldownChanged;       // remaining, total
        public static event Action<float, float> OnSkillCooldownChanged;      // remaining, total

        // === 강화 이벤트 ===
        public static event Action<UpgradeType, int> OnUpgradePurchased;      // type, new level

        // === 발행 메서드 ===
        public static void PlayerHealthChanged(float current, float max) =>
            OnPlayerHealthChanged?.Invoke(current, max);

        public static void PlayerDeath() => OnPlayerDeath?.Invoke();
        public static void PlayerRevive() => OnPlayerRevive?.Invoke();
        public static void PlayerDamaged(float damage) => OnPlayerDamaged?.Invoke(damage);

        public static void DamageDealt(float damage, UnityEngine.Vector3 position, bool isCrit) =>
            OnDamageDealt?.Invoke(damage, position, isCrit);

        public static void EnemyKilled(EnemyType type) => OnEnemyKilled?.Invoke(type);
        public static void BossDefeated() => OnBossDefeated?.Invoke();

        public static void GoldChanged(int total) => OnGoldChanged?.Invoke(total);
        public static void ItemPickedUp(ItemType type, int amount) =>
            OnItemPickedUp?.Invoke(type, amount);

        public static void StageChanged(int stage) => OnStageChanged?.Invoke(stage);
        public static void RoomEntered(RoomType type) => OnRoomEntered?.Invoke(type);
        public static void GameOver() => OnGameOver?.Invoke();
        public static void GameClear() => OnGameClear?.Invoke();
        public static void GamePaused() => OnGamePaused?.Invoke();
        public static void GameResumed() => OnGameResumed?.Invoke();

        public static void DashCooldownChanged(float remaining, float total) =>
            OnDashCooldownChanged?.Invoke(remaining, total);

        public static void SkillCooldownChanged(float remaining, float total) =>
            OnSkillCooldownChanged?.Invoke(remaining, total);

        public static void UpgradePurchased(UpgradeType type, int level) =>
            OnUpgradePurchased?.Invoke(type, level);

        /// <summary>
        /// 모든 이벤트 구독 해제 (씬 전환 시 호출)
        /// </summary>
        public static void ClearAll()
        {
            OnPlayerHealthChanged = null;
            OnPlayerDeath = null;
            OnPlayerRevive = null;
            OnPlayerDamaged = null;
            OnDamageDealt = null;
            OnEnemyKilled = null;
            OnBossDefeated = null;
            OnGoldChanged = null;
            OnItemPickedUp = null;
            OnStageChanged = null;
            OnRoomEntered = null;
            OnGameOver = null;
            OnGameClear = null;
            OnGamePaused = null;
            OnGameResumed = null;
            OnDashCooldownChanged = null;
            OnSkillCooldownChanged = null;
            OnUpgradePurchased = null;
        }
    }
}
