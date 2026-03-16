using UnityEngine;
using DimensionRift.Utils;
using DimensionRift.Weapons;
using DimensionRift.Managers;

namespace DimensionRift.Player
{
    /// <summary>
    /// 플레이어 전투 시스템
    /// 마우스 클릭으로 기본 공격, 우클릭으로 특수스킬
    /// </summary>
    public class PlayerCombat : MonoBehaviour
    {
        [Header("컴포넌트 참조")]
        private PlayerStats stats;
        private PlayerController controller;

        [Header("현재 무기")]
        [SerializeField] private WeaponType currentWeaponType;
        private WeaponBase currentWeapon;

        [Header("무기 프리팹")]
        [SerializeField] private GameObject crossbowPrefab;
        [SerializeField] private GameObject katanaPrefab;
        [SerializeField] private GameObject spellbookPrefab;

        [Header("무기 장착 위치")]
        [SerializeField] private Transform weaponHolder;

        // 공격 타이머
        private float attackTimer = 0f;
        private float skillCooldownTimer = 0f;

        public WeaponType CurrentWeaponType => currentWeaponType;
        public float SkillCooldownTimer => skillCooldownTimer;

        [Header("시작 시 자동 장착")]
        [SerializeField] private bool autoEquipOnStart = true;

        private void Awake()
        {
            stats = GetComponent<PlayerStats>();
            controller = GetComponent<PlayerController>();
        }

        private void Start()
        {
            // GameManager가 있으면 선택된 무기 사용, 없으면 Inspector에서 설정된 무기 사용
            if (autoEquipOnStart)
            {
                if (GameManager.Instance != null)
                {
                    SetWeapon(GameManager.Instance.SelectedWeapon);
                }
                else
                {
                    // GameManager 없이 테스트할 때 Inspector의 currentWeaponType 값 사용
                    SetWeapon(currentWeaponType);
                }
            }
        }

        private void Update()
        {
            if (stats.IsDead) return;

            UpdateTimers();
            HandleAttackInput();
            HandleSkillInput();
        }

        /// <summary>
        /// 무기 설정 (게임 시작 시 선택된 무기로 호출)
        /// </summary>
        public void SetWeapon(WeaponType type)
        {
            currentWeaponType = type;

            // 기존 무기 제거
            if (currentWeapon != null)
                Destroy(currentWeapon.gameObject);

            // 새 무기 생성
            GameObject prefab = type switch
            {
                WeaponType.Crossbow => crossbowPrefab,
                WeaponType.Katana => katanaPrefab,
                WeaponType.Spellbook => spellbookPrefab,
                _ => crossbowPrefab
            };

            if (prefab != null)
            {
                GameObject weaponObj = Instantiate(prefab, weaponHolder);
                currentWeapon = weaponObj.GetComponent<WeaponBase>();
                currentWeapon.Initialize(stats, controller);
            }
        }

        private void UpdateTimers()
        {
            if (attackTimer > 0f)
                attackTimer -= Time.deltaTime;

            if (skillCooldownTimer > 0f)
            {
                skillCooldownTimer -= Time.deltaTime;
                float totalCooldown = currentWeapon != null ? currentWeapon.SkillCooldown : 1f;
                GameEvents.SkillCooldownChanged(skillCooldownTimer, totalCooldown);
            }
        }

        private void HandleAttackInput()
        {
            if (Input.GetMouseButton(0) && attackTimer <= 0f && currentWeapon != null)
            {
                // 공격 속도 계산 (기본 속도 - 강화 보너스)
                float actualAttackSpeed = currentWeapon.BaseAttackSpeed * (1f - stats.AttackSpeed);
                actualAttackSpeed = Mathf.Max(0.1f, actualAttackSpeed); // 최소 0.1초

                currentWeapon.Attack(GetAimPosition());
                attackTimer = actualAttackSpeed;
            }
        }

        private void HandleSkillInput()
        {
            if (Input.GetMouseButtonDown(1) && skillCooldownTimer <= 0f && currentWeapon != null)
            {
                currentWeapon.SpecialSkill(GetAimPosition());
                skillCooldownTimer = currentWeapon.SkillCooldown;
            }
        }

        private Vector2 GetAimPosition()
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos.z = 0;
            return mouseWorldPos;
        }
    }
}