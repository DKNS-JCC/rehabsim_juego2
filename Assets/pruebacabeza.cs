using UnityEngine;

public class SeguirCamara : MonoBehaviour
{
    public Camera camaraObjetivo; // Arrastra aqu¨ª la c¨¢mara desde el inspector

    void Update()
    {
        if (camaraObjetivo != null)
        {
            // Igualar posici¨®n
            transform.position = camaraObjetivo.transform.position;

            // (Opcional) Igualar rotaci¨®n tambi¨¦n
            // transform.rotation = camaraObjetivo.transform.rotation;
        }
    }
}
