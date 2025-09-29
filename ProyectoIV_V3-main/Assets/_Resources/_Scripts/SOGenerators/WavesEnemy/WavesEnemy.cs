using UnityEngine;
using System;

[CreateAssetMenu(fileName = "WavesEnemy", menuName = "Scriptable Objects/Combat/WavesEnemy")]
public class WavesEnemy : ScriptableObject
{
    public WaveData[] waves;
}

[Serializable]
public class WaveData
{
    public EnemyData[] Enemy;
}

[Serializable]
public class EnemyData
{
    public GameObject Prefab;
    public Vector3 Position;
}
