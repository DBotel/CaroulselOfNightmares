using UnityEngine;

public class PythonessColliderCard : MonoBehaviour
{
    private void OnMouseDown()
    {
        GetComponentInParent<PythonessCard>().OnClicked();
    }
}
