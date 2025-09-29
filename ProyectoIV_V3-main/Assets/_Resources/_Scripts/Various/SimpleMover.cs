using UnityEngine;

public class SimpleMover : MonoBehaviour
{
    [SerializeField] private Vector3 direction;
    [SerializeField] private float speed = 1f;

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }
}
