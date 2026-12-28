using UnityEngine;

public class FollowHead : MonoBehaviour
{
    public Transform playerHead; // Asigna aqu¨ª la c¨¢mara del jugador (CameraRV)
    public Vector3 offset = new Vector3(0, -0.2f, 2f); // ajusta la distancia

    void Update()
    {
        // Posiciona el canvas enfrente del jugador
        transform.position = playerHead.position + playerHead.forward * offset.z + playerHead.up * offset.y;
        
        transform.Rotate(0, 180, 0); // Para que no se vea al rev¨¦s
    }
}
