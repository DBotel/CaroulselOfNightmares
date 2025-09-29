using RL.PlayerController;
using UnityEngine;

public class InvencibilityController : MonoBehaviour
{
    [SerializeField] private PlayerHealthComponent _ref;

    public void DashInvulnerability()
    {
        _ref.DashInvulnerabilty();
    }
}
