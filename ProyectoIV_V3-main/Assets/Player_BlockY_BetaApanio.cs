using TMPro;
using UnityEngine;

public class Player_BlockY_BetaApanio : MonoBehaviour
{
    [SerializeField] private CharacterController characterController;
    [SerializeField] private float _fixedY = 0.5f;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _fixedY = characterController.transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void FixedUpdate()
    {
        Vector3 newPosition = characterController.transform.position;
        newPosition.y = _fixedY;
        characterController.transform.position = newPosition;
    }
}
