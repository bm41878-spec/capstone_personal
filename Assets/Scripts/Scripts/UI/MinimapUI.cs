using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using DimensionRift.Map;
using DimensionRift.Utils;

namespace DimensionRift.UI
{
    /// <summary>
    /// 미니맵 UI
    /// 던그리드 스타일의 방 구조를 표시
    /// 자율 추가: 맵 탐색에 필수적인 UI 요소
    /// </summary>
    public class MinimapUI : MonoBehaviour
    {
        [Header("설정")]
        [SerializeField] private RectTransform minimapContainer;
        [SerializeField] private GameObject roomIconPrefab;
        [SerializeField] private float roomIconSize = 20f;
        [SerializeField] private float roomSpacing = 5f;

        [Header("룸 타입별 색상")]
        [SerializeField] private Color startColor = Color.green;
        [SerializeField] private Color normalColor = Color.gray;
        [SerializeField] private Color eliteColor = Color.yellow;
        [SerializeField] private Color treasureColor = new Color(1f, 0.84f, 0f);
        [SerializeField] private Color shopColor = Color.cyan;
        [SerializeField] private Color bossColor = Color.red;
        [SerializeField] private Color restColor = Color.green;
        [SerializeField] private Color currentColor = Color.white;
        [SerializeField] private Color hiddenColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);

        private Dictionary<Vector2Int, Image> roomIcons = new Dictionary<Vector2Int, Image>();
        private MapGenerator mapGenerator;

        private void OnEnable()
        {
            GameEvents.OnRoomEntered += OnRoomChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnRoomEntered -= OnRoomChanged;
        }

        /// <summary>
        /// 미니맵 생성
        /// </summary>
        public void GenerateMinimap(MapGenerator generator)
        {
            mapGenerator = generator;
            ClearMinimap();

            foreach (var kvp in generator.RoomMap)
            {
                Vector2Int grid = kvp.Key;
                RoomData data = kvp.Value;

                if (roomIconPrefab != null && minimapContainer != null)
                {
                    GameObject icon = Instantiate(roomIconPrefab, minimapContainer);
                    RectTransform rt = icon.GetComponent<RectTransform>();
                    rt.sizeDelta = new Vector2(roomIconSize, roomIconSize);
                    rt.anchoredPosition = new Vector2(
                        grid.x * (roomIconSize + roomSpacing),
                        grid.y * (roomIconSize + roomSpacing)
                    );

                    Image img = icon.GetComponent<Image>();
                    if (img != null)
                    {
                        img.color = data.isRevealed ? GetRoomColor(data.roomType) : hiddenColor;
                        roomIcons[grid] = img;
                    }
                }
            }

            UpdateCurrentRoom();
        }

        private void OnRoomChanged(RoomType type)
        {
            UpdateCurrentRoom();
        }

        private void UpdateCurrentRoom()
        {
            if (mapGenerator == null) return;

            foreach (var kvp in roomIcons)
            {
                RoomData data = mapGenerator.RoomMap.ContainsKey(kvp.Key) ?
                    mapGenerator.RoomMap[kvp.Key] : null;

                if (data != null)
                {
                    if (data == mapGenerator.CurrentRoom)
                        kvp.Value.color = currentColor;
                    else if (data.isRevealed)
                        kvp.Value.color = GetRoomColor(data.roomType);
                    else
                        kvp.Value.color = hiddenColor;
                }
            }
        }

        private Color GetRoomColor(RoomType type)
        {
            return type switch
            {
                RoomType.Start => startColor,
                RoomType.Normal => normalColor,
                RoomType.Elite => eliteColor,
                RoomType.Treasure => treasureColor,
                RoomType.Shop => shopColor,
                RoomType.Boss => bossColor,
                RoomType.Rest => restColor,
                _ => normalColor
            };
        }

        private void ClearMinimap()
        {
            foreach (var kvp in roomIcons)
            {
                if (kvp.Value != null)
                    Destroy(kvp.Value.gameObject);
            }
            roomIcons.Clear();
        }
    }
}
