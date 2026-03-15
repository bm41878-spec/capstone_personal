using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DimensionRift.Managers;
using DimensionRift.Utils;
using DimensionRift.Upgrades;

namespace DimensionRift.UI
{
    /// <summary>
    /// 홈 씬 UI 컨트롤러
    /// 강화소, 차원의 균열 입구, 무기 선택창, 상점, 장비 인벤토리
    /// </summary>
    public class HomeUI : MonoBehaviour
    {
        [Header("메인 HUD")]
        [SerializeField] private TextMeshProUGUI goldText;
        [SerializeField] private TextMeshProUGUI gemText;
        [SerializeField] private TextMeshProUGUI statsText;

        [Header("네비게이션 버튼")]
        [SerializeField] private Button upgradeShopButton;
        [SerializeField] private Button weaponSelectButton;
        [SerializeField] private Button enterRiftButton;
        [SerializeField] private Button shopButton;
        [SerializeField] private Button inventoryButton;
        [SerializeField] private Button backToMenuButton;

        [Header("강화소 패널")]
        [SerializeField] private GameObject upgradePanel;
        [SerializeField] private Transform upgradeListContent;
        [SerializeField] private GameObject upgradeItemPrefab;
        [SerializeField] private Button upgradeBackButton;

        [Header("무기 선택 패널")]
        [SerializeField] private GameObject weaponSelectPanel;
        [SerializeField] private Button crossbowButton;
        [SerializeField] private Button katanaButton;
        [SerializeField] private Button spellbookButton;
        [SerializeField] private TextMeshProUGUI selectedWeaponText;
        [SerializeField] private Button weaponBackButton;

        [Header("상점 패널")]
        [SerializeField] private GameObject shopPanel;
        [SerializeField] private Button shopBackButton;

        [Header("인벤토리 패널")]
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private Button inventoryBackButton;

        private WeaponType selectedWeapon = WeaponType.Crossbow;

        private void Start()
        {
            CloseAllPanels();
            UpdateHUD();

            // 네비게이션 버튼
            upgradeShopButton?.onClick.AddListener(() => OpenPanel(upgradePanel));
            weaponSelectButton?.onClick.AddListener(() => OpenPanel(weaponSelectPanel));
            enterRiftButton?.onClick.AddListener(EnterRift);
            shopButton?.onClick.AddListener(() => OpenPanel(shopPanel));
            inventoryButton?.onClick.AddListener(() => OpenPanel(inventoryPanel));
            backToMenuButton?.onClick.AddListener(() => GameManager.Instance?.LoadMainMenu());

            // 뒤로가기 버튼
            upgradeBackButton?.onClick.AddListener(() => ClosePanel(upgradePanel));
            weaponBackButton?.onClick.AddListener(() => ClosePanel(weaponSelectPanel));
            shopBackButton?.onClick.AddListener(() => ClosePanel(shopPanel));
            inventoryBackButton?.onClick.AddListener(() => ClosePanel(inventoryPanel));

            // 무기 선택 버튼
            crossbowButton?.onClick.AddListener(() => SelectWeapon(WeaponType.Crossbow));
            katanaButton?.onClick.AddListener(() => SelectWeapon(WeaponType.Katana));
            spellbookButton?.onClick.AddListener(() => SelectWeapon(WeaponType.Spellbook));

            // 강화 목록 초기화
            InitializeUpgradeList();

            AudioManager.Instance?.PlayHomeBGM();
        }

        private void UpdateHUD()
        {
            var save = SaveSystem.Data;
            if (goldText != null) goldText.text = $"골드: {save.gold}";
            if (gemText != null) gemText.text = $"보석: {save.enhanceGems}";
            if (statsText != null)
            {
                statsText.text = $"총 런: {save.totalRuns}\n최고 스테이지: {save.highestStage}\n보스 처치: {save.bossesDefeated}";
            }
        }

        #region Panels

        private void OpenPanel(GameObject panel)
        {
            AudioManager.Instance?.PlayButtonSound();
            CloseAllPanels();
            panel?.SetActive(true);
        }

        private void ClosePanel(GameObject panel)
        {
            AudioManager.Instance?.PlayButtonSound();
            panel?.SetActive(false);
            UpdateHUD();
        }

        private void CloseAllPanels()
        {
            upgradePanel?.SetActive(false);
            weaponSelectPanel?.SetActive(false);
            shopPanel?.SetActive(false);
            inventoryPanel?.SetActive(false);
        }

        #endregion

        #region Weapon Selection

        private void SelectWeapon(WeaponType type)
        {
            selectedWeapon = type;
            AudioManager.Instance?.PlayButtonSound();

            string weaponName = type switch
            {
                WeaponType.Crossbow => "석궁",
                WeaponType.Katana => "카타나",
                WeaponType.Spellbook => "주문서",
                _ => "알 수 없음"
            };

            if (selectedWeaponText != null)
                selectedWeaponText.text = $"선택된 무기: {weaponName}";
        }

        #endregion

        #region Enter Rift

        private void EnterRift()
        {
            AudioManager.Instance?.PlayButtonSound();
            GameManager.Instance?.StartGame(selectedWeapon);
        }

        #endregion

        #region Upgrade List

        private void InitializeUpgradeList()
        {
            UpgradeManager upgradeManager = UpgradeManager.Instance;
            if (upgradeManager == null || upgradeListContent == null || upgradeItemPrefab == null) return;

            UpgradeData data = upgradeManager.GetUpgradeData();
            if (data == null) return;

            foreach (var upgrade in data.upgrades)
            {
                GameObject item = Instantiate(upgradeItemPrefab, upgradeListContent);
                UpgradeItemUI itemUI = item.GetComponent<UpgradeItemUI>();
                if (itemUI != null)
                {
                    itemUI.Setup(upgrade, upgradeManager);
                }
            }
        }

        #endregion
    }

    /// <summary>
    /// 개별 강화 아이템 UI
    /// </summary>
    public class UpgradeItemUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private Button purchaseButton;

        private UpgradeDefinition definition;
        private UpgradeManager manager;

        public void Setup(UpgradeDefinition def, UpgradeManager mgr)
        {
            definition = def;
            manager = mgr;
            UpdateDisplay();

            purchaseButton?.onClick.AddListener(TryPurchase);
        }

        private void TryPurchase()
        {
            if (manager.TryPurchaseUpgrade(definition.type))
            {
                AudioManager.Instance?.PlayUpgradeSound();
                UpdateDisplay();
            }
        }

        private void UpdateDisplay()
        {
            int level = manager.GetCurrentLevel(definition.type);

            if (nameText != null)
                nameText.text = definition.displayName;
            if (descText != null)
                descText.text = definition.description;
            if (levelText != null)
                levelText.text = $"Lv.{level} / {definition.maxLevel}";

            if (level >= definition.maxLevel)
            {
                if (costText != null) costText.text = "MAX";
                if (purchaseButton != null) purchaseButton.interactable = false;
            }
            else
            {
                int goldCost = definition.GetGoldCost(Mathf.Min(level, definition.goldCosts.Length - 1));
                int gemCost = definition.GetGemCost(Mathf.Min(level,
                    definition.gemCosts != null ? definition.gemCosts.Length - 1 : 0));

                string costStr = $"{goldCost} 골드";
                if (gemCost > 0) costStr += $" + {gemCost} 보석";
                if (costText != null) costText.text = costStr;
            }
        }
    }
}
