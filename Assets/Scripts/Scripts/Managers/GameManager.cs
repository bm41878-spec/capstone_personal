using UnityEngine;
using UnityEngine.SceneManagement;
using DimensionRift.Utils;
using DimensionRift.Map;

namespace DimensionRift.Managers
{
    /// <summary>
    /// 게임 매니저 - 전체 게임 상태 관리
    /// </summary>
    public class GameManager : Singleton<GameManager>
    {
        [Header("게임 상태")]
        [SerializeField] private int currentStage = 1;
        [SerializeField] private int runGold = 0;
        [SerializeField] private bool isPaused = false;
        [SerializeField] private bool isGameOver = false;

        [Header("선택된 무기")]
        [SerializeField] private WeaponType selectedWeapon = WeaponType.Crossbow;

        public int CurrentStage => currentStage;
        public int RunGold => runGold;
        public bool IsPaused => isPaused;
        public bool IsGameOver => isGameOver;
        public WeaponType SelectedWeapon => selectedWeapon;

        protected override void Awake()
        {
            base.Awake();
            SaveSystem.Load();
        }

        private void OnEnable()
        {
            GameEvents.OnPlayerDeath += HandlePlayerDeath;
            GameEvents.OnBossDefeated += HandleBossDefeated;
            GameEvents.OnItemPickedUp += HandleItemPickup;
        }

        private void OnDisable()
        {
            GameEvents.OnPlayerDeath -= HandlePlayerDeath;
            GameEvents.OnBossDefeated -= HandleBossDefeated;
            GameEvents.OnItemPickedUp -= HandleItemPickup;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        #region Scene Management

        public void LoadMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(GameConstants.SCENE_MAIN_MENU);
        }

        public void LoadHome()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(GameConstants.SCENE_HOME);
        }

        public void StartGame(WeaponType weapon)
        {
            selectedWeapon = weapon;
            currentStage = 1;
            runGold = 0;
            isGameOver = false;

            SaveSystem.Data.totalRuns++;
            SaveSystem.Save();

            SceneManager.LoadScene(GameConstants.SCENE_GAME);
        }

        #endregion

        #region Game Flow

        public void TogglePause()
        {
            isPaused = !isPaused;
            Time.timeScale = isPaused ? 0f : 1f;

            if (isPaused)
                GameEvents.GamePaused();
            else
                GameEvents.GameResumed();
        }

        private void HandlePlayerDeath()
        {
            isGameOver = true;

            // 런 중 획득한 골드 저장
            SaveSystem.AddGold(runGold);
            SaveSystem.Data.totalRuns++;
            if (currentStage > SaveSystem.Data.highestStage)
                SaveSystem.Data.highestStage = currentStage;
            SaveSystem.Save();

            GameEvents.GameOver();
        }

        private void HandleBossDefeated()
        {
            SaveSystem.Data.bossesDefeated++;

            // 다음 스테이지로 진행
            currentStage++;
            GameEvents.StageChanged(currentStage);

            // 맵 재생성
            MapGenerator generator = FindFirstObjectByType<MapGenerator>();
            if (generator != null)
            {
                generator.GenerateMap(currentStage);
            }
        }

        private void HandleItemPickup(ItemType type, int amount)
        {
            if (type == ItemType.Gold)
            {
                runGold += amount;
            }
        }

        #endregion

        #region Weapon Selection

        public void SelectWeapon(WeaponType type)
        {
            selectedWeapon = type;
        }

        #endregion

        public void QuitGame()
        {
            SaveSystem.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
