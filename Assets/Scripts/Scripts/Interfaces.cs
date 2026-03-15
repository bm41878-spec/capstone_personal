using UnityEngine;

namespace DimensionRift
{
    /// <summary>
    /// 데미지를 받을 수 있는 객체 인터페이스
    /// </summary>
    public interface IDamageable
    {
        void TakeDamage(float damage, bool isCrit = false);
        float CurrentHealth { get; }
        float MaxHealth { get; }
        bool IsDead { get; }
    }

    /// <summary>
    /// 기절 가능한 객체 인터페이스
    /// </summary>
    public interface IStunnable
    {
        void Stun(float duration);
        bool IsStunned { get; }
    }

    /// <summary>
    /// 넉백 가능한 객체 인터페이스
    /// 자율 추가: 카타나 공격에 약간의 넉백을 주면 액션감 향상
    /// </summary>
    public interface IKnockbackable
    {
        void ApplyKnockback(Vector2 direction, float force);
    }
}
