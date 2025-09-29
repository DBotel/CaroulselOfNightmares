using UnityEngine;
using Gaskellgames;
public class BreakableObject : HealthComponent
{
    [Header("Objects")]
    [SerializeField] private GameObject _normalGO;
    [SerializeField] private GameObject _brokenGO;

    private void Start() {
        _normalGO.SetActive(true);
        _brokenGO.SetActive(false);

        //Invoke(nameof(Break), 2f);
    }

    [Button]
    public void Break()
    {
        Bootstrap.addMoney(Random.Range(1, 3));
        _normalGO.SetActive(false);
        _brokenGO.SetActive(true);
        Invoke(nameof(DestroyMe), 3);
    }

    private void DestroyMe()
    {
        Destroy(gameObject);
    }

    protected override void Die()
    {
        Break();
    }
}
