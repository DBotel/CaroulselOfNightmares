using System;
using System.Collections;
using RL.PlayerController;
using UnityEngine;

public class baloon_damager : MonoBehaviour
{
    public EnemyBaseSO data;
    private bool cd = false;
    private void OnTriggerEnter(Collider other)
    {
        if (cd) return;
        if (other.tag == "Player")
        {
            if(other.GetComponent<HealthComponent>())
            {
                other.GetComponent<HealthComponent>().GetDamage(data.baloon_hitDamage);
                Debug.LogError("Player damaged by balloon");
                cd = true;
            }
        }
    }

    private void OnDisable()
    {
        cd = false;
    }

    
}
