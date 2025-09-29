using UnityEngine;

public class MaterialInstancer : MonoBehaviour
{
    public Material newMaterial;
    public Material Instance()
    {
        // Get the Renderer component of the object
        if(GetComponent<Renderer>() != null)
        {
            Renderer renderer = GetComponent<Renderer>();
            newMaterial = new Material(renderer.sharedMaterial);
            renderer.material = newMaterial;
        }

        else
        {
            SkinnedMeshRenderer renderer = GetComponent<SkinnedMeshRenderer>();
            newMaterial = new Material(renderer.sharedMaterial);
            renderer.material = newMaterial;
        }

        return newMaterial;
    }

}
