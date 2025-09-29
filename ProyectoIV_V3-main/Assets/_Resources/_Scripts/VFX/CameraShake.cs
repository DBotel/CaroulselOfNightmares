using DG.Tweening;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;
    private bool _isShaking;
    private float _timer;

    private void Awake()
    {
        Instance = this;
        _isShaking = false;
    }        

    void Update()
    {
        _timer -= Time.deltaTime;
        if(_timer <= 0)
        {
            _isShaking = false;
        }
    }

    private void OnShake(float duration, float strength)
    {
        if(!_isShaking)
        {
            _timer = duration;
            _isShaking = true;
            transform.DOShakePosition(duration, strength);
            transform.DOShakeRotation(duration, strength);
        }
    }

    public static void Shake(float duration, float strength) => Instance.OnShake(duration, strength);

    public static void ShakeLow() => Instance.OnShake(0.1f, 0.2f);
    public static void ShakeMid() => Instance.OnShake(0.1f, 0.3f);
    public static void ShakeHigh() => Instance.OnShake(0.1f, 0.4f);
}
