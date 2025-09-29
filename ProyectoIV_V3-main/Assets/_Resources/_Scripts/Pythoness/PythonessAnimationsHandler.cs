using System;
using UnityEngine;

public class PythonessAnimationsHandler : MonoBehaviour
{
    private Pythoness _pythoness;

    private void Start()
    {
        _pythoness = GetComponentInParent<Pythoness>();
    }

    public void ShowCards()
    {
        _pythoness.ShowCards();
    }
}
