using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[System.Serializable]
public class RoomDecoration
{
    public string roomName;
    public DungeonRoom.RoomType roomType;
    public GameObject roomPrefab;
}

[System.Serializable]
public class LevelRooms
{
    public string levelName;
    public RoomDecoration[] rooms;
    public RoomDecoration pythonessRoom;
    public RoomDecoration bossRoom;
}

public class DungeonManager : MonoBehaviour
{

    [Header("Levels Rooms")]
    public LevelRooms[] levelRooms;

    [Header("Dungeon Stat")]
    public GameObject playerObject;
    public Vector3 cameraPosition = new Vector3(-0.610000014f, 7.1599998f, -3.22000003f);
    public Transform bossFightSpawnPoint;
    public float fixedEnemyHeight = .641f;
    [SerializeField] private GameObject[] enemiesPrefabs;
    public GameObject morteroPrefab;
    public GameObject enemySpawnerPrefab;
    public DungeonRoom currentRoom;
    public GameObject pythonessPrefab;
    public Animator transitionBlack;

    public LayerMask groundLayer;

    public GameObject[] bossPrefabs;
    public Transform bossSpawnPoint;

    public GameObject winScreen;
    public GameObject loadScreen;

    public int bossesDied;
    public int bossesToDie;

    public GameObject GetRandomEnemy()
    {
        return enemiesPrefabs[UnityEngine.Random.Range(0, enemiesPrefabs.Length)];
    }


    public GameObject GetRandomDecoration()
    {
        LevelRooms newLevelRooms = levelRooms[0];

        RoomDecoration decoration = newLevelRooms.rooms[UnityEngine.Random.Range(0, newLevelRooms.rooms.Length)];

        return decoration.roomPrefab;
    }
}
