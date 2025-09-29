using System;
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    static int s_currentMoney { get; set; } = 0;
    public static bool[] upgradesBought = new bool[6];
    public static int dungeonLevel;
    public static event Action<int> OnMoneyChanged;
    
    private void Awake()
    {
        // Evita duplicados si hay más de un Bootstrap
        if (FindObjectsOfType<Bootstrap>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(this.gameObject);
    }

    private void Start()
    {
        PlayerData playerData = SaveSystem.Load();
        
        dungeonLevel = playerData.dungeonLevel;
        s_currentMoney = playerData.coins;
        upgradesBought = playerData.upgrades;

        for (int i = 0; i < 3; i++)
        {
            UpgradesManager.s_healthIsBought[i] = upgradesBought[i];
            UpgradesManager.s_damageIsBought[i] = upgradesBought[i + 3];
        }
    }

    public static int currentMoney()
    {
        return s_currentMoney;
    }

    public static void addMoney(int value)
    {
        s_currentMoney += value;
        OnMoneyChanged?.Invoke(s_currentMoney);
    }

    public static void removeMoney(int value)
    {
        s_currentMoney -= value;
        OnMoneyChanged?.Invoke(s_currentMoney);
    }

    private void OnDestroy()
    {
        SaveSystem.Save(dungeonLevel, s_currentMoney, upgradesBought);
    }
}
