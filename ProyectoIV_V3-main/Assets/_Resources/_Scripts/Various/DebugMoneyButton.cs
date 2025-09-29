using UnityEngine;

public class DebugMoneyButton : MonoBehaviour
{
    [SerializeField] private int _money;
    public void AddMoney()
    {
        Bootstrap.addMoney(_money);
    }
}
