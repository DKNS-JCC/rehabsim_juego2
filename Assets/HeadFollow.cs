using UnityEngine;

public class HeadFollow : MonoBehaviour
{
    public Transform target;          // Objeto a seguir (ej. el jugador)

    void LateUpdate()
    {
        if (target != null)
        {
            // Aplica el offset directamente en coordenadas del mundo
            Vector3 behindPosition = target.position;
            transform.position = behindPosition;
        }
    }
}