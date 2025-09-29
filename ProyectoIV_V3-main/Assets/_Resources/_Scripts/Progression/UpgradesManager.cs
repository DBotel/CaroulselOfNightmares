using System.Collections.Generic;
using UnityEngine;

public class UpgradesManager : MonoBehaviour
{
    [Header("Health Upgrades")]
    public List<UpgradeButton> healthButtons;
    [SerializeField] public static bool[] s_healthIsBought = new bool[3];

    [Header("Damage Upgrades")]
    public List<UpgradeButton> damageButtons;

    public static bool[] s_damageIsBought = new bool[3];
    public static bool s_isFirstTime = true;

    /*void Awake()
    {
        if(s_isFirstTime)
        {
            Debug.Log("first time");
            foreach(UpgradeButton button in healthButtons)
            {
                s_healthIsBought.Add(button.isBought);
            }
            foreach(UpgradeButton button in damageButtons)
            {
                s_damageIsBought.Add(button.isBought);
            }
            s_isFirstTime = false;
        }
    }*/

}
