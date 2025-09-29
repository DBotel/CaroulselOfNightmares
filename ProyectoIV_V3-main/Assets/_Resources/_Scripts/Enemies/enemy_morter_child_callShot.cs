using UnityEngine;

public class enemy_morter_child_callShot : MonoBehaviour
{
    public void CallShoot()
    {
        GetComponentInParent<Enemy_Morter>().Shoot();
    }
}
