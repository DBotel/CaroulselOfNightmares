using UnityEngine;

public class Boss_Stone_Damager : MonoBehaviour
{
    [SerializeField] BossBase boss; 
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            Debug.LogError("Piedra Detecta player");
            boss.StoneMakeDamage();
        }
    }
}
