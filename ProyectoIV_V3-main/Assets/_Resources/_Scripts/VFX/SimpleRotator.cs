using UnityEngine;

public class SimpleRotator : MonoBehaviour
{
    [SerializeField] private Vector3 _rotationDirection;
    [SerializeField] private float _rotationSpeed;

    void Update()
    {
        gameObject.transform.eulerAngles += _rotationDirection.normalized * _rotationSpeed * Time.deltaTime;
    }
}
