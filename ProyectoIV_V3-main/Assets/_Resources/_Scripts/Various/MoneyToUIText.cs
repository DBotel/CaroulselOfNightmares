using TMPro;
using UnityEngine;

public class MoneyToUIText : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    void Update()
    {
        if (_text != null)
        {
            _text.text = "Money: " + Bootstrap.currentMoney();
        }
    }
}
