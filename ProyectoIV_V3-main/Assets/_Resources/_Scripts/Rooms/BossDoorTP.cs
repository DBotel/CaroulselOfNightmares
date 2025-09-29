using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TextCore.Text;
using System.Collections;

public class BossDoorTP : MonoBehaviour
{
    public Transform bossFightSpawnPoint;
    private DungeonManager _dungeonManager;
    [SerializeField]private Canvas _boss1Canvas;
    [SerializeField]private Canvas _boss2Canvas;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(SetupBossFight(other.gameObject));
        }
    }

    public void CallStartBoss(GameObject player)
    {
        StartCoroutine(SetupBossFight(player));
    }
    IEnumerator SetupBossFight(GameObject other)
    {
        GameObject player = other;

        _boss1Canvas=GameObject.FindGameObjectWithTag("BossCanvas1").GetComponent<Canvas>();
        _boss2Canvas=GameObject.FindGameObjectWithTag("BossCanvas2").GetComponent<Canvas>();
        
        DungeonManager manager = FindObjectOfType<DungeonManager>();
            
        manager.transitionBlack.SetBool("Start", true);

        yield return new WaitForSeconds(2);
        
        Camera.main.transform.parent = other.transform;
        Camera.main.transform.localPosition = new Vector3(-0.150000006f,7.71f,-2.04f);
        
        yield return new WaitForSeconds(2);
        
        manager.transitionBlack.SetBool("Start", false);
        
                    
        player.GetComponent<CharacterController>().enabled = false;
            
        player.transform.position = bossFightSpawnPoint.position;
            
        player.GetComponent<CharacterController>().enabled = true;

        _dungeonManager = FindFirstObjectByType<DungeonManager>();
        
        GameObject newBoss = Instantiate(_dungeonManager.bossPrefabs[Bootstrap.dungeonLevel], _dungeonManager.bossSpawnPoint.position, _dungeonManager.bossSpawnPoint.rotation);
        if (Bootstrap.dungeonLevel == 0)
        {
            _boss1Canvas.enabled = true;
            newBoss.GetComponent<BossBase>().healthScrollbar=_boss1Canvas.GetComponentInChildren<BossCanvas1>().transform.GetComponent<Scrollbar>();
        }
        else
        {
            _boss2Canvas.enabled = true;
            _boss1Canvas.enabled = true;
            
            BossBase[] bosses = newBoss.GetComponentsInChildren<BossBase>();
           if(bosses.Length > 1)
           {
               foreach (var boss in bosses)
               {
                   if (boss.gameObject.name == "Boss_ManoIZQ_DEFINITIVO")
                   {
                       boss.healthScrollbar = _boss1Canvas.GetComponentInChildren<BossCanvas1>().transform.GetComponent<Scrollbar>();
                   }
                   else
                   {
                       boss.healthScrollbar = _boss2Canvas.GetComponentInChildren<BossCanvas2>().transform.GetComponent<Scrollbar>();
                   }
               }
           }

        }



    }
}
