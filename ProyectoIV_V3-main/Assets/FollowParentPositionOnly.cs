using UnityEngine;

public class FollowParentPositionOnly : MonoBehaviour
{
    private Transform parentTransform;

    void Start()
    {
        parentTransform = transform.parent;
    }

    void LateUpdate()
    {
        if (parentTransform != null)
        {
            // Solo copiar la posición del padre, no la rotación
            transform.position = parentTransform.position;
        }
    }
}
