using System;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.Events;

public class PlayerProjectile : MonoBehaviour
{
    private BulletData data;
    private List<Collider> hitedCollisions = new List<Collider>();
    [SerializeField] LayerMask EnemigosLayers; 

    public void InitializeData(SOPlayerProjectile PlayerProjectileData)
    {
        data = new BulletData(PlayerProjectileData);
        data.OnImpact += PlayerProjectileData.OnHit;

    }

    private void FixedUpdate()
    {
        transform.Translate(data.GetDirection() * data.Speed * Time.deltaTime);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (hitedCollisions.Contains(other)) return;
        //if (other.gameObject.layer != EnemigosLayers) return;
        int otherLayer = other.gameObject.layer;

        if ((EnemigosLayers.value & (1 << otherLayer)) == 0)
        {
            print("no est� en la layer");
            return;
        }

        hitedCollisions.Add(other);
        HealthComponent healthComponent;
        bool IsHealthComponent = other.gameObject.TryGetComponent<HealthComponent>(out healthComponent);
        if (!IsHealthComponent) return;

        data.OnHit(data, transform.position, other);



        healthComponent.EnemyGetDamage(data.Damage,transform,false);

        gameObject.SetActive(false);
    }
}

[Serializable]
public class BulletData : IProjectile
{
    public LayerMask ProjectileContact { get; set; }
    public PhysicsMaterial ProjectilMaterial { get; set; }
    public float Damage { get; set; }
    public Vector2 Size { get; set; }
    public float Duration { get; set; }
    public float Speed { get; set; }
    public float Range { get; set; }

    public event Action<IProjectile, Vector3, Collider> OnImpact;
    public event Action<IProjectile> OnExpired;

    private VectorForwardCustom Vector;
    private float distanceTravelled;

    public BulletData(SOPlayerProjectile data)
    {
        ProjectileContact = data.projectileContact;
        ProjectilMaterial = data.projectileMaterial;
        Damage = data.damage;
        Size = data.size;
        Duration = data.duration;
        Speed = data.speed;
        Range = data.range;
        distanceTravelled = 0f;
        Vector = data.SOVectorForward.Vector;
    }

    public Vector3 GetDirection()
    {
        return Vector.Forward();
    }

    public void Launch(Vector3 origin)
    {
        distanceTravelled = 0f;
    }

    public void OnHit(IProjectile data, Vector3 Position, Collider Affected)
    {
        Debug.Log("explosive2");
        OnImpact?.Invoke(this, Position, Affected);
    }

    public void ResetProjectile()
    {
        distanceTravelled = 0f;
        OnExpired?.Invoke(this);
    }

    public void MoveProjectile(float deltaTime)
    {
        distanceTravelled += Speed * deltaTime;

        if (distanceTravelled >= Range)
        {
            ResetProjectile();
        }
    }

}

