using UnityEngine;

namespace RL.PlayerController
{
    [CreateAssetMenu(fileName = "SOPlayerData", menuName = "Scriptable Objects/Data/SOPlayerData")]
    public class SOPlayerData : ScriptableObject
    {
        [Header("Movement")]
        [Tooltip("Aceleracion del movimiento")]
        public float runAcceleration = 0.25f;
        [Tooltip("Velocidad Maxima de la aceleracion")]
        public float runSpeed = 4f;
        [Tooltip("Desaceleracion")]
        public float drag = 0.1f;

        [Header("RotationY")]
        [Tooltip("La aceleracion de la rotacion de la mesh")]
        public float rotationAcceleration = 0.1f;
        [Tooltip("Maxima velocidad de la rotacion de la mesh")]
        public float maxRotationSpeed = 10f;
        [Tooltip("El offset para que se considere que ha llegado al angulo acordado por el input")]
        public float rotationThreshold = 1f;
        [Tooltip("El tiempo que tardara en hacer una rotacion")]
        public float rotationLeapSpeed = 5f;
    }
}
