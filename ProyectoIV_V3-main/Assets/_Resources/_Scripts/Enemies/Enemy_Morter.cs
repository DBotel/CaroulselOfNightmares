using System;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy_Morter : EnemyBase
{
    private void LateUpdate()
    {
        if(canRotate)canRotate = false;
        
    }

    private void Start()
    {
        canRotate = false;  
        if (!player)
        {
            //player = GameObject.FindAnyObjectByType<PlayerController>();
        }
        StartRoom();
    }
    
    protected override void AttackPlayer()
    {
        if (canAttack)
        {
            base.AttackPlayer();
        }

    }

    public void Shoot()
    {
        if(hasDied)return;
        GameObject mortarBullet = Instantiate(data.bulletPrefab, shootpoint.position, Quaternion.identity);
        Enemy_Morter_Bullet bulletScript = mortarBullet.GetComponent<Enemy_Morter_Bullet>();
        bulletScript._morter = this;
        if (bulletScript != null)
        {
            bulletScript.Setup(player, data);
        }
    }

    protected override void Die()
    {
        canAttack = false;
        InstantiateCoinInZone(0.5f, 0);
        InstantiateHealthPickUp();
        base.Die();
    }
}

