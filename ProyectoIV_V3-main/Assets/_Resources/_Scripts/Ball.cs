using UnityEngine;
using UnityEngine.TextCore.Text;

public class Ball : HealthComponent
{
    [Tooltip("Fuerza del impulso al golpear")] 
    public float hitForce = 10f;
    [Tooltip("Torque adicional para hacerla rodar")] 
    public float hitTorque = 2f;
    
    private Rigidbody _rb;

    public override void Awake()
    {
        base.Awake();
        _rb = GetComponent<Rigidbody>();
    }

    /// <summary>
    /// Aplica el golpe recibiendo la posición del atacante.
    /// </summary>
    /// <param name="hitterPosition">Posición en mundo del objeto que golpea.</param>
    private void ApplyHitFromPosition(Vector3 hitterPosition)
    {
        Vector3 hitDirection = (transform.position - hitterPosition).normalized;
        
        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        
        _rb.AddForce(hitDirection * hitForce, ForceMode.Impulse);
    }
    protected override void Die()
    {
        // Si quisieras usar el Die para disparar el hit:
        var player = FindObjectOfType<CharacterController>();
        if (player != null)
            ApplyHitFromPosition(player.transform.position);
    }
}