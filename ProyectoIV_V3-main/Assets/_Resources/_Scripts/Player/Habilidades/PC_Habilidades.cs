using System.Collections.Generic;
using UnityEngine;

public class PC_Habilidades : MonoBehaviour
{
    public List<SO_Habilidades> HabilidadesList;

    private void Start()
    {
        foreach (SO_Habilidades habilidad in HabilidadesList)
        {
            Debug.Log("Instance Skill");
            habilidad.OnActive();
        }
    }

    public void InstanceHabilidad(SO_Habilidades Habilidad)
    {
        HabilidadesList.Add(Habilidad);
        Habilidad.OnActive();
    }

    public void DisableAllHabilidades()
    {
        if (HabilidadesList.Count == 0) return;
        foreach(SO_Habilidades habilidad in HabilidadesList)
        {
            habilidad.OnUnactive();
            HabilidadesList.Remove(habilidad);
        }

        HabilidadesList.Clear();
    }

    private void OnDisable()
    {
        DisableAllHabilidades();
    }
}
