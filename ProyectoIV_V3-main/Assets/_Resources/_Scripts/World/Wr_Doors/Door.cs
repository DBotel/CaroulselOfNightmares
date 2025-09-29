using UnityEngine;

namespace RL.World
{
    public class Door : MonoBehaviour
    {
        public Collider col;
        public void CloseDoor()
        {
            col.gameObject.SetActive(false);
        }

        public void OpenDoor()
        {
            col.gameObject.SetActive(true);
        }
    }
}
