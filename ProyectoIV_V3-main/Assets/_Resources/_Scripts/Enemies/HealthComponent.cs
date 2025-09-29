using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;
public class HealthComponent : MonoBehaviour
{
    [SerializeField] protected float hp;
    [SerializeField] private float maxHP;

    [SerializeField] public GameObject materialFather;
    [SerializeField] private GameObject _hitFX;
    [SerializeField] private GameObject _dieFX;
    [SerializeField] private Vector3 _hitOffset;
    public bool hasDied;
    public GameObject _player;
    
    private bool _isInvulnerable = false; //Estado de la invulnerabilidad.
    [SerializeField] private float _invulnerabilityTime = 2.0f; //Tiempo que dura la invulnerabilidad al recibir daño.
    [SerializeField] private float _dashInvulnerabilityTime = 1.5f; //Tiempo que dura la invulnerabilidad al dashear.


    public bool godmode = false;

    //Nuevo
    public bool enemyKnockBack = false;
    private Rigidbody rb;
     float knockbackForce = 5f;
     [SerializeField]private float meleeKnockback = 10;
     [SerializeField]private float bulletKnockback = 2.5f;
        //
    public virtual void Awake()
    {
        if (materialFather == null) materialFather = this.gameObject;
        rb = GetComponent<Rigidbody>();
        _player  = FindObjectOfType<PC_Controller>().gameObject;
    }

    public void GetDamage(float damage)
    {
        if(_isInvulnerable) return;

        if(hp <= 0) return;

        else
        {
            if(this.gameObject != _player)
            {
                Vector3 enemyToPlayer = new Vector3(_player.transform.position.x - this.gameObject.transform.position.x, 
                _player.transform.position.y - this.gameObject.transform.position.y,
                _player.transform.position.z - this.gameObject.transform.position.z);

                Vector3 fxPosition = transform.position + enemyToPlayer/4;

                Instantiate(_hitFX, fxPosition, Quaternion.identity);
                

            }
            else
            {
                Debug.LogError("Player has been damaged by " + damage);
            }

            

            hp -= damage;
            DamageAnimation();
            GetDamageEvent();
            CameraShake.ShakeMid();
            if(hp <= 0) Die();
        }
    }
 

 
   //TODO: Esta linea genera problemas, la ha generado el merge de ramas.

    //public virtual void GetDamage(float damage)
    //{
    //    if (godmode) return;
    //    //print(gameObject.name + "has get damaged for :" + damage);
    //    hp -= damage;
    //    SetMaterials();
    //    GetDamageEvent();
    //    if (hp <= 0) Die();
    //}

   
    public virtual void IncreaseHealth(float newHealth)
    {
        hp += newHealth;
        IncreaseHealthEvent();
        if (hp > maxHP) hp = maxHP;
    } 

    // Necesito esto separado para el jugador. Si lo cambiais avisarme
    // Atentamente Izquierdo
    public virtual void InitializeHealth()
    {
        hp = maxHP;
    }

    #region VirtualFunctions
    protected virtual void Die() 
    {
        if (hasDied) return;
        hasDied = true;
        if (gameObject.GetComponent<EnemyBase>())
        {
            DieAnimation();
            GetComponentInParent<DungeonRoom>().DecreaseEnemiesSpawned();
            GetComponentInParent<DungeonRoom>().CheckForEnemies();
            
        }
    }
    protected virtual void IncreaseHealthEvent() { }
    protected virtual void GetDamageEvent()
    {
        
    }
    #endregion

    #region GetSet
    public float GetHealth() { return hp; }
    public float GetMaxHealth() { return maxHP; }
    public void SetHealth(float newHealth) { hp = newHealth; }
    public virtual void SetMaxHealth(float newHealth) { maxHP = newHealth; }
    #endregion

/******************************************************************************
REGION Invulnerability

Contiene: Todas las funciones que controlan la invulnerabilidad del gameObject.
******************************************************************************/


#region Invulnerability

    /******************************************************************************
    FUNCION: SetInvulnerabilityTrue

    Realiza: Coloca el bool de invulnerabilidad en true.
    ******************************************************************************/
    public void SetInvulnerabilityTrue()
    {
        _isInvulnerable = true;
    }

    /******************************************************************************
    FUNCION: SetInvulnerabilityFalse

    Realiza: Coloca el bool de invulnerabildad en false.
    ******************************************************************************/
    public void SetInvulnerabilityFalse()
    {
        _isInvulnerable = false;
    }

    /******************************************************************************
    FUNCION: DashInvulnerability

    Realiza: Activa la invulnerabilidad durante el tiempo que dura el dash.
    ******************************************************************************/
    public void DashInvulnerabilty()
    {
        SetInvulnerabilityTrue();
        InvulnerabilityMaterialAnimation(_dashInvulnerabilityTime);
        Invoke(nameof(SetInvulnerabilityFalse), _dashInvulnerabilityTime);
    }
    /******************************************************************************
    FUNCION: DamageInvulnerability

    Realiza: Activa la invulnerabilidad al recibir daño.
    ******************************************************************************/
    public void DamageInvulnerability()
    {
        SetInvulnerabilityTrue();
        InvulnerabilityMaterialAnimation(_invulnerabilityTime);
        Invoke(nameof(SetInvulnerabilityFalse), _invulnerabilityTime);
    }
#endregion
/******************************************************************************
REGION TWEEN ANIMATIONS

Contiene: Todas las funciones que ejecutan animaciones utilizando el plugin 
DOTween.

******************************************************************************/
#region Tweeen Animations

    /******************************************************************************
    FUNCION: InvulnerabilityMaterialAnimation

    Realiza: Animación de los materiales cuando el jugador o enemigos entran en estado
    de invulnerabilidad.

    Parámtero de entrada: 
    invulTime -> controla el tiempo que dura la animación del material.
    ******************************************************************************/
    public void InvulnerabilityMaterialAnimation(float invulTime)
    {
        //Obtenemos los rendererers del objeto a través del padre de las meshes.
        SkinnedMeshRenderer[] renderers = materialFather.GetComponentsInChildren<SkinnedMeshRenderer>();
        if(renderers == null) Debug.LogError("No hay SkinnedMeshRenderers");

        //Ejecutamos una secuencia de DOTween para cada renderer.
        foreach(SkinnedMeshRenderer renderer in renderers)
        {
            //La secuencia consiste en cambiar un valor de tipo float de un materail con el shader "CelShadingTexture"
            //que permite que se active o desactive un cambio en la apariencia de este.
            Sequence sequence = DOTween.Sequence();

            sequence.Append(renderer.material.DOFloat(1, "_IsInvulnerable", invulTime/4));
            sequence.Append(renderer.material.DOFloat(0, "_IsInvulnerable", invulTime/4));
            sequence.Append(renderer.material.DOFloat(1, "_IsInvulnerable", invulTime/4));
            sequence.Append(renderer.material.DOFloat(0, "_IsInvulnerable", invulTime/4));

            //Ejecutamos la secuencia.
            sequence.Play();
        }
    }

    /******************************************************************************
    FUNCION: DieAnimation

    Realiza: Animación de los enemigos cuando mueren. Se realiza a través de secuencias de DOTween
    y, cuando estas terminan, se ejecuta un VFX de muerte de enemigo, para después destruir el objeto.
    ******************************************************************************/
    public void DieAnimation()
    {
        //Secuencia que controla la escala en X del objeto, haciendo pequeño y grande varias veces hasta dejarlo en 0.
        Sequence sequenceScaleX = DOTween.Sequence();

        sequenceScaleX.Append(gameObject.transform.DOScaleX(0.5f, 0.2f));
        sequenceScaleX.Append(gameObject.transform.DOScaleX(0.8f, 0.2f));
        sequenceScaleX.Append(gameObject.transform.DOScaleX(0.4f, 0.2f));
        sequenceScaleX.Append(gameObject.transform.DOScaleX(0.6f, 0.2f));
        sequenceScaleX.Append(gameObject.transform.DOScaleX(0f, 0.2f));

        //Lo mismo que la secuencia de arriba, pero con los tiempos diferentes para que se ejecuten de manera asíncrona y
        //de una sensación menos artificial.
        Sequence sequenceScaleZ = DOTween.Sequence();

        sequenceScaleZ.Append(gameObject.transform.DOScaleZ(0.5f, 0.1f));
        sequenceScaleZ.Append(gameObject.transform.DOScaleZ(0.8f, 0.2f));
        sequenceScaleZ.Append(gameObject.transform.DOScaleZ(0.4f, 0.2f));
        sequenceScaleZ.Append(gameObject.transform.DOScaleZ(0.6f, 0.2f));
        sequenceScaleZ.Append(gameObject.transform.DOScaleZ(0, 0.3f));

        //Ejecutamos ambas secuencias.
        sequenceScaleX.Play();
        sequenceScaleZ.Play();

        //Hacemos que la escala en Y también baje con el tiempo (1s)
        gameObject.transform.DOScaleY(0, 1);
        
        //Rotamos el objeto durante un tiempo determinado (1s)
        gameObject.transform.DORotate(new Vector3(0, 720, 0), 1f);

        //Después de la ejecución de las animaciones, instanciamos un FX de muerte de enemigo.
        Invoke(nameof(InstantiateDieFX), 1f);

        //Destruimos el gameObject.
        if(GetType() != typeof(BossBase))Invoke(nameof(DestroyMe),1.7f);
    }


    /******************************************************************************
    FUNCION: InstantiateDieFX

    Realiza: Instancia el efecto de muerte en la posición del enemigo.
    ******************************************************************************/
    private void InstantiateDieFX()
    {
        Instantiate(_dieFX, transform.position, Quaternion.identity);
    }

    /******************************************************************************
    FUNCION: DEstroyMe

    Realiza: Destruye el gameObject, se ha creado para poder ser llamada desde un Invoke.
    ******************************************************************************/
    private void DestroyMe()
    {
        Destroy(gameObject);
    }

    /******************************************************************************
    FUNCION: DamageAnimation

    Realiza: Animación de los materiales del GameObject cuando este recibe daño. Consiste
    principalmente en un parpadeo rojo.
    ******************************************************************************/
    void DamageAnimation()
    {
        if (materialFather == null) return;
        //Obtenemos los rendereres que contienen los materiales que vamos a modificar.
        SkinnedMeshRenderer[] renderers = materialFather.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        if(renderers == null) print ("No hay SkinnedMeshRenderers");

        //Para cada uno de estos rendereres, realizamos una secuencia de DOTween.
        foreach(SkinnedMeshRenderer renderer in renderers)
        {
            //Esta secuencia consisten en cambiar un valor de los materiales con el shader "CelShadingTexture", que
            //cambia todo el color del material a rojo.
            Sequence matSequence = DOTween.Sequence();
            matSequence.Append(renderer.material.DOFloat(1, "_IsDamaged", 0.1f));
            matSequence.Append(renderer.material.DOFloat(0, "_IsDamaged", 0.1f));
            matSequence.Append(renderer.material.DOFloat(1, "_IsDamaged", 0.1f));
            matSequence.Append(renderer.material.DOFloat(0, "_IsDamaged", 0.1f));

            matSequence.Play();
        }
    }

    void InstantiateHitFX()
    {
        Vector3 enemyToPlayer = new Vector3(_player.transform.position.x - this.gameObject.transform.position.x,
        _player.transform.position.y - this.gameObject.transform.position.y,
        _player.transform.position.z - this.gameObject.transform.position.z);

        Vector3 fxPosition = transform.position + enemyToPlayer / 4;

        Instantiate(_hitFX, fxPosition, Quaternion.identity);
    }

#endregion


#region NUEVO A�ADIDO POR M�
    // healthComponent.EnemyGetDamage(stats.AttackMeeleDamage(),transform); PC_DamageCollider 
    //healthComponent.EnemyGetDamage(data.Damage, transform); PC_Bullet
    public virtual void EnemyGetDamage(float damage , Transform damager, bool melee)
    {
        if (!godmode) hp -= damage;
    
        //print(gameObject.name + "has get damaged for :" + damage);
        DamageAnimation();
        InstantiateHitFX();
        CameraShake.ShakeMid();
        GetDamageEvent();
        if (melee) knockbackForce = meleeKnockback;
        else knockbackForce = bulletKnockback;
        ApplyKnockback(damager);
        if (hp <= 0) Die();
    }

    // Izquierdo: Lo necesito para poder hacer el daño de la mejora explosiva, si quieres juntarlo adelante.

    public virtual void EnemyNOKNOBACKDamage(float damage)
    {
        if (!godmode) hp -= damage;

        //print(gameObject.name + "has get damaged for :" + damage);
        DamageAnimation();
        InstantiateHitFX();
        GetDamageEvent();
        if (hp <= 0) Die();
    }

    public virtual void ApplyKnockback(Transform damager)
    {
        if (!enemyKnockBack || damager == null || rb == null) return;

        Vector3 direction = (transform.position - damager.position).normalized;
        direction.y = 0f;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddForce(direction * knockbackForce, ForceMode.VelocityChange);
        StartCoroutine(StopKnockback());
    }

    private IEnumerator StopKnockback()
    {
        yield return new WaitForSeconds(0.08f); // Ajusta el tiempo según lo seco que quieras el efecto
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
    #endregion
}
