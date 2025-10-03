using UnityEngine;

namespace HausFig.ConfigSystem.Tools
{
    /// <summary>
    /// Sistema de cámara espejo simple que refleja la posición del jugador
    /// </summary>
    public class MirrorCamera : MonoBehaviour
    {
        public Transform playerTarget;
        public Transform mirror;

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if (playerTarget == null || mirror == null) return;

            // Obtener posición del jugador y normal del espejo
            Vector3 playerPos = playerTarget.position;
            Vector3 mirrorPos = mirror.position;
            Vector3 mirrorNormal = mirror.forward; // Asumiendo que forward es la normal del espejo

            // Calcular la reflexión correcta usando la fórmula: R = P - 2 * dot(P-M, N) * N
            Vector3 toPlayer = playerPos - mirrorPos;
            float distance = Vector3.Dot(toPlayer, mirrorNormal);
            Vector3 reflectedPos = playerPos - 2 * distance * mirrorNormal;

            // Posicionar la cámara espejo en la posición reflejada
            transform.position = reflectedPos;

            // Calcular rotación: reflejar la dirección de mirada
            Vector3 playerForward = playerTarget.forward;
            Vector3 reflectedForward = playerForward - 2 * Vector3.Dot(playerForward, mirrorNormal) * mirrorNormal;

            Vector3 playerUp = playerTarget.up;
            Vector3 reflectedUp = playerUp - 2 * Vector3.Dot(playerUp, mirrorNormal) * mirrorNormal;

            // Aplicar la rotación reflejada
            transform.rotation = Quaternion.LookRotation(reflectedForward, reflectedUp);
        }
    }
}