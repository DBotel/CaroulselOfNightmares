using UnityEngine;
using DG.Tweening;
using System.Linq;

public class RoomDoorCollider : MonoBehaviour
{
    public int roomNumber = 0;
    public DungeonRoom parentRoom;

    [SerializeField] private Animator curtainAnimator;


    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player") 
        {
            parentRoom.PlayerEntersRoom();
        }
    }

    public void CloseColliders()
    {
        if (parentRoom.roomType == DungeonRoom.RoomType.Pythoness || parentRoom.roomType == DungeonRoom.RoomType.Boss)
        {
            return;
        }
        GetComponentsInChildren<BoxCollider>()
        .Where(c => c.gameObject != this.gameObject)
        .ToList()
        .ForEach(c => c.enabled = true);

        curtainAnimator.SetBool("Open", false);
    }

    public void OpenColliders()
    {
        GetComponentsInChildren<BoxCollider>()
        .Where(c => c.gameObject != this.gameObject)
        .ToList()
        .ForEach(c => c.enabled = false);
        
        curtainAnimator.SetBool("Open", true);
    }
}
