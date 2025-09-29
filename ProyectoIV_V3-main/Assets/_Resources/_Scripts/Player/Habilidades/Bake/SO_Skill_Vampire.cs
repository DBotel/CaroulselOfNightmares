using RL.PlayerController;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.VFX;

[CreateAssetMenu(fileName = "SO_Skill_Vampire", menuName = "Scriptable Objects/Habilidades/SO_Skill_Vampire")]
public class SO_Skill_Vampire : SO_Habilidades
{
    private VisualEffect _playerHealFX;
    public int _amount;

    public override void OnActive()
    {
        EnemyBase.OnDeath += Vampirism;
        _playerHealFX = GameObject.FindGameObjectWithTag("HealFX").GetComponent<VisualEffect>();
    }

    public override void OnUnactive()
    {
        EnemyBase.OnDeath -= Vampirism;
    }

    public void Vampirism()
    {
        PlayerDependencies.Instance.playerHealthComponent.IncreaseHealth(_amount);
        _playerHealFX.Play();
    }

}
