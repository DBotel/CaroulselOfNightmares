using System.Collections;
using UnityEngine;

public class Enemy_Baloon : EnemyBase
{
    public bool explosiveBaloon = false;
    private bool isExploding = false;

    private void Start()
    {
        StartRoom();
    }

    protected override void Update()
    {
        base.Update();

        // Evitar que haga m�s cosas si ya est� explotando
        if (isExploding) return;
    }

    protected override void AttackPlayer()
    {
        if (!canAttack || attacking || isExploding) return;

        base.AttackPlayer(); 
       // StartCoroutine(ExecuteAttackCycle());
    }

    private IEnumerator ExecuteAttackCycle()
    {
        canMove = false;
        attacking = true;
        
        yield return new WaitForSeconds(0.5f);
        
        if (Vector3.Distance(player.position, transform.position) <= data.attackRange)
        {
            HealthComponent targetHealth = player.GetComponent<HealthComponent>();
            if (targetHealth != null)
            {
                targetHealth.GetDamage(data.collideDamage);
            }
        }

        yield return new WaitForSeconds(1.0f); 
        Attacked();
    }

    protected override void Die()
    {
        if (explosiveBaloon && !isExploding)
        {
            StartCoroutine(Explode());
        }
        else
        {
            base.Die();
        }
    }

    private IEnumerator Explode()
    {
        isExploding = true;
        canMove = false;
        canAttack = false;

        yield return new WaitForSeconds(data.baloon_explosionTime);

        if (Vector3.Distance(player.position, transform.position) <= data.baloon_explosionRange)
        {
            HealthComponent targetHealth = player.GetComponent<HealthComponent>();
            if (targetHealth != null)
            {
                targetHealth.GetDamage(data.baloon_explosionDamage);
                Debug.Log("Player damaged by balloon explosion");
            }
        }

        base.Die();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isExploding) return;

        HealthComponent target = collision.gameObject.GetComponent<HealthComponent>();
        if (target != null)
        {
            target.GetDamage(data.collideDamage);

            if (explosiveBaloon)
            {
                StartCoroutine(Explode());
            }
            else
            {
                base.Die();
            }
        }
    }
}