using UnityEngine;

namespace DimensionRift.Managers
{
    /// <summary>
    /// 카메라 컨트롤러
    /// Cinemachine 없이도 동작하는 기본 카메라 추적
    /// Cinemachine 사용 시 이 스크립트 대신 CinemachineVirtualCamera 사용
    ///
    /// 자율 추가: Cinemachine이 설치 안 되어 있을 경우의 대안
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("타겟")]
        [SerializeField] private Transform target;

        [Header("설정")]
        [SerializeField] private float smoothSpeed = 5f;
        [SerializeField] private Vector3 offset = new Vector3(0, 1, -10);

        [Header("카메라 바운더리")]
        [SerializeField] private bool useBounds = false;
        [SerializeField] private float minX = -50f;
        [SerializeField] private float maxX = 50f;
        [SerializeField] private float minY = -10f;
        [SerializeField] private float maxY = 50f;

        [Header("카메라 쉐이크")]
        private float shakeTimer = 0f;
        private float shakeIntensity = 0f;

        public static CameraController Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    target = player.transform;
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPosition = target.position + offset;

            // 부드러운 추적
            Vector3 smoothedPosition = Vector3.Lerp(
                transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

            // 바운더리 적용
            if (useBounds)
            {
                smoothedPosition.x = Mathf.Clamp(smoothedPosition.x, minX, maxX);
                smoothedPosition.y = Mathf.Clamp(smoothedPosition.y, minY, maxY);
            }

            // 카메라 쉐이크 적용
            if (shakeTimer > 0)
            {
                shakeTimer -= Time.deltaTime;
                Vector2 shakeOffset = Random.insideUnitCircle * shakeIntensity;
                smoothedPosition += (Vector3)shakeOffset;
            }

            transform.position = smoothedPosition;
        }

        /// <summary>
        /// 카메라 쉐이크 (보스 공격 등에 사용)
        /// </summary>
        public void Shake(float duration, float intensity)
        {
            shakeTimer = duration;
            shakeIntensity = intensity;
        }

        /// <summary>
        /// 타겟 변경 (방 이동 시 등)
        /// </summary>
        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        /// <summary>
        /// 바운더리 업데이트 (새 방 진입 시)
        /// </summary>
        public void SetBounds(float minX, float maxX, float minY, float maxY)
        {
            this.minX = minX;
            this.maxX = maxX;
            this.minY = minY;
            this.maxY = maxY;
            useBounds = true;
        }
    }
}
