using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy_Canon : EnemyBase
{
    public bool shoot = false;
    private void Start()
    {
        if (!player)
        {
            //player = GameObject.FindAnyObjectByType<PlayerController>();
        }
        StartRoom();
    }


    protected override void AttackPlayer()
    {
        if(hasDied)return;
        if (canAttack)
        {
            StartCoroutine(WaitToShoot());
            base.AttackPlayer();
        }
    }

    public void Shoot()
    {
        shoot = true;
    }

    IEnumerator WaitToShoot()
    {
        yield return new WaitUntil(() => shoot);
        if(hasDied)yield break;
        GameObject proyectil = Instantiate(data.bulletPrefab, shootpoint.transform.position, Quaternion.identity);
        proyectil.GetComponent<Rigidbody>().linearVelocity = directionToPlayer() * data.bulletSpeed;

        //provisional 
        if (proyectil.GetComponent<onCollisionDestroy>())
        {
            proyectil.GetComponent<onCollisionDestroy>().SetDamage(data.bulletDamage);
        }
        shoot = false;
    }

    protected override void Die()
    {
        canAttack = false;
        InstantiateCoinInZone(0.5f, 0);
        InstantiateHealthPickUp();
        base.Die();
    }
}
