using UnityEngine;
using UnityEngine.Events;

public class callAnimationEvent : MonoBehaviour
{
    public UnityEvent[] evento;

    public void CallEvent(int id)
    {
        evento[id]?.Invoke();
    }
}
