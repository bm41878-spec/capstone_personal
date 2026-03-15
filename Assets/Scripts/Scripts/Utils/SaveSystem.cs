using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DimensionRift.Utils
{
    /// <summary>
    /// 세이브 데이터 구조
    /// 새 필드를 추가하면 자동으로 저장/로드에 반영됩니다.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        // === 재화 ===
        public int gold = 0;
        public int enhanceGems = 0;
        public int arrows = 0;
        public int slimeMucus = 0;

        // === 영구 강화 레벨 ===
        public int moveSpeedLevel = 0;
        public int attackSpeedLevel = 0;
        public int attackPowerLevel = 0;
        public int maxHealthLevel = 0;
        public int defenseLevel = 0;
        public int critChanceLevel = 0;
        public int lifestealLevel = 0;
        public int goldBonusLevel = 0;
        public int reviveCount = 0;

        // === 무기 잠금해제 ===
        public List<string> unlockedWeapons = new List<string> { "Crossbow", "Katana", "Spellbook" };

        // === 통계 ===
        public int totalRuns = 0;
        public int totalKills = 0;
        public int highestStage = 0;
        public int bossesDefeated = 0;

        // === 설정 ===
        public float masterVolume = 1f;
        public float bgmVolume = 0.7f;
        public float sfxVolume = 1f;
    }

    /// <summary>
    /// JSON 기반 세이브/로드 시스템
    /// </summary>
    public static class SaveSystem
    {
        private static readonly string SAVE_PATH = Path.Combine(Application.persistentDataPath, "save_data.json");
        private static SaveData _cachedData;

        public static SaveData Data
        {
            get
            {
                if (_cachedData == null)
                    Load();
                return _cachedData;
            }
        }

        public static void Save()
        {
            try
            {
                string json = JsonUtility.ToJson(_cachedData ?? new SaveData(), true);
                File.WriteAllText(SAVE_PATH, json);
                Debug.Log($"[SaveSystem] 저장 완료: {SAVE_PATH}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] 저장 실패: {e.Message}");
            }
        }

        public static void Load()
        {
            try
            {
                if (File.Exists(SAVE_PATH))
                {
                    string json = File.ReadAllText(SAVE_PATH);
                    _cachedData = JsonUtility.FromJson<SaveData>(json);
                    Debug.Log("[SaveSystem] 로드 완료");
                }
                else
                {
                    _cachedData = new SaveData();
                    Save();
                    Debug.Log("[SaveSystem] 새 세이브 파일 생성");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] 로드 실패: {e.Message}");
                _cachedData = new SaveData();
            }
        }

        public static void DeleteSave()
        {
            if (File.Exists(SAVE_PATH))
            {
                File.Delete(SAVE_PATH);
                _cachedData = new SaveData();
                Debug.Log("[SaveSystem] 세이브 파일 삭제됨");
            }
        }

        public static void AddGold(int amount)
        {
            Data.gold += amount;
            GameEvents.GoldChanged(Data.gold);
            Save();
        }

        public static bool SpendGold(int amount)
        {
            if (Data.gold >= amount)
            {
                Data.gold -= amount;
                GameEvents.GoldChanged(Data.gold);
                Save();
                return true;
            }
            return false;
        }

        public static void AddItem(ItemType type, int amount = 1)
        {
            switch (type)
            {
                case ItemType.Gold: Data.gold += amount; break;
                case ItemType.EnhanceGem: Data.enhanceGems += amount; break;
                case ItemType.Arrow: Data.arrows += amount; break;
                case ItemType.SlimeMucus: Data.slimeMucus += amount; break;
            }
            GameEvents.ItemPickedUp(type, amount);
            Save();
        }
    }
}
