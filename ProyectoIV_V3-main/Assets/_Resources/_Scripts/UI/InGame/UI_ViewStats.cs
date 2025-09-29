using TMPro;
using UnityEngine;
using RL.PlayerController;
using UnityEngine.UI;
using DG.Tweening;

[DefaultExecutionOrder(2)]
public class UI_ViewStats : MonoBehaviour
{

    [SerializeField]
    private TMP_Text txtCoins;
    [SerializeField]
    private Slider SldHealth;

    private void OnEnable()
    {
        Bootstrap.OnMoneyChanged += UpdateMoneyUI;
        PlayerHealthComponent.OnHealthChanged += UpdateHealthUI;
        UpdateMoneyUI(Bootstrap.currentMoney());

        UpdateHealthUI((int)PlayerDependencies.Instance.playerHealthComponent.GetHealth());
    }

    private void OnDisable()
    {
        Bootstrap.OnMoneyChanged -= UpdateMoneyUI;
        PlayerHealthComponent.OnHealthChanged -= UpdateHealthUI;
    }

    private void UpdateMoneyUI(int newAmount)
    {
        newAmount = Mathf.Clamp(newAmount, 0, 999999);
        txtCoins.text = $"{newAmount}";
    }

    private void UpdateHealthUI(int newAmount)
    {
        SldHealth.maxValue = (int)PlayerDependencies.Instance.playerHealthComponent.GetMaxHealth();
        newAmount = Mathf.Clamp(newAmount, 0, (int)PlayerDependencies.Instance.playerHealthComponent.GetMaxHealth());
        //SldHealth.value = newAmount;

        DOTween.Kill("HealthMax");

        SldHealth.DOValue(newAmount, 0.3f).SetEase(Ease.OutQuad).SetId("HealthMax");
    }
}
