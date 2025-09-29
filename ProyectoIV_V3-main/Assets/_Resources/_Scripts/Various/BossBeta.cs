using UnityEngine;

public class BossBeta : HealthComponent
{
    [HideInInspector] public GameObject winCanvas;

    protected override void Die()
    {
        winCanvas.SetActive(true);
    }
}
