using UnityEngine;
using UnityEngine.VFX;

public class SlashVFXEvents : MonoBehaviour
{
    [Header("VFX References")]
    [SerializeField] private GameObject _slashVFX;
    
    [Header("Spawn Position")]
    [SerializeField] private Transform _spawnPos;
    [SerializeField] private Transform _player;

    [Header("Spawn Rotation")]
    [SerializeField] private Vector3 _spawnRotation = new Vector3(0, 0, 0);
    [SerializeField] private Vector3 _spawnReversedRotation = new Vector3(0, 180, 0);

    void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("PlayerMesh").GetComponent<Transform>();
    }

    public void SpawnSlashVFX()
    {
        if (_slashVFX != null)
        {
            GameObject slash = Instantiate(_slashVFX, _spawnPos.position, Quaternion.Euler(_spawnRotation + _player.rotation.eulerAngles));
            Destroy(slash, 1f);
        }
    }
    public void SpawnReversedSlashVFX()
    {
        if (_slashVFX != null)
        {
            GameObject slash = Instantiate(_slashVFX, _spawnPos.position, Quaternion.Euler(_spawnReversedRotation + _player.rotation.eulerAngles));
            Destroy(slash, 1f);
        }
    }
}
