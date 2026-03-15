using UnityEngine;
using DimensionRift.Player;
using DimensionRift.Utils;

namespace DimensionRift.Weapons
{
    /// <summary>
    /// 무기 기본 추상 클래스
    /// 모든 무기는 이 클래스를 상속받아 구현합니다.
    /// </summary>
    public abstract class WeaponBase : MonoBehaviour
    {
        [Header("무기 기본 정보")]
        [SerializeField] protected WeaponType weaponType;
        [SerializeField] protected float baseDamage;
        [SerializeField] protected float baseAttackSpeed;
        [SerializeField] protected float skillCooldown;

        protected PlayerStats playerStats;
        protected PlayerController playerController;
        protected bool isInitialized = false;

        // 프로퍼티
        public WeaponType Type => weaponType;
        public float BaseDamage => baseDamage;
        public float BaseAttackSpeed => baseAttackSpeed;
        public float SkillCooldown => skillCooldown;

        /// <summary>
        /// 무기 초기화
        /// </summary>
        public virtual void Initialize(PlayerStats stats, PlayerController controller)
        {
            playerStats = stats;
            playerController = controller;
            isInitialized = true;
        }

        /// <summary>
        /// 기본 공격
        /// </summary>
        public abstract void Attack(Vector2 targetPosition);

        /// <summary>
        /// 특수 스킬
        /// </summary>
        public abstract void SpecialSkill(Vector2 targetPosition);

        /// <summary>
        /// 데미지 계산 헬퍼
        /// </summary>
        protected float CalculateFinalDamage(bool isCrit, float bonusMultiplier = 1f)
        {
            return playerStats.CalculateDamage(baseDamage, isCrit, bonusMultiplier);
        }

        /// <summary>
        /// 바라보는 방향 가져오기
        /// </summary>
        protected Vector2 GetFacingDirection()
        {
            return playerController.FacingRight ? Vector2.right : Vector2.left;
        }
    }
}
