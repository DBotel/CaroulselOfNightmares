using System.Collections;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using DG.Tweening;


public class DungeonRoom : MonoBehaviour
{
    public enum RoomType
    {
    Object,
    Enemy,
    Pythoness,
    Boss
    }
    [SerializeField] GameObject[] decorations;
    public bool hasBeenVisited = false;
    public bool isInThisRoom = false;
    public RoomType roomType = RoomType.Object;
    public int enemiesSpawned = 0;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private RoomDoorCollider[] roomColliders;
    public DungeonManager dungeonManager;

    public void Setup(DungeonManager newManager, RoomType newType)
    {
        dungeonManager = newManager;

        roomColliders = GetComponentsInChildren<RoomDoorCollider>();

        foreach(RoomDoorCollider doorCollider in roomColliders)
        {
            doorCollider.parentRoom = this;
        }

        roomType = newType;
        BossDoorTP bossDoor = GetComponentInChildren<BossDoorTP>();
        
        switch(roomType)
        {
            case RoomType.Object:
                InstantiateGenericDecoration();
                if(bossDoor) bossDoor.gameObject.SetActive(false);
                break;
            case RoomType.Enemy:
                if(bossDoor) bossDoor.gameObject.SetActive(false);
                GameObject newEnemySpawner = Instantiate(dungeonManager.enemySpawnerPrefab, transform.position, dungeonManager.enemySpawnerPrefab.transform.rotation);
                newEnemySpawner.transform.parent = transform;
                enemySpawner = newEnemySpawner.GetComponent<EnemySpawner>();
                enemySpawner.dungeonManager = dungeonManager;
                enemySpawner.parentRoom = this;
                InstantiateGenericDecoration();
                enemySpawner.SpawnEnemies();

                break;
            case RoomType.Pythoness:
                if(bossDoor) bossDoor.gameObject.SetActive(false);
                GameObject pythoness = Instantiate(dungeonManager.pythonessPrefab, transform.position, Quaternion.Euler(new Vector3(0, 180, 0)));

                pythoness.transform.parent = gameObject.transform;
                pythoness.transform.localPosition = new Vector3(-0.03596878f, 0, 0);
                break;
            case RoomType.Boss:

                bossDoor.bossFightSpawnPoint = dungeonManager.bossFightSpawnPoint;
                
                bossDoor.gameObject.SetActive(true);
                
                
                
                
                break;
        }
    }

    public void InstantiateGenericDecoration() 
    {
        if(decorations.Length == 0) return;
        GameObject newDecorationPrefab = decorations[Random.Range(0, decorations.Length)];
        GameObject newDecoration = Instantiate(newDecorationPrefab, Vector3.zero, Quaternion.identity, transform);
        newDecoration.transform.localPosition = Vector3.zero;
    }

    public void CloseRoom()
    {
        CloseRoomColliders();
        if(roomType == RoomType.Enemy)
        {
            enemySpawner.EnableEnemies();
        }
    }



    public void OpenRoom()
    {
        foreach (RoomDoorCollider doorCollider in roomColliders)
        {
            doorCollider.OpenColliders();
        }
    }

    public void CheckForEnemies()
    {
        if (enemiesSpawned == 0) { OpenRoom(); }
    }

    public void DecreaseEnemiesSpawned() { enemiesSpawned--; }

    public void PlayerEntersRoom()
    {
        if(isInThisRoom) return;
        dungeonManager.currentRoom.isInThisRoom = false;
        dungeonManager.currentRoom = this;
        if(!hasBeenVisited)
        {
            CloseRoom();
        }
        MoveCameraToRoom();
        isInThisRoom = true;
        hasBeenVisited= true;
    }

    private void CloseRoomColliders()
    {
        foreach (RoomDoorCollider doorCollider in roomColliders)
        {
            doorCollider.CloseColliders();
        }
    }

    private void MoveCameraToRoom()
    {
        Camera.main.transform.parent = transform;
        Camera.main.transform.DOMove(transform.position + dungeonManager.cameraPosition, 1);
    }
}