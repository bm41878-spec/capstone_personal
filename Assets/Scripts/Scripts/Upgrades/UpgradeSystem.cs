using UnityEngine;
using System;
using System.Collections.Generic;
using DimensionRift.Utils;

namespace DimensionRift.Upgrades
{
    /// <summary>
    /// 강화 항목 정의
    /// </summary>
    [Serializable]
    public class UpgradeDefinition
    {
        public UpgradeType type;
        public string displayName;
        public string description;
        public int maxLevel = 10;
        public int[] goldCosts;     // 레벨별 골드 비용
        public int[] gemCosts;      // 레벨별 보석 비용 (0이면 골드만 필요)
        public float valuePerLevel; // 레벨당 증가량

        public int GetGoldCost(int level)
        {
            if (goldCosts == null || level >= goldCosts.Length) return 999999;
            return goldCosts[level];
        }

        public int GetGemCost(int level)
        {
            if (gemCosts == null || level >= gemCosts.Length) return 0;
            return gemCosts[level];
        }
    }

    /// <summary>
    /// 강화 데이터 ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "UpgradeData", menuName = "DimensionRift/Upgrade Data")]
    public class UpgradeData : ScriptableObject
    {
        public List<UpgradeDefinition> upgrades = new List<UpgradeDefinition>();

        private void Reset()
        {
            // 기본 강화 목록 초기화
            upgrades = new List<UpgradeDefinition>
            {
                new UpgradeDefinition
                {
                    type = UpgradeType.MoveSpeed,
                    displayName = "이동속도",
                    description = "캐릭터의 이동속도를 증가시킵니다.",
                    maxLevel = 10,
                    goldCosts = new int[] { 50, 100, 150, 200, 300, 400, 500, 700, 900, 1200 },
                    valuePerLevel = 0.3f
                },
                new UpgradeDefinition
                {
                    type = UpgradeType.AttackSpeed,
                    displayName = "공격속도",
                    description = "무기의 공격속도를 증가시킵니다.",
                    maxLevel = 10,
                    goldCosts = new int[] { 80, 120, 180, 250, 350, 450, 600, 800, 1000, 1500 },
                    valuePerLevel = 0.05f
                },
                new UpgradeDefinition
                {
                    type = UpgradeType.AttackPower,
                    displayName = "공격력",
                    description = "무기의 기본 공격력을 증가시킵니다.",
                    maxLevel = 15,
                    goldCosts = new int[] { 60, 90, 130, 180, 240, 320, 420, 540, 680, 840, 1020, 1220, 1440, 1680, 2000 },
                    valuePerLevel = 2f
                },
                new UpgradeDefinition
                {
                    type = UpgradeType.MaxHealth,
                    displayName = "최대 체력",
                    description = "캐릭터의 최대 체력을 증가시킵니다.",
                    maxLevel = 15,
                    goldCosts = new int[] { 40, 70, 100, 140, 190, 250, 330, 420, 530, 660, 800, 960, 1140, 1340, 1600 },
                    valuePerLevel = 10f
                },
                new UpgradeDefinition
                {
                    type = UpgradeType.Defense,
                    displayName = "방어력",
                    description = "받는 피해를 감소시킵니다.",
                    maxLevel = 10,
                    goldCosts = new int[] { 70, 110, 160, 220, 300, 400, 520, 660, 820, 1000 },
                    valuePerLevel = 1f
                },
                new UpgradeDefinition
                {
                    type = UpgradeType.CritChance,
                    displayName = "치명타 확률",
                    description = "치명타가 발생할 확률을 증가시킵니다.",
                    maxLevel = 10,
                    goldCosts = new int[] { 100, 150, 220, 300, 400, 520, 660, 820, 1000, 1500 },
                    valuePerLevel = 0.02f
                },
                new UpgradeDefinition
                {
                    type = UpgradeType.Lifesteal,
                    displayName = "생명력 흡수",
                    description = "공격 시 데미지의 일부를 체력으로 회복합니다.",
                    maxLevel = 5,
                    goldCosts = new int[] { 200, 400, 700, 1100, 1600 },
                    gemCosts = new int[] { 1, 2, 3, 5, 8 },
                    valuePerLevel = 0.01f
                },
                new UpgradeDefinition
                {
                    type = UpgradeType.GoldBonus,
                    displayName = "골드 보너스",
                    description = "몬스터 처치 시 추가 골드를 획득합니다.",
                    maxLevel = 10,
                    goldCosts = new int[] { 80, 130, 190, 260, 340, 440, 560, 700, 860, 1050 },
                    valuePerLevel = 0.1f
                },
                new UpgradeDefinition
                {
                    type = UpgradeType.ReviveOnce,
                    displayName = "부활권",
                    description = "사망 시 1회 부활합니다. (중복 구매 가능)",
                    maxLevel = 99,
                    goldCosts = new int[] { 500 },
                    gemCosts = new int[] { 5 },
                    valuePerLevel = 1f
                }
            };
        }

        public UpgradeDefinition GetUpgrade(UpgradeType type)
        {
            return upgrades.Find(u => u.type == type);
        }
    }

    /// <summary>
    /// 강화소 매니저
    /// HomeScene의 강화소에서 사용
    /// </summary>
    public class UpgradeManager : MonoBehaviour
    {
        [SerializeField] private UpgradeData upgradeData;

        public static UpgradeManager Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        /// <summary>
        /// 강화 구매 시도
        /// </summary>
        public bool TryPurchaseUpgrade(UpgradeType type)
        {
            UpgradeDefinition def = upgradeData.GetUpgrade(type);
            if (def == null) return false;

            int currentLevel = GetCurrentLevel(type);
            if (currentLevel >= def.maxLevel) return false;

            int goldCost = def.GetGoldCost(Mathf.Min(currentLevel, def.goldCosts.Length - 1));
            int gemCost = def.GetGemCost(Mathf.Min(currentLevel,
                def.gemCosts != null ? def.gemCosts.Length - 1 : 0));

            var save = SaveSystem.Data;

            // 비용 확인
            if (save.gold < goldCost || save.enhanceGems < gemCost)
                return false;

            // 비용 차감
            save.gold -= goldCost;
            if (gemCost > 0) save.enhanceGems -= gemCost;

            // 레벨 증가
            SetLevel(type, currentLevel + 1);

            SaveSystem.Save();
            GameEvents.UpgradePurchased(type, currentLevel + 1);
            GameEvents.GoldChanged(save.gold);

            return true;
        }

        public int GetCurrentLevel(UpgradeType type)
        {
            var save = SaveSystem.Data;
            return type switch
            {
                UpgradeType.MoveSpeed => save.moveSpeedLevel,
                UpgradeType.AttackSpeed => save.attackSpeedLevel,
                UpgradeType.AttackPower => save.attackPowerLevel,
                UpgradeType.MaxHealth => save.maxHealthLevel,
                UpgradeType.Defense => save.defenseLevel,
                UpgradeType.CritChance => save.critChanceLevel,
                UpgradeType.Lifesteal => save.lifestealLevel,
                UpgradeType.GoldBonus => save.goldBonusLevel,
                UpgradeType.ReviveOnce => save.reviveCount,
                _ => 0
            };
        }

        private void SetLevel(UpgradeType type, int level)
        {
            var save = SaveSystem.Data;
            switch (type)
            {
                case UpgradeType.MoveSpeed: save.moveSpeedLevel = level; break;
                case UpgradeType.AttackSpeed: save.attackSpeedLevel = level; break;
                case UpgradeType.AttackPower: save.attackPowerLevel = level; break;
                case UpgradeType.MaxHealth: save.maxHealthLevel = level; break;
                case UpgradeType.Defense: save.defenseLevel = level; break;
                case UpgradeType.CritChance: save.critChanceLevel = level; break;
                case UpgradeType.Lifesteal: save.lifestealLevel = level; break;
                case UpgradeType.GoldBonus: save.goldBonusLevel = level; break;
                case UpgradeType.ReviveOnce: save.reviveCount = level; break;
            }
        }

        public UpgradeData GetUpgradeData() => upgradeData;
    }
}
