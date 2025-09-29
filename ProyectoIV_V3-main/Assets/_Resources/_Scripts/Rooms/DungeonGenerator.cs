using System.Collections.Generic;
using UnityEngine;
using Gaskellgames;

using Random = UnityEngine.Random;
using Range = UnityEngine.RangeAttribute;

[System.Serializable]
public class RoomPrefabData
{
    public GameObject prefab;
    public bool up;
    public bool down;
    public bool left;
    public bool right;
}


public class DungeonGenerator : MonoBehaviour
{
    [Header("Dungeon Settings")]
    public int numberOfRooms = 10;
    public float offsetX = 10f;
    public float offsetZ = 10f;
    public int maxDistanceFromOrigin = 10;
    [Range(0f, 1f)] public float ramificationChance = 0.2f;
    [Range(2, 4)] public int maxAdjacentAllowed = 2;
    public RoomPrefabData[] roomPrefabs;

    private Dictionary<Vector2Int, bool> roomPositions = new Dictionary<Vector2Int, bool>();
    private Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
    private List<GameObject> generatedRooms = new List<GameObject>();


    [Header("Dungeon Manager")]
    [SerializeField] private DungeonManager dungeonManager;

    private class RoomInfo
    {
        public Vector2Int pos;
        public DungeonRoom room;
        public bool isEnd;
    }

    void Start()
    {
        GenerateDungeon();
    }

    [Button]
    public void GenerateNewDungeon()
    {
        if (generatedRooms.Count > 0)
        {
            for (int i = 0; i < generatedRooms.Count; i++)
            {
                Destroy(generatedRooms[i]);
            }
            generatedRooms.Clear();
            roomPositions.Clear();
        }

        GenerateDungeon();
    }

    void GenerateDungeon()
    {
        Vector2Int currentPos = Vector2Int.zero;
        roomPositions.Add(currentPos, true);

        while (roomPositions.Count < numberOfRooms)
        {
            if (Random.value < ramificationChance)
            {
                List<Vector2Int> validCandidates = GetValidBranchCandidates();
                currentPos = validCandidates.Count > 0
                    ? validCandidates[Random.Range(0, validCandidates.Count)]
                    : GetRandomExistingPosition();
            }

            bool positionFound = TryFindValidPosition(currentPos, out Vector2Int newPos);

            if (positionFound)
            {
                roomPositions.Add(newPos, true);
                currentPos = newPos;
            }
            else
            {
                currentPos = GetRandomExistingPosition();
            }
        }

        InstantiateRooms();
    }

    List<Vector2Int> GetValidBranchCandidates()
    {
        List<Vector2Int> candidates = new List<Vector2Int>();
        foreach (Vector2Int pos in roomPositions.Keys)
        {
            if (CountNeighbors(pos) <= maxAdjacentAllowed)
                candidates.Add(pos);
        }
        return candidates;
    }

    bool TryFindValidPosition(Vector2Int currentPos, out Vector2Int newPos)
    {
        for (int i = 0; i < 20; i++)
        {
            Vector2Int direction = directions[Random.Range(0, directions.Length)];
            Vector2Int candidate = currentPos + direction;

            if (IsValidPosition(candidate))
            {
                newPos = candidate;
                return true;
            }
        }
        newPos = Vector2Int.zero;
        return false;
    }

    bool IsValidPosition(Vector2Int candidate)
    {
        if (Mathf.Abs(candidate.x) + Mathf.Abs(candidate.y) > maxDistanceFromOrigin) return false;
        if (roomPositions.ContainsKey(candidate)) return false;
        if (CountNeighbors(candidate) > maxAdjacentAllowed) return false;

        foreach (Vector2Int dir in directions)
        {
            Vector2Int neighbor = candidate + dir;
            if (roomPositions.ContainsKey(neighbor) && CountNeighbors(neighbor) >= maxAdjacentAllowed)
                return false;
        }

        return true;
    }

    void InstantiateRooms()
    {
        List<RoomInfo> roomInfos = new List<RoomInfo>();

        foreach (Vector2Int pos in roomPositions.Keys)
        {
            bool[] exits = GetRoomExits(pos);
            GameObject roomPrefab = FindMatchingPrefab(exits);

            if (roomPrefab != null)
            {
                Vector3 spawnPos = new Vector3(pos.x * offsetX, 0, pos.y * offsetZ);
                GameObject newRoom = Instantiate(roomPrefab, spawnPos, Quaternion.identity, transform);
                generatedRooms.Add(newRoom);

                DungeonRoom dungeonRoom = newRoom.GetComponent<DungeonRoom>();

                if (generatedRooms.Count == 1) dungeonManager.currentRoom = dungeonRoom;

                bool isEnd = false;
                int exitCount = 0;
                foreach (bool exit in exits)
                {
                    if (exit)
                        exitCount++;
                }
                if (exitCount == 1)
                {
                    isEnd = true;
                }

                roomInfos.Add(new RoomInfo() { pos = pos, room = dungeonRoom, isEnd = isEnd });
            }
        }

        List<RoomInfo> eligibleEndRooms = roomInfos.FindAll(r => r.isEnd && !IsAdjacentToStart(r.pos) && r.pos != Vector2Int.zero);
        if (eligibleEndRooms.Count < 2)
        {
            GenerateNewDungeon();
            return;
        }

        int pythonIndex = Random.Range(0, eligibleEndRooms.Count);
        RoomInfo pythonRoom = eligibleEndRooms[pythonIndex];
        eligibleEndRooms.RemoveAt(pythonIndex);
        int bossIndex = Random.Range(0, eligibleEndRooms.Count);
        RoomInfo bossRoom = eligibleEndRooms[bossIndex];

        foreach (RoomInfo info in roomInfos)
        {
            DungeonRoom.RoomType roomType = DungeonRoom.RoomType.Enemy;

            if (info.pos == Vector2Int.zero)
            {
                roomType = DungeonRoom.RoomType.Object;
                info.room.hasBeenVisited = true;
            }
            else if (info.isEnd && !IsAdjacentToStart(info.pos))
            {
                if (info.room == pythonRoom.room)
                {
                    roomType = DungeonRoom.RoomType.Pythoness;
                }
                else if (info.room == bossRoom.room)
                {
                    roomType = DungeonRoom.RoomType.Boss;
                }
                else
                {
                    roomType = DungeonRoom.RoomType.Enemy;
                }
            }
            else
            {
                roomType = DungeonRoom.RoomType.Enemy;
            }

            info.room.Setup(dungeonManager, roomType);
        }
    }


    bool IsAdjacentToStart(Vector2Int pos)
    {
        return (Mathf.Abs(pos.x) + Mathf.Abs(pos.y)) == 1;
    }

    bool[] GetRoomExits(Vector2Int pos)
    {
        return new bool[4] {
            roomPositions.ContainsKey(pos + Vector2Int.up),
            roomPositions.ContainsKey(pos + Vector2Int.down),
            roomPositions.ContainsKey(pos + Vector2Int.left),
            roomPositions.ContainsKey(pos + Vector2Int.right)
        };
    }

    GameObject FindMatchingPrefab(bool[] exits)
    {
        foreach (RoomPrefabData data in roomPrefabs)
        {
            if (data.up == exits[0] && data.down == exits[1] &&
                data.left == exits[2] && data.right == exits[3])
            {
                return data.prefab;
            }
        }
        return null;
    }

    int CountNeighbors(Vector2Int pos)
    {
        int count = 0;
        foreach (Vector2Int dir in directions)
        {
            if (roomPositions.ContainsKey(pos + dir)) count++;
        }
        return count;
    }

    Vector2Int GetRandomExistingPosition()
    {
        List<Vector2Int> keys = new List<Vector2Int>(roomPositions.Keys);
        return keys[Random.Range(0, keys.Count)];
    }
}
