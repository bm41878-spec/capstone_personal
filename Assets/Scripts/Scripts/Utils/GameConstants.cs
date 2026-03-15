using UnityEngine;

namespace DimensionRift.Utils
{
    /// <summary>
    /// 게임 전체에서 사용되는 상수값 정의
    /// 수치 조정이 필요할 때 이 파일만 수정하면 됩니다.
    /// </summary>
    public static class GameConstants
    {
        // === 플레이어 기본 스탯 ===
        public const float BASE_HEALTH = 100f;
        public const float BASE_MOVE_SPEED = 5f;
        public const float BASE_JUMP_FORCE = 12f;
        public const float BASE_DEFENSE = 0f;
        public const float BASE_CRIT_CHANCE = 0.05f; // 5%
        public const float BASE_CRIT_MULTIPLIER = 1.5f;
        public const float BASE_LIFESTEAL = 0f;

        // === 대쉬 ===
        public const float DASH_SPEED = 15f;
        public const float DASH_DURATION = 0.2f;
        public const float DASH_COOLDOWN = 2f;

        // === 점프 ===
        public const int MAX_JUMP_COUNT = 2; // 더블 점프
        public const float PLATFORM_DROP_DURATION = 0.3f;

        // === 무적 시간 ===
        public const float INVINCIBILITY_DURATION = 1f;

        // === 석궁 (Crossbow) ===
        public const float CROSSBOW_DAMAGE = 15f;
        public const float CROSSBOW_ATTACK_SPEED = 1f; // 1초에 1번
        public const float CROSSBOW_PROJECTILE_SPEED = 20f;
        public const float CROSSBOW_HEADSHOT_MULTIPLIER = 1.2f;
        public const float CROSSBOW_SKILL_COOLDOWN = 10f;
        public const int CROSSBOW_SKILL_HIT_COUNT = 5;
        public const float CROSSBOW_SKILL_RADIUS = 3f;

        // === 카타나 (Katana) ===
        public const float KATANA_DAMAGE = 25f;
        public const float KATANA_ATTACK_SPEED = 0.7f;
        public const float KATANA_RANGE = 2f;
        public const float KATANA_CRIT_CHANCE = 0.05f;
        public const float KATANA_SKILL_COOLDOWN = 5f;
        public const float KATANA_SKILL_STUN_DURATION = 1f;
        public const float KATANA_SKILL_RANGE = 5f;

        // === 주문서 (Spellbook) ===
        public const float SPELLBOOK_DAMAGE = 8f;
        public const float SPELLBOOK_ATTACK_SPEED = 1f;
        public const int SPELLBOOK_FIREBALL_COUNT = 3;
        public const float SPELLBOOK_FIREBALL_SPEED_RATIO = 1.5f;
        public const float SPELLBOOK_SKILL_COOLDOWN = 30f;
        public const float SPELLBOOK_SKILL_DURATION = 15f;
        public const float SPELLBOOK_DOT_DAMAGE = 3f;
        public const float SPELLBOOK_DOT_DURATION = 3f;
        public const float SPELLBOOK_DOT_TICK_RATE = 0.5f;

        // === 슬라임 ===
        public const float SLIME_HEALTH = 20f;
        public const float SLIME_DAMAGE = 3f;
        public const float SLIME_MOVE_SPEED = 2f;
        public const float SLIME_SPECIAL_CHANCE = 0.3f;
        public const float SLIME_CHARGE_DELAY = 0.8f;
        public const float SLIME_CHARGE_DAMAGE_MULT = 3f;
        public const float SLIME_DETECTION_RANGE = 5f;
        public const int SLIME_GOLD_MIN = 1;
        public const int SLIME_GOLD_MAX = 3;
        public const float SLIME_MUCUS_DROP_CHANCE = 0.2f;

        // === 창 고블린 ===
        public const float SPEAR_GOBLIN_HEALTH = 50f;
        public const float SPEAR_GOBLIN_DAMAGE = 10f;
        public const float SPEAR_GOBLIN_ATTACK_SPEED = 0.8f;
        public const float SPEAR_GOBLIN_MOVE_SPEED = 2.5f;
        public const float SPEAR_GOBLIN_ATTACK_RANGE = 2f;
        public const int SPEAR_GOBLIN_GOLD_MIN = 2;
        public const int SPEAR_GOBLIN_GOLD_MAX = 4;
        public const float SPEAR_GOBLIN_GEM_DROP_CHANCE = 0.05f;

        // === 궁수 고블린 ===
        public const float ARCHER_GOBLIN_HEALTH = 35f;
        public const float ARCHER_GOBLIN_DAMAGE = 5f;
        public const float ARCHER_GOBLIN_ATTACK_SPEED = 2f;
        public const float ARCHER_GOBLIN_RANGE = 10f;
        public const float ARCHER_GOBLIN_ARROW_SPEED = 8f;
        public const int ARCHER_GOBLIN_GOLD_MIN = 2;
        public const int ARCHER_GOBLIN_GOLD_MAX = 3;
        public const float ARCHER_GOBLIN_ARROW_DROP_CHANCE = 0.1f;

        // === 보스: 골렘 킹 ===
        public const float GOLEM_KING_HEALTH = 500f;
        public const float GOLEM_KING_DAMAGE = 15f;
        public const float GOLEM_KING_MOVE_SPEED = 2f;
        public const float GOLEM_KING_PHASE2_THRESHOLD = 0.6f; // 체력 60%
        public const float GOLEM_KING_PHASE3_THRESHOLD = 0.3f; // 체력 30%

        // === 맵 생성 ===
        public const int MAP_ROOM_MIN_COUNT = 6;
        public const int MAP_ROOM_MAX_COUNT = 10;
        public const float ROOM_WIDTH = 20f;
        public const float ROOM_HEIGHT = 12f;

        // === 난이도 스케일링 ===
        public const float STAGE_HEALTH_MULTIPLIER = 1.15f; // 스테이지당 몬스터 체력 15% 증가
        public const float STAGE_DAMAGE_MULTIPLIER = 1.1f;  // 스테이지당 몬스터 공격력 10% 증가
        public const float STAGE_GOLD_MULTIPLIER = 1.1f;    // 스테이지당 골드 보상 10% 증가

        // === UI 레이어 ===
        public const string SCENE_MAIN_MENU = "MainMenuScene";
        public const string SCENE_HOME = "HomeScene";
        public const string SCENE_GAME = "GameScene";
    }

    /// <summary>
    /// 무기 타입 열거형
    /// </summary>
    public enum WeaponType
    {
        Crossbow,   // 석궁
        Katana,     // 카타나
        Spellbook   // 주문서
    }

    /// <summary>
    /// 몬스터 타입 열거형
    /// </summary>
    public enum EnemyType
    {
        Slime,          // 슬라임
        SpearGoblin,    // 창 고블린
        ArcherGoblin,   // 궁수 고블린
        GolemKing       // 보스: 골렘 킹
    }

    /// <summary>
    /// 아이템 타입 열거형
    /// </summary>
    public enum ItemType
    {
        Gold,           // 골드
        SlimeMucus,     // 슬라임 점액
        EnhanceGem,     // 강화보석
        Arrow,          // 화살
        HealthPotion,   // 체력 포션
        ReviveToken     // 부활권
    }

    /// <summary>
    /// 업그레이드 타입 열거형
    /// </summary>
    public enum UpgradeType
    {
        MoveSpeed,      // 이동속도
        AttackSpeed,    // 공격속도
        AttackPower,    // 공격력
        MaxHealth,      // 기본체력
        Defense,        // 방어력
        CritChance,     // 치명타 확률
        Lifesteal,      // 생명력 흡수
        GoldBonus,      // 골드 드랍량 증가
        ReviveOnce,     // 사망시 부활 1회
        UnlockWeapon    // 새 무기 잠금해제
    }

    /// <summary>
    /// 맵 룸 타입 열거형
    /// </summary>
    public enum RoomType
    {
        Start,      // 시작 방
        Normal,     // 일반 전투 방
        Elite,      // 엘리트 방 (강화 몬스터)
        Treasure,   // 보물 방
        Shop,       // 상점 방
        Boss,       // 보스 방
        Rest        // 휴식 방 (체력 회복)
    }

    /// <summary>
    /// 방향 열거형
    /// </summary>
    public enum Direction
    {
        Left,
        Right,
        Up,
        Down
    }
}
