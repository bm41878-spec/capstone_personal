using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DimensionRift.Utils;
using DimensionRift.Managers;

namespace DimensionRift.UI
{
    /// <summary>
    /// 게임 플레이 HUD
    /// 왼쪽 위: 체력바 (빨간색)
    /// 오른쪽 위: 골드 수급량
    /// 왼쪽 아래: 대쉬/특수스킬 쿨타임
    /// </summary>
    public class GameHUD : MonoBehaviour
    {
        [Header("체력 (왼쪽 위)")]
        [SerializeField] private Slider healthBar;
        [SerializeField] private Image healthBarFill;
        [SerializeField] private TextMeshProUGUI healthText;

        [Header("골드 (오른쪽 위)")]
        [SerializeField] private TextMeshProUGUI goldText;

        [Header("스테이지 정보")]
        [SerializeField] private TextMeshProUGUI stageText;

        [Header("쿨타임 (왼쪽 아래)")]
        [SerializeField] private Image dashCooldownImage;
        [SerializeField] private TextMeshProUGUI dashCooldownText;
        [SerializeField] private Image skillCooldownImage;
        [SerializeField] private TextMeshProUGUI skillCooldownText;

        [Header("보스 체력바")]
        [SerializeField] private GameObject bossHealthBarPanel;
        [SerializeField] private Slider bossHealthBar;
        [SerializeField] private TextMeshProUGUI bossNameText;

        [Header("게임오버 패널")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TextMeshProUGUI gameOverGoldText;
        [SerializeField] private TextMeshProUGUI gameOverStageText;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button homeButton;

        [Header("일시정지 패널")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button pauseHomeButton;
        [SerializeField] private Button pauseQuitButton;

        private void OnEnable()
        {
            GameEvents.OnPlayerHealthChanged += UpdateHealth;
            GameEvents.OnGoldChanged += UpdateGold;
            GameEvents.OnDashCooldownChanged += UpdateDashCooldown;
            GameEvents.OnSkillCooldownChanged += UpdateSkillCooldown;
            GameEvents.OnStageChanged += UpdateStage;
            GameEvents.OnGameOver += ShowGameOver;
            GameEvents.OnGamePaused += ShowPause;
            GameEvents.OnGameResumed += HidePause;
        }

        private void OnDisable()
        {
            GameEvents.OnPlayerHealthChanged -= UpdateHealth;
            GameEvents.OnGoldChanged -= UpdateGold;
            GameEvents.OnDashCooldownChanged -= UpdateDashCooldown;
            GameEvents.OnSkillCooldownChanged -= UpdateSkillCooldown;
            GameEvents.OnStageChanged -= UpdateStage;
            GameEvents.OnGameOver -= ShowGameOver;
            GameEvents.OnGamePaused -= ShowPause;
            GameEvents.OnGameResumed -= HidePause;
        }

        private void Start()
        {
            gameOverPanel?.SetActive(false);
            pausePanel?.SetActive(false);
            bossHealthBarPanel?.SetActive(false);

            // 버튼 이벤트
            retryButton?.onClick.AddListener(() =>
            {
                GameManager.Instance?.StartGame(GameManager.Instance.SelectedWeapon);
            });
            homeButton?.onClick.AddListener(() => GameManager.Instance?.LoadHome());
            resumeButton?.onClick.AddListener(() => GameManager.Instance?.TogglePause());
            pauseHomeButton?.onClick.AddListener(() => GameManager.Instance?.LoadHome());
            pauseQuitButton?.onClick.AddListener(() => GameManager.Instance?.QuitGame());

            // 체력바 색상
            if (healthBarFill != null)
                healthBarFill.color = Color.red;

            UpdateStage(GameManager.Instance != null ? GameManager.Instance.CurrentStage : 1);
        }

        #region Update Methods

        private void UpdateHealth(float current, float max)
        {
            if (healthBar != null)
            {
                healthBar.maxValue = max;
                healthBar.value = current;
            }
            if (healthText != null)
                healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
        }

        private void UpdateGold(int total)
        {
            if (goldText != null)
                goldText.text = $"{total} G";
        }

        private void UpdateDashCooldown(float remaining, float total)
        {
            if (dashCooldownImage != null)
                dashCooldownImage.fillAmount = remaining / total;
            if (dashCooldownText != null)
            {
                if (remaining > 0)
                    dashCooldownText.text = $"대쉬 {remaining:F1}s";
                else
                    dashCooldownText.text = "대쉬 준비";
            }
        }

        private void UpdateSkillCooldown(float remaining, float total)
        {
            if (skillCooldownImage != null)
                skillCooldownImage.fillAmount = remaining / total;
            if (skillCooldownText != null)
            {
                if (remaining > 0)
                    skillCooldownText.text = $"스킬 {remaining:F1}s";
                else
                    skillCooldownText.text = "스킬 준비";
            }
        }

        private void UpdateStage(int stage)
        {
            if (stageText != null)
                stageText.text = $"Stage {stage}";
        }

        #endregion

        #region Boss Health

        public void ShowBossHealth(string name, float current, float max)
        {
            bossHealthBarPanel?.SetActive(true);
            if (bossNameText != null) bossNameText.text = name;
            if (bossHealthBar != null)
            {
                bossHealthBar.maxValue = max;
                bossHealthBar.value = current;
            }
        }

        public void UpdateBossHealth(float current)
        {
            if (bossHealthBar != null)
                bossHealthBar.value = current;
        }

        public void HideBossHealth()
        {
            bossHealthBarPanel?.SetActive(false);
        }

        #endregion

        #region Game Over / Pause

        private void ShowGameOver()
        {
            gameOverPanel?.SetActive(true);
            if (gameOverGoldText != null)
                gameOverGoldText.text = $"획득 골드: {GameManager.Instance?.RunGold ?? 0} G";
            if (gameOverStageText != null)
                gameOverStageText.text = $"도달 스테이지: {GameManager.Instance?.CurrentStage ?? 1}";
        }

        private void ShowPause()
        {
            pausePanel?.SetActive(true);
        }

        private void HidePause()
        {
            pausePanel?.SetActive(false);
        }

        #endregion
    }

    /// <summary>
    /// 데미지 팝업 텍스트
    /// 자율 추가: 데미지 피드백은 액션 게임에서 필수적인 요소
    /// </summary>
    public class DamagePopup : MonoBehaviour
    {
        [SerializeField] private TextMeshPro damageText;
        [SerializeField] private float floatSpeed = 2f;
        [SerializeField] private float fadeSpeed = 1f;
        [SerializeField] private float lifetime = 1f;

        private Color textColor;
        private float timer;

        public void Setup(float damage, bool isCrit)
        {
            if (damageText == null)
                damageText = GetComponent<TextMeshPro>();

            damageText.text = Mathf.CeilToInt(damage).ToString();

            if (isCrit)
            {
                damageText.text += "!";
                damageText.fontSize = 8f;
                textColor = Color.yellow;
            }
            else
            {
                damageText.fontSize = 5f;
                textColor = Color.white;
            }

            damageText.color = textColor;
            timer = lifetime;

            // 약간의 랜덤 오프셋
            transform.position += (Vector3)(UnityEngine.Random.insideUnitCircle * 0.3f);
        }

        private void Update()
        {
            transform.position += Vector3.up * floatSpeed * Time.deltaTime;

            timer -= Time.deltaTime;
            float alpha = Mathf.Clamp01(timer / lifetime);
            damageText.color = new Color(textColor.r, textColor.g, textColor.b, alpha);

            if (timer <= 0)
                Destroy(gameObject);
        }
    }
}
