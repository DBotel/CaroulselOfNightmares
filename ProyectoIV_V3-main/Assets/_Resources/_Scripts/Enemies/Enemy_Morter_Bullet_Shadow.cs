using UnityEngine;

public class BulletShadow : MonoBehaviour
{
    public Transform bullet;

    public float groundY = 0.1f;

    void Update()
    {
        if (bullet != null)
        {
            Vector3 shadowPos = bullet.position;
            shadowPos.y = groundY;
            transform.position = shadowPos;
        }
    }
}
