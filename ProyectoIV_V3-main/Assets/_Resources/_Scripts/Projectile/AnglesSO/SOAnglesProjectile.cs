using UnityEngine;

[CreateAssetMenu(fileName = "SOAngleForward", menuName = "Scriptable Objects/VectorProjectile/Forward")]
public class SOAnglesProjectile : ScriptableObject
{
    public VectorForwardCustom Vector = new VectorForwardCustom();
}

public class VectorForwardCustom{
    public virtual Vector3 Forward()
    {
        return Vector3.forward;
    }
}
