using RL.PlayerController;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DefaultExecutionOrder(5)]
public class UpgradeButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Upgrade Stats")]
    [SerializeField] private int _upgradeCost;
    [SerializeField] private int _upgradeAmount;
    [SerializeField] private UpgradeType _upgradeType;

    [Header("Button References")]
    [SerializeField] private GameObject _lockedStateGO;
    [SerializeField] private GameObject _boughtStateGO;
    [SerializeField] private GameObject _isSelectedGO;
    [SerializeField] private UpgradeButton _previousButtonGO;
    [SerializeField] private TMP_Text _costText;
    [SerializeField] private TMP_Text _upgradeText;
    private Button _thisButton;
    public SOPlayerTotalStats playerSO;
    private UpgradesManager _upgradesManager;

    [Header("Button Info")]    
    [SerializeField] private UpgradeButtonState _upgradeButtonState;

    [SerializeField] private int _upgradeNumber;
    public bool isBought;

    void Start()
    {
        _upgradesManager = GameObject.Find("UpgradesManager").GetComponent<UpgradesManager>();

        _thisButton = GetComponent<Button>();

        _costText.text = "Cost: " + _upgradeCost;
        
        switch (_upgradeType)
        {
            case UpgradeType.Health:
                _upgradeText.text = "+ " + _upgradeAmount + "PV";
                break;
            case UpgradeType.Damage:
                _upgradeText.text = "+ " + _upgradeAmount + "ATK";
                break;
        }

        _isSelectedGO.SetActive(false);
        CheckIsBought();
    }

    void Update()
    {
        if(CheckCoins(_upgradeCost) && !isBought && _previousButtonGO == null)
        {
            _upgradeButtonState = UpgradeButtonState.Available;
            _thisButton.interactable = true;
        }
        else if(CheckCoins(_upgradeCost) && !isBought && _previousButtonGO != null && _previousButtonGO.isBought)
        {
            _upgradeButtonState = UpgradeButtonState.Available;
            _thisButton.interactable = true;
        }
        else if(isBought)
        {
            _upgradeButtonState = UpgradeButtonState.Bought;
            _thisButton.interactable = false;
        }
        else
        {
            _upgradeButtonState = UpgradeButtonState.Locked;
            _thisButton.interactable = false;
        }

        switch (_upgradeButtonState)
        {
            case UpgradeButtonState.Available:
                SetAvailableState();
                break;

            case UpgradeButtonState.Locked:
                SetLockedState();
                break;

            case UpgradeButtonState.Bought:
                SetBoughtState();
                break;
        }
    }
    
    public void Upgrade()
    {
        if(_upgradeButtonState == UpgradeButtonState.Available)
        {
            switch(_upgradeType)
            {
                case UpgradeType.Health:
                    CalculateCoins(_upgradeCost);
                    isBought = true;
                    for(int i = 0; i < _upgradesManager.healthButtons.Count; i++)
                    {
                        if(_upgradesManager.healthButtons[i] == this)
                        {
                            UpgradesManager.s_healthIsBought[i] = true;
                            Bootstrap.upgradesBought[i] = true;
                            break;
                        }
                    }
                    playerSO.HealthMax = _upgradeAmount;
                    //Anadir vida al player
                    break;
                case UpgradeType.Damage:
                    CalculateCoins(_upgradeCost);
                    isBought = true;
                    for(int i = 0; i < _upgradesManager.damageButtons.Count; i++)
                    {
                        if(_upgradesManager.damageButtons[i] == this)
                        {
                            UpgradesManager.s_damageIsBought[i] = true;
                            Bootstrap.upgradesBought[i+3] = true;
                            break;
                        }
                    }
                    playerSO.damageAddPercentage = _upgradeAmount; 
                    //Anadir dano al player
                    break;
            }
        }
    }

    private void CheckIsBought()
    {
        if(_upgradeType == UpgradeType.Health)
        {
            for(int i = 0; i < _upgradesManager.healthButtons.Count; i++)
            {
                if(_upgradesManager.healthButtons[i] == this)
                {
                    isBought = UpgradesManager.s_healthIsBought[i];
                    break;
                }
            }
        }
        else
        {
            for(int i = 0; i < _upgradesManager.damageButtons.Count; i++)
            {
                if(_upgradesManager.damageButtons[i] == this)
                {
                    isBought = UpgradesManager.s_damageIsBought[i];
                    break;
                }
            }
        }
    }

    private void CalculateCoins(int cost)
    {
        //Restar el dinero al jugador.
        Bootstrap.removeMoney(cost);
    }
    
    private bool CheckCoins(int cost)
    {
        //Chequear el dinero del jugador.
        //Si tiene bastante, devolvemos true.
        //Si no, false
        bool _enoughCoins = false;
        if(cost <= Bootstrap.currentMoney())
        {
            _enoughCoins = true;
        }
        return _enoughCoins;
    }

    private void SetAvailableState()
    {
        _lockedStateGO.SetActive(false);
        _boughtStateGO.SetActive(false);
    }

    private void SetLockedState()
    {
        _lockedStateGO.SetActive(true);
        _boughtStateGO.SetActive(false);
    }

    private void SetBoughtState()
    {
        _lockedStateGO.SetActive(false);
        _boughtStateGO.SetActive(true);
        Bootstrap.upgradesBought[_upgradeNumber] = true;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isSelectedGO.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isSelectedGO.SetActive(false);
    }


}

public enum UpgradeType
{
    Health,
    Damage
}

public enum UpgradeButtonState
{
    Locked,
    Available,
    Bought
}
