using UnityEngine;
using System;
using UnityEngine.UIElements;

public interface IProjectile
{
    LayerMask ProjectileContact { get; set; }
    PhysicsMaterial ProjectilMaterial { get; set; }

    float Damage { get; set; }
    Vector2 Size { get; set; }

    float Duration { get; set; }
    float Speed { get; set; }
    float Range { get; set; }

    Vector3 GetDirection();

    void Launch(Vector3 origin);
    void OnHit(IProjectile data ,Vector3 Position, Collider Affected);
    void ResetProjectile();

    event Action<IProjectile, Vector3, Collider> OnImpact;
    event Action<IProjectile> OnExpired;
}
