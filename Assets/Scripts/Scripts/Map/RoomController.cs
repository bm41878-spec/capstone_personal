using UnityEngine;
using System.Collections.Generic;
using DimensionRift.Utils;
using DimensionRift.Enemies;

namespace DimensionRift.Map
{
    /// <summary>
    /// 개별 룸 컨트롤러
    /// 룸 프리팹에 붙여서 사용
    /// 몬스터 스폰 포인트, 클리어 조건 관리
    /// </summary>
    public class RoomController : MonoBehaviour
    {
        [Header("룸 설정")]
        [SerializeField] private RoomType roomType;
        [SerializeField] private Transform[] enemySpawnPoints;
        [SerializeField] private Transform playerSpawnPoint;
        [SerializeField] private Transform[] doorPositions;

        [Header("몬스터 프리팹")]
        [SerializeField] private GameObject slimePrefab;
        [SerializeField] private GameObject spearGoblinPrefab;
        [SerializeField] private GameObject archerGoblinPrefab;

        [Header("상태")]
        private List<EnemyBase> aliveEnemies = new List<EnemyBase>();
        private bool isCleared = false;
        private bool isActivated = false;

        public bool IsCleared => isCleared;
        public Transform PlayerSpawnPoint => playerSpawnPoint;

        private void OnEnable()
        {
            if (!isActivated && roomType == RoomType.Normal || roomType == RoomType.Elite)
            {
                ActivateRoom();
            }
        }

        public void ActivateRoom()
        {
            if (isActivated) return;
            isActivated = true;

            if (roomType == RoomType.Normal || roomType == RoomType.Elite)
            {
                SpawnEnemies();
            }
        }

        private void SpawnEnemies()
        {
            if (enemySpawnPoints == null || enemySpawnPoints.Length == 0) return;

            int enemyCount = roomType == RoomType.Elite ?
                Random.Range(3, 6) : Random.Range(2, 4);

            for (int i = 0; i < enemyCount && i < enemySpawnPoints.Length; i++)
            {
                GameObject enemyPrefab = ChooseRandomEnemy();
                if (enemyPrefab != null)
                {
                    GameObject enemy = Instantiate(enemyPrefab,
                        enemySpawnPoints[i].position, Quaternion.identity, transform);
                    EnemyBase enemyBase = enemy.GetComponent<EnemyBase>();
                    if (enemyBase != null)
                    {
                        aliveEnemies.Add(enemyBase);
                    }
                }
            }
        }

        private GameObject ChooseRandomEnemy()
        {
            float rand = Random.value;
            if (rand < 0.4f) return slimePrefab;
            if (rand < 0.7f) return spearGoblinPrefab;
            return archerGoblinPrefab;
        }

        private void Update()
        {
            if (isCleared || !isActivated) return;

            if (roomType == RoomType.Normal || roomType == RoomType.Elite)
            {
                // 죽은 적 제거
                aliveEnemies.RemoveAll(e => e == null || e.IsDead);

                // 모든 적 처치 시 클리어
                if (aliveEnemies.Count == 0)
                {
                    ClearRoom();
                }
            }
        }

        private void ClearRoom()
        {
            isCleared = true;

            // 문 열기
            RoomTransition[] transitions = GetComponentsInChildren<RoomTransition>();
            foreach (var t in transitions)
            {
                t.EnableTransition();
            }

            // 맵 제너레이터에 알림
            MapGenerator gen = FindFirstObjectByType<MapGenerator>();
            if (gen != null)
                gen.ClearCurrentRoom();
        }
    }
}
