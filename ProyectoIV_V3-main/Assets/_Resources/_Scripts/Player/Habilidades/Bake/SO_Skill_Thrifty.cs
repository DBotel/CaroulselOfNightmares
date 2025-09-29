using RL.PlayerController;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_Skill_Thrifty", menuName = "Scriptable Objects/Habilidades/SO_Skill_Thrifty")]
public class SO_Skill_Thrifty : SO_Habilidades
{
    public int AddMaxHealth;
    public SOPlayerTotalStats totalStats;

    int totalHealthAdded;

    public override void OnActive()
    {
        PickUps.OnHealth += thrift;
    }

    public override void OnUnactive()
    {
        PickUps.OnHealth -= thrift;
        totalStats.healthMax -= totalHealthAdded;
        totalHealthAdded = 0;
    }

    public void thrift(PickUps data)
    {
        PlayerHealthComponent pc_health = PlayerDependencies.Instance.playerHealthComponent;


        if (pc_health.GetHealth() < pc_health.GetMaxHealth())
        {
            pc_health.IncreaseHealth(data._amount);
        }
        else
        {
            totalHealthAdded += AddMaxHealth;
            totalStats.HealthMax += AddMaxHealth;

            pc_health.SetMaxHealth(totalStats.HealthMax);
        }
    }



}
