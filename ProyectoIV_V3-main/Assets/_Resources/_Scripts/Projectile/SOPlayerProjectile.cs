using System;
using UnityEngine;
using Gaskellgames;

[CreateAssetMenu(fileName = "SOPlayerShootController", menuName = "Scriptable Objects/Ignore/Projectile")]
public class SOPlayerProjectile : ScriptableObject, IProjectile
{

    [Header("General Settings")]
    [SerializeField, ReadOnly]
    public LayerMask projectileContact;
    [SerializeField, ReadOnly]
    public PhysicsMaterial projectileMaterial;

    [Header("Stats")]
    [SerializeField, ReadOnly]
    public float damage;
    [SerializeField, ReadOnly]
    public Vector2 size;
    [SerializeField, ReadOnly]
    public float duration;
    [SerializeField, ReadOnly]
    public float speed;
    [SerializeField, ReadOnly]
    public float range;

    [Header("Direction")]
    public SOAnglesProjectile SOVectorForward;

    // Implementaci�n de la interfaz
    public LayerMask ProjectileContact { get => projectileContact; set => projectileContact = value; }
    public PhysicsMaterial ProjectilMaterial { get => projectileMaterial; set => projectileMaterial = value; }
    public float Damage { get => damage; set => damage = value; }
    public Vector2 Size { get => size; set => size = value; }
    public float Duration { get => duration; set => duration = value; }
    public float Speed { get => speed; set => speed = value; }
    public float Range { get => range; set => range = value; }

    public event Action<IProjectile, Vector3, Collider> OnImpact;
    public event Action<IProjectile> OnExpired;

    public virtual Vector3 GetDirection()
    {
        return SOVectorForward.Vector.Forward();
    }

    public virtual void Launch(Vector3 origin)
    {
          
    }

    public virtual void OnHit(IProjectile data, Vector3 Position, Collider Affected)
    {
        OnImpact?.Invoke(this, Position, Affected);
    }

    public virtual void ResetProjectile()
    {
        
    }
}
