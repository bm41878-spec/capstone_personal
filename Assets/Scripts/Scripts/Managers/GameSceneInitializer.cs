using UnityEngine;
using DimensionRift.Utils;
using DimensionRift.Managers;
using DimensionRift.Player;
using DimensionRift.Map;

namespace DimensionRift.Managers
{
    /// <summary>
    /// 게임 씬 초기화
    /// GameScene 로드 시 플레이어, 맵, 무기를 세팅합니다.
    /// </summary>
    public class GameSceneInitializer : MonoBehaviour
    {
        [Header("참조")]
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private MapGenerator mapGenerator;
        [SerializeField] private Transform playerSpawnPoint;

        private void Start()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            // 1. 플레이어 생성
            GameObject player = null;
            if (playerPrefab != null)
            {
                Vector3 spawnPos = playerSpawnPoint != null ?
                    playerSpawnPoint.position : Vector3.zero;
                player = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
            }
            else
            {
                player = GameObject.FindGameObjectWithTag("Player");
            }

            // 2. 무기 설정
            if (player != null)
            {
                PlayerCombat combat = player.GetComponent<PlayerCombat>();
                if (combat != null && GameManager.Instance != null)
                {
                    combat.SetWeapon(GameManager.Instance.SelectedWeapon);
                }
            }

            // 3. 맵 생성
            if (mapGenerator != null)
            {
                int stage = GameManager.Instance != null ? GameManager.Instance.CurrentStage : 1;
                mapGenerator.GenerateMap(stage);
            }

            // 4. BGM
            AudioManager.Instance?.PlayGameBGM();

            // 5. 골드 초기 UI 업데이트
            GameEvents.GoldChanged(0);
        }
    }
}
