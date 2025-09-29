using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using RL.PlayerController;

public class UI_HealthBar : MonoBehaviour
{
    [SerializeField] private Image _healthBarTrailingFillImage;
    [SerializeField] private float _trailDelay;
    
    private int _maxHealth;
    [SerializeField] private int _currentHealth;

    void OnEnable()
    {
        PlayerHealthComponent.OnHealthChanged += UpdateHealthBar;
    }

    void OnDisable()
    {
        PlayerHealthComponent.OnHealthChanged -= UpdateHealthBar;
    }

    void Start()
    {
        _maxHealth = (int)PlayerDependencies.Instance.playerTotalStats.healthMax;
        _currentHealth = _maxHealth;

        _healthBarTrailingFillImage.fillAmount = 1;
    }

    private void DrainHealthBar(int drain)
    {
        _currentHealth -= drain;
        float ratio = _currentHealth / _maxHealth;

        Sequence sequence = DOTween.Sequence();
        sequence.AppendInterval(_trailDelay);
        sequence.Append(_healthBarTrailingFillImage.DOFillAmount(ratio, 0.3f)).SetEase(Ease.InOutSine);

        sequence.Play();
    }

    private void UpdateHealthBar(int health)
    {
        _currentHealth = health;
        float ratio = _currentHealth / 100;

        Sequence sequence = DOTween.Sequence();
        sequence.AppendInterval(_trailDelay);
        sequence.Append(_healthBarTrailingFillImage.DOFillAmount(ratio, 0.3f)).SetEase(Ease.InOutSine);

        sequence.Play();

        Debug.Log(ratio);
    }
}
