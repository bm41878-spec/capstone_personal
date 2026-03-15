using UnityEngine;

namespace DimensionRift.Utils
{
    /// <summary>
    /// 한 방향 플랫폼 (위에서만 착지 가능, S키로 아래로 통과)
    /// Platform 레이어에 배치하여 사용
    ///
    /// 자율 추가: 2D 플랫포머의 핵심 메카닉으로 PlatformEffector2D 활용
    /// Unity의 PlatformEffector2D를 사용하면 자동으로 한 방향 플랫폼 구현
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(PlatformEffector2D))]
    public class OneWayPlatform : MonoBehaviour
    {
        private PlatformEffector2D effector;

        private void Awake()
        {
            effector = GetComponent<PlatformEffector2D>();
            effector.useOneWay = true;
            effector.surfaceArc = 170f; // 약간의 여유

            BoxCollider2D col = GetComponent<BoxCollider2D>();
            col.usedByEffector = true;
        }
    }
}
