using UnityEngine;
using System;
using System.Collections.Generic;
using DimensionRift.Utils;

namespace DimensionRift.Items
{
    /// <summary>
    /// 드랍 아이템 정의
    /// </summary>
    [Serializable]
    public class DropEntry
    {
        public ItemType itemType;
        [Range(0f, 1f)] public float dropChance = 1f;
        public int minAmount = 1;
        public int maxAmount = 1;
    }

    /// <summary>
    /// 드랍 테이블 ScriptableObject
    /// 몬스터별로 드랍 아이템 목록을 설정
    /// </summary>
    [CreateAssetMenu(fileName = "NewDropTable", menuName = "DimensionRift/Drop Table")]
    public class DropTable : ScriptableObject
    {
        [SerializeField] private List<DropEntry> drops = new List<DropEntry>();
        [SerializeField] private GameObject dropItemPrefab;

        /// <summary>
        /// 드랍 아이템 생성
        /// </summary>
        public void DropItems(Vector2 position)
        {
            foreach (var entry in drops)
            {
                if (UnityEngine.Random.value <= entry.dropChance)
                {
                    int amount = UnityEngine.Random.Range(entry.minAmount, entry.maxAmount + 1);

                    // 골드 보너스 적용
                    if (entry.itemType == ItemType.Gold)
                    {
                        float bonus = SaveSystem.Data.goldBonusLevel * 0.1f;
                        amount = Mathf.RoundToInt(amount * (1f + bonus));
                    }

                    SpawnDropItem(position, entry.itemType, amount);
                }
            }
        }

        private void SpawnDropItem(Vector2 position, ItemType type, int amount)
        {
            if (dropItemPrefab == null)
            {
                // 프리팹이 없으면 바로 획득 처리
                SaveSystem.AddItem(type, amount);
                return;
            }

            // 약간의 랜덤 위치에 아이템 생성
            Vector2 offset = UnityEngine.Random.insideUnitCircle * 0.5f;
            Vector2 spawnPos = position + offset + Vector2.up * 0.5f;

            GameObject obj = Instantiate(dropItemPrefab, spawnPos, Quaternion.identity);
            DroppedItem item = obj.GetComponent<DroppedItem>();
            if (item != null)
            {
                item.Setup(type, amount);
            }
        }
    }

    /// <summary>
    /// 바닥에 떨어진 아이템
    /// 플레이어가 접근하면 자동 획득
    /// </summary>
    public class DroppedItem : MonoBehaviour
    {
        [Header("아이템 정보")]
        [SerializeField] private ItemType itemType;
        [SerializeField] private int amount;
        [SerializeField] private float pickupRange = 1.5f;
        [SerializeField] private float magnetRange = 3f;
        [SerializeField] private float magnetSpeed = 8f;

        [Header("시각")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite goldSprite;
        [SerializeField] private Sprite gemSprite;
        [SerializeField] private Sprite arrowSprite;
        [SerializeField] private Sprite mucusSprite;
        [SerializeField] private Sprite potionSprite;

        private Transform playerTransform;
        private bool isCollected = false;
        private Rigidbody2D rb;

        // 드랍 후 바운스 효과
        private float bounceTimer = 0.5f;

        public void Setup(ItemType type, int amt)
        {
            itemType = type;
            amount = amt;
            UpdateVisual();
        }

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        private void Start()
        {
            playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;

            // 드랍 바운스 효과
            if (rb != null)
            {
                Vector2 randomForce = new Vector2(
                    UnityEngine.Random.Range(-2f, 2f),
                    UnityEngine.Random.Range(3f, 5f)
                );
                rb.AddForce(randomForce, ForceMode2D.Impulse);
            }
        }

        private void Update()
        {
            if (isCollected || playerTransform == null) return;

            bounceTimer -= Time.deltaTime;
            if (bounceTimer > 0) return;

            float dist = Vector2.Distance(transform.position, playerTransform.position);

            // 자석 효과: 일정 범위 내에 들어오면 끌려감
            if (dist <= magnetRange)
            {
                Vector2 dir = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
                transform.position += (Vector3)(dir * magnetSpeed * Time.deltaTime);
            }

            // 획득
            if (dist <= pickupRange)
            {
                Collect();
            }
        }

        private void Collect()
        {
            if (isCollected) return;
            isCollected = true;

            SaveSystem.AddItem(itemType, amount);

            // TODO: 획득 이펙트, 사운드

            Destroy(gameObject);
        }

        private void UpdateVisual()
        {
            if (spriteRenderer == null) return;

            Sprite sprite = itemType switch
            {
                ItemType.Gold => goldSprite,
                ItemType.EnhanceGem => gemSprite,
                ItemType.Arrow => arrowSprite,
                ItemType.SlimeMucus => mucusSprite,
                ItemType.HealthPotion => potionSprite,
                _ => null
            };

            if (sprite != null)
                spriteRenderer.sprite = sprite;

            // 타입별 색상 (스프라이트가 없을 때 대체)
            spriteRenderer.color = itemType switch
            {
                ItemType.Gold => Color.yellow,
                ItemType.EnhanceGem => Color.cyan,
                ItemType.Arrow => Color.white,
                ItemType.SlimeMucus => Color.green,
                ItemType.HealthPotion => Color.red,
                _ => Color.white
            };
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, pickupRange);
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, magnetRange);
        }
    }
}
