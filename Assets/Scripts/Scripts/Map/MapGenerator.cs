using UnityEngine;
using System.Collections.Generic;
using DimensionRift.Utils;

namespace DimensionRift.Map
{
    /// <summary>
    /// 룸 데이터 클래스
    /// </summary>
    [System.Serializable]
    public class RoomData
    {
        public RoomType roomType;
        public Vector2Int gridPosition;     // 그리드 상 위치
        public List<Direction> connections; // 연결된 방향
        public bool isCleared;
        public bool isRevealed;
        public GameObject roomInstance;     // 씬에 생성된 룸 오브젝트

        public RoomData(RoomType type, Vector2Int pos)
        {
            roomType = type;
            gridPosition = pos;
            connections = new List<Direction>();
            isCleared = false;
            isRevealed = false;
        }
    }

    /// <summary>
    /// 던그리드 스타일 맵 생성기
    ///
    /// 구조: 수직 기반 맵 (아래에서 위로 진행)
    /// - 시작 방 (맨 아래)
    /// - 중간 층: 일반/엘리트/상점/보물/휴식 방이 랜덤 배치
    /// - 보스 방 (맨 위)
    ///
    /// 각 층에 1~3개의 방이 배치되고, 위아래 층 간에 경로가 연결됩니다.
    /// 던그리드처럼 플레이어가 좌/우/위 문을 통해 다음 방으로 이동합니다.
    /// </summary>
    public class MapGenerator : MonoBehaviour
    {
        [Header("맵 설정")]
        [SerializeField] private int totalFloors = 6;       // 총 층 수
        [SerializeField] private int maxRoomsPerFloor = 3;  // 층당 최대 방 수
        [SerializeField] private float roomWidth = GameConstants.ROOM_WIDTH;
        [SerializeField] private float roomHeight = GameConstants.ROOM_HEIGHT;

        [Header("룸 프리팹")]
        [SerializeField] private GameObject startRoomPrefab;
        [SerializeField] private GameObject[] normalRoomPrefabs;
        [SerializeField] private GameObject eliteRoomPrefab;
        [SerializeField] private GameObject treasureRoomPrefab;
        [SerializeField] private GameObject shopRoomPrefab;
        [SerializeField] private GameObject bossRoomPrefab;
        [SerializeField] private GameObject restRoomPrefab;

        [Header("연결")]
        [SerializeField] private GameObject doorPrefab;
        [SerializeField] private GameObject transitionTriggerPrefab;

        // 맵 데이터
        private Dictionary<Vector2Int, RoomData> roomMap = new Dictionary<Vector2Int, RoomData>();
        private List<List<RoomData>> floors = new List<List<RoomData>>();
        private RoomData currentRoom;

        public RoomData CurrentRoom => currentRoom;
        public Dictionary<Vector2Int, RoomData> RoomMap => roomMap;

        /// <summary>
        /// 맵 생성
        /// </summary>
        public void GenerateMap(int stageNumber)
        {
            ClearMap();

            // 층별 방 생성
            for (int floor = 0; floor < totalFloors; floor++)
            {
                List<RoomData> floorRooms = new List<RoomData>();

                if (floor == 0)
                {
                    // 시작 층: 1개 방
                    RoomData startRoom = new RoomData(RoomType.Start, new Vector2Int(1, 0));
                    floorRooms.Add(startRoom);
                    roomMap[startRoom.gridPosition] = startRoom;
                }
                else if (floor == totalFloors - 1)
                {
                    // 보스 층: 1개 방
                    RoomData bossRoom = new RoomData(RoomType.Boss, new Vector2Int(1, floor));
                    floorRooms.Add(bossRoom);
                    roomMap[bossRoom.gridPosition] = bossRoom;
                }
                else
                {
                    // 중간 층: 1~3개 방 랜덤
                    int roomCount = Random.Range(1, maxRoomsPerFloor + 1);
                    List<int> positions = GetRandomPositions(roomCount, maxRoomsPerFloor);

                    foreach (int pos in positions)
                    {
                        RoomType type = GetRandomRoomType(floor, stageNumber);
                        RoomData room = new RoomData(type, new Vector2Int(pos, floor));
                        floorRooms.Add(room);
                        roomMap[room.gridPosition] = room;
                    }
                }

                floors.Add(floorRooms);
            }

            // 층 간 연결 생성
            GenerateConnections();

            // 룸 오브젝트 생성
            InstantiateRooms();

            // 시작 방 설정
            currentRoom = floors[0][0];
            currentRoom.isRevealed = true;
            ActivateRoom(currentRoom);
        }

        /// <summary>
        /// 랜덤 룸 타입 결정
        /// </summary>
        private RoomType GetRandomRoomType(int floor, int stageNumber)
        {
            float rand = Random.value;

            // 층에 따라 다른 확률 배분
            if (floor == totalFloors / 2)
            {
                // 중간 층: 상점 확률 높음
                if (rand < 0.3f) return RoomType.Shop;
                if (rand < 0.5f) return RoomType.Rest;
            }

            if (rand < 0.5f) return RoomType.Normal;
            if (rand < 0.7f) return RoomType.Normal;
            if (rand < 0.8f) return RoomType.Elite;
            if (rand < 0.9f) return RoomType.Treasure;
            return RoomType.Normal;
        }

        /// <summary>
        /// 층 간 연결 생성 (모든 방에 최소 1개 경로 보장)
        /// </summary>
        private void GenerateConnections()
        {
            for (int f = 0; f < floors.Count - 1; f++)
            {
                List<RoomData> currentFloor = floors[f];
                List<RoomData> nextFloor = floors[f + 1];

                // 모든 현재 층 방이 최소 1개 위층 방과 연결
                foreach (var room in currentFloor)
                {
                    RoomData target = nextFloor[Random.Range(0, nextFloor.Count)];
                    ConnectRooms(room, target);
                }

                // 모든 다음 층 방이 최소 1개 아래층 방과 연결
                foreach (var room in nextFloor)
                {
                    bool hasConnection = false;
                    foreach (var belowRoom in currentFloor)
                    {
                        if (AreConnected(belowRoom, room))
                        {
                            hasConnection = true;
                            break;
                        }
                    }
                    if (!hasConnection)
                    {
                        RoomData source = currentFloor[Random.Range(0, currentFloor.Count)];
                        ConnectRooms(source, room);
                    }
                }
            }
        }

        private void ConnectRooms(RoomData lower, RoomData upper)
        {
            if (!lower.connections.Contains(Direction.Up))
                lower.connections.Add(Direction.Up);
            if (!upper.connections.Contains(Direction.Down))
                upper.connections.Add(Direction.Down);

            // 좌우 연결
            if (lower.gridPosition.x < upper.gridPosition.x)
            {
                if (!lower.connections.Contains(Direction.Right))
                    lower.connections.Add(Direction.Right);
            }
            else if (lower.gridPosition.x > upper.gridPosition.x)
            {
                if (!lower.connections.Contains(Direction.Left))
                    lower.connections.Add(Direction.Left);
            }
        }

        private bool AreConnected(RoomData a, RoomData b)
        {
            return a.connections.Contains(Direction.Up) && b.connections.Contains(Direction.Down)
                && Mathf.Abs(a.gridPosition.x - b.gridPosition.x) <= 1;
        }

        /// <summary>
        /// 룸 프리팹 인스턴스화
        /// </summary>
        private void InstantiateRooms()
        {
            foreach (var kvp in roomMap)
            {
                RoomData data = kvp.Value;
                Vector3 worldPos = GridToWorld(data.gridPosition);

                GameObject prefab = GetRoomPrefab(data.roomType);
                if (prefab != null)
                {
                    data.roomInstance = Instantiate(prefab, worldPos, Quaternion.identity, transform);
                    data.roomInstance.name = $"Room_{data.gridPosition.x}_{data.gridPosition.y}_{data.roomType}";

                    // 문/이동 트리거 생성
                    SetupRoomDoors(data);

                    // 초기에는 비활성화 (현재 방만 활성)
                    data.roomInstance.SetActive(false);
                }
            }
        }

        private GameObject GetRoomPrefab(RoomType type)
        {
            return type switch
            {
                RoomType.Start => startRoomPrefab,
                RoomType.Normal => normalRoomPrefabs != null && normalRoomPrefabs.Length > 0 ?
                    normalRoomPrefabs[Random.Range(0, normalRoomPrefabs.Length)] : null,
                RoomType.Elite => eliteRoomPrefab,
                RoomType.Treasure => treasureRoomPrefab,
                RoomType.Shop => shopRoomPrefab,
                RoomType.Boss => bossRoomPrefab,
                RoomType.Rest => restRoomPrefab,
                _ => null
            };
        }

        private void SetupRoomDoors(RoomData data)
        {
            if (data.roomInstance == null) return;

            foreach (var dir in data.connections)
            {
                if (transitionTriggerPrefab != null)
                {
                    Vector3 doorOffset = dir switch
                    {
                        Direction.Up => new Vector3(0, roomHeight / 2, 0),
                        Direction.Down => new Vector3(0, -roomHeight / 2, 0),
                        Direction.Left => new Vector3(-roomWidth / 2, 0, 0),
                        Direction.Right => new Vector3(roomWidth / 2, 0, 0),
                        _ => Vector3.zero
                    };

                    Vector3 doorPos = data.roomInstance.transform.position + doorOffset;
                    GameObject door = Instantiate(transitionTriggerPrefab, doorPos,
                        Quaternion.identity, data.roomInstance.transform);

                    RoomTransition transition = door.GetComponent<RoomTransition>();
                    if (transition != null)
                    {
                        transition.Setup(data.gridPosition, dir);
                    }
                }
            }
        }

        /// <summary>
        /// 방 이동
        /// </summary>
        public void MoveToRoom(Vector2Int targetGrid)
        {
            if (!roomMap.ContainsKey(targetGrid)) return;

            DeactivateRoom(currentRoom);

            currentRoom = roomMap[targetGrid];
            currentRoom.isRevealed = true;
            ActivateRoom(currentRoom);

            GameEvents.RoomEntered(currentRoom.roomType);
        }

        private void ActivateRoom(RoomData room)
        {
            if (room.roomInstance != null)
                room.roomInstance.SetActive(true);
        }

        private void DeactivateRoom(RoomData room)
        {
            if (room.roomInstance != null)
                room.roomInstance.SetActive(false);
        }

        /// <summary>
        /// 현재 방 클리어 처리
        /// </summary>
        public void ClearCurrentRoom()
        {
            if (currentRoom != null)
            {
                currentRoom.isCleared = true;
                // 문 열기 등의 추가 로직
            }
        }

        private Vector3 GridToWorld(Vector2Int grid)
        {
            return new Vector3(grid.x * roomWidth, grid.y * roomHeight, 0);
        }

        private List<int> GetRandomPositions(int count, int max)
        {
            List<int> available = new List<int>();
            for (int i = 0; i < max; i++) available.Add(i);

            List<int> result = new List<int>();
            for (int i = 0; i < count && available.Count > 0; i++)
            {
                int idx = Random.Range(0, available.Count);
                result.Add(available[idx]);
                available.RemoveAt(idx);
            }
            return result;
        }

        public void ClearMap()
        {
            foreach (var kvp in roomMap)
            {
                if (kvp.Value.roomInstance != null)
                    Destroy(kvp.Value.roomInstance);
            }
            roomMap.Clear();
            floors.Clear();
        }
    }

    /// <summary>
    /// 방 전환 트리거
    /// 플레이어가 접촉하면 다음 방으로 이동
    /// </summary>
    public class RoomTransition : MonoBehaviour
    {
        private Vector2Int sourceGrid;
        private Direction direction;
        private bool canTransition = false;

        public void Setup(Vector2Int source, Direction dir)
        {
            sourceGrid = source;
            direction = dir;
        }

        /// <summary>
        /// 방이 클리어된 후에만 전환 가능하도록 설정
        /// </summary>
        public void EnableTransition()
        {
            canTransition = true;
            // 문 열림 시각 효과
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            // 시작방이나 클리어된 방은 바로 이동 가능
            // 전투방은 클리어 후 이동 가능

            Vector2Int targetGrid = direction switch
            {
                Direction.Up => sourceGrid + Vector2Int.up,
                Direction.Down => sourceGrid + Vector2Int.down,
                Direction.Left => sourceGrid + Vector2Int.left,
                Direction.Right => sourceGrid + Vector2Int.right,
                _ => sourceGrid
            };

            MapGenerator generator = FindFirstObjectByType<MapGenerator>();
            if (generator != null)
            {
                generator.MoveToRoom(targetGrid);

                // 플레이어 위치를 새 방의 입구로 이동
                Vector3 newPos = other.transform.position;
                newPos.y = direction == Direction.Up ?
                    generator.CurrentRoom.roomInstance.transform.position.y - 4f :
                    generator.CurrentRoom.roomInstance.transform.position.y + 4f;
                other.transform.position = newPos;
            }
        }
    }
}
