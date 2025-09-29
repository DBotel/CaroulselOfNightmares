using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hackEntrarAlBossDelTironManinhacker : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] BossDoorTP script;

    private void Start()
    {
        StartCoroutine(WaitASec());
    }
    
    IEnumerator WaitASec()
    {
        yield return new WaitForSeconds(0.7f);
        script = GameObject.FindAnyObjectByType<BossDoorTP>();

    }
    [ContextMenu("PedasoHack")]
    void TPBoss()
    {
        script.CallStartBoss(player);
    }
}
