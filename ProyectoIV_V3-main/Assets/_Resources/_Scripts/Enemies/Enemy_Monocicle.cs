using System.Collections;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Enemy_Monocicle : EnemyBase
{
    Vector3 attackPoint;

    bool playerTouched = false;
    [SerializeField] GameObject FX_Recover;

    private void Start()
    {
        StartRoom();
    }
    protected override void GetDamageEvent()
    {

    }
    protected override void AttackPlayer()
    {
        if (canAttack)
        {
            canRotate = false;
            canMove = false;
            playerTouched = false;
            attackPoint = directionToPlayer();
            attackPoint.y = 0;
            StartCoroutine(MonocicleAttack());
        }
        
    }
    IEnumerator MonocicleAttack()
    {
        
        //collider.excludeLayers |= LayerMask.GetMask("Player");
        anim.SetTrigger("Attack_Charge");
        yield return new WaitForSeconds(data.monocicle_timeToAttack);
        enemyKnockBack = false;
        anim.SetTrigger("Attacking");

        isNowAttacking = true;
        while (canAttack)
        {
            transform.position += attackPoint * data.monocicle_velocityAttack * Time.deltaTime;
            yield return null;
        };
        yield return null;

    }
    private void OnCollisionEnter(Collision collision)
    {
        if (!isNowAttacking) return;
        anim.SetTrigger("Attack");

        //collider.excludeLayers &= ~LayerMask.GetMask("Player");


        if (collision.transform.GetComponent<CharacterController>())
        {
            HealthComponent isPlayer = collision.transform.gameObject.GetComponent<HealthComponent>();
            if (playerTouched) return;
            //print("detecta");
            playerTouched = true;
            isPlayer.GetDamage(data.monocicle_attackDamage); attacking = false;
            Debug.LogError("Monocicle hit player");
        }
        else
        {
            base.AttackPlayer();
            enemyKnockBack = true;
        }

    }

    protected override IEnumerator CooldownRecover()
    {
        FX_Recover.SetActive(true);
        //base.CooldownRecover();
        yield return base.CooldownRecover();
        FX_Recover.SetActive(false);
    }

    protected override void Die()
    {
        canMove = false;
        canAttack = false;
        InstantiateCoinInZone(0.5f, 0f);
        InstantiateHealthPickUp();
        base.Die();
    }    
}
